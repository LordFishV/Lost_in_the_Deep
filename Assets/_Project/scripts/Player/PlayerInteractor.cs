using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEditor.Progress;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private PlayerCharacter _character;
    [SerializeField] private LayerMask _interactMask;

    private enum State { Idle, Approaching, Facing, Channelling }
    private State _state;
    private IInteractable _hovered;
    private IInteractable _target;
    private float _timer;

    public int Scrap { get; private set; }
    public event Action<float> ProgressChanged;   // 0-1, for a UI bar
    public event Action<InteractionType> Completed;
    public Transform LookTarget =>
    (_state == State.Facing || _state == State.Channelling) && _target != null
        ? _target.LookTarget
        : null;

    /// <summary>Returns true if the click was used for an interaction.</summary>
    public bool Tick(PlayerInput input, Camera cam)
    {
        UpdateHover(input, cam);

        bool consumed = false;

        // Click on an interactable: walk to it (or start straight away if already in range)
        if (input.Click && _hovered != null && _hovered.CanInteract(_character.gameObject))
        {
            BeginApproach(_hovered);
            consumed = true;
        }
        // Click elsewhere or any WASD input cancels, so the newest input still wins
        else if (_state != State.Idle && (input.Click || input.Move.sqrMagnitude > 0f))
        {
            Cancel();
        }

        switch (_state)
        {
            case State.Approaching: TickApproach(); break;
            case State.Facing: TickFacing(); break;
            case State.Channelling: TickChannel(); break;
        }

        return consumed;
    }

    private void UpdateHover(PlayerInput input, Camera cam)
    {
        IInteractable found = null;

        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (!overUI)
        {
            Ray ray = cam.ScreenPointToRay(input.MouseScreenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, _interactMask, QueryTriggerInteraction.Ignore))
                found = hit.collider.GetComponentInParent<IInteractable>();
        }

        // in UpdateHover, just before 'if (found == _hovered) return;'
        if (input.Click)
            Debug.Log($"Click | overUI: {overUI} | found: {(found != null ? found.ToString() : "none")}");

        if (found == _hovered) return;

        _hovered?.HoverOverExit(_character.gameObject);
        _hovered = found;
        _hovered?.HoverOverEnter(_character.gameObject);
    }

    private void BeginApproach(IInteractable item)
    {
        _target = item;
        _timer = 0f;

        if (IsInRange(item))
            StartFacing();
        else if (_character.MoveTo(item.InteractPoint.position))
            _state = State.Approaching;
        else
            Cancel();   // no path to it
    }

    private void TickApproach()
    {
        if (IsInRange(_target))
        {
            StartFacing();
        }
        else if (!_character.IsFollowingClickPath)
        {
            Cancel();   // blocked, stuck or gave up
        }
    }

    private void StartFacing()
    {
        _character.StopMoving();
        _state = State.Facing;
    }

    private void TickFacing()
    {
        // Wait until the character has actually turned to the item, then begin
        if (_character.IsFacing(_target.LookTarget.position))
            StartChannel();
    }

    private void StartChannel()
    {
        _state = State.Channelling;
        _timer = 0f;
    }

    private void TickChannel()
    {
        float duration = _target.Data.Duration;

        if (duration > 0f)
        {
            _timer += Time.deltaTime;
            ProgressChanged?.Invoke(Mathf.Clamp01(_timer / duration));
            if (_timer < duration) return;
        }

        Complete();
    }

    private void Complete()
    {
        _target.Interact(_character.gameObject, out int gained);
        Scrap += gained;
        Completed?.Invoke(_target.Data.Type);

        Cancel();
    }

    private void Cancel()
    {
        _state = State.Idle;
        _target = null;
        _timer = 0f;
        ProgressChanged?.Invoke(0f);
    }

    private bool IsInRange(IInteractable item)
    {
        Vector3 delta = item.InteractPoint.position - _character.transform.position;
        delta.y = 0f;
        return delta.magnitude <= item.Data.Range;
    }
}