using UnityEngine;

[System.Serializable]
public class RewardItem
{
    [SerializeField] RewardItemSO _item;
    public RewardItemSO item => _item;
    [SerializeField] int _quantity = 1;
    public int quantity => _quantity;
    public void Claim()
    {
        _item.Claim(_quantity);
    }
}
