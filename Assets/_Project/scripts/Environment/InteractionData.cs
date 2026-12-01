using UnityEngine;

[CreateAssetMenu(fileName = "NewInteractive", menuName = "Interaction/Interaction Data")]
public class InteractionData : ScriptableObject
{
    public InteractionType Type;
    public string Prompt = "Interact";
    public float Duration = 0f;
    public float Range = 2f;
    [Tooltip("The amount of scrap awarded to the player")]
    public int ScrapReward;
}
