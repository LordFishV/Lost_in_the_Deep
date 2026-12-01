using UnityEngine;

public class InteractiveItem : MonoBehaviour, IInteractable
{
    [SerializeField] private InteractionData _data;
    [SerializeField] private Transform _interactPoint;
    [SerializeField] private GameObject _highlight;   // outline, glow, prompt, etc.
                                                      // InteractiveItem
    [SerializeField] private Transform _lookTarget;   // optional, e.g. the item's centre

    private bool _completed;

    public InteractionData Data => _data;
    public Transform InteractPoint => _interactPoint != null ? _interactPoint : transform;
    public Transform LookTarget => _lookTarget != null ? _lookTarget : transform;
    public bool CanInteract(GameObject interactor) => !_completed;

    public void Interact(GameObject interactor, out int currentScrap)
    {
        currentScrap = 0;

        switch (_data.Type)
        {
            case InteractionType.PickUp:
                currentScrap = _data.ScrapReward;
                _completed = true;
                Destroy(gameObject);
                break;

            case InteractionType.DataExtraction:
                _completed = true;
                // e.g. fire an event, add a log entry
                break;

            case InteractionType.Repairing:
                _completed = true;
                // e.g. swap to repaired model, unlock a door
                break;
        }
    }

    public void HoverOverEnter(GameObject interactor) { if (_highlight) _highlight.SetActive(true); }
    public void HoverOverExit(GameObject interactor) { if (_highlight) _highlight.SetActive(false); }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(InteractPoint.position, 0.2f);
        if (_data != null)
            Gizmos.DrawWireSphere(InteractPoint.position, _data.Range);
    }
}