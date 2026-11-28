using UnityEngine;

public abstract class RewardItemSO : ScriptableObject
{
    [SerializeField] Sprite _icon;
    public Sprite icon => _icon;
    public abstract void Claim(int quantity);
}
