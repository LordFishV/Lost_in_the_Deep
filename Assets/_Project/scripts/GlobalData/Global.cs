using UnityEngine;

// Enumerators
public enum Stance
{ Idle, Walk, Run, Crouch }

public enum MoveSource
{ None, Keyboard, Click }

public enum Action
{ None, Repair, PickUp }

public enum InteractionType
{ None, PickUp, DataExtraction, Repairing }



// Interfaces
public interface IHealth
{
    void ApplyHeal(int healAmount);
    void ApplyDamage(int damageAmount);
}

public interface IInteractable
{
    InteractionData Data { get; }
    Transform InteractPoint { get; }
    Transform LookTarget { get; }
    bool CanInteract(GameObject interactingObject);
    void Interact(GameObject interactingObject, out int currentScrap);
    void HoverOverEnter(GameObject interactingObject);
    void HoverOverExit(GameObject interactingObject);
}



// Structs
public struct PlayerInput
{
    public Vector2 Move;
    public Vector2 MouseScreenPosition;
    public bool Click;
    public bool Interact;
    public bool Run;
}
