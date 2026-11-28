using UnityEngine;

[CreateAssetMenu(fileName = "LevelRewardSO", menuName = "Scriptable Objects/LevelRewardSO")]
public class LevelRewardSO : ScriptableObject
{
    [SerializeField] LevelReward[] _rewards;
    public LevelReward[] rewards => _rewards;
    [SerializeField] int _rewardRange = 10;
    public int rewardRange => _rewardRange;
    public LevelReward GetLevelReward(int level)
    {
        int index = Mathf.Clamp((level / _rewardRange) - 1, 0, _rewards.Length - 1);
        return _rewards[index];
    }
}
[System.Serializable]
public class LevelReward
{
    [SerializeField] RewardItem[] _items;
    public RewardItem[] items => _items;
    public void ClaimRewards()
    {
        foreach (RewardItem item in _items)
            item.Claim();
    }
}