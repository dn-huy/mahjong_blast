using UnityEngine;

[CreateAssetMenu(fileName = "BoosterSuffleSO", menuName = "Scriptable Objects/Boosters/BoosterSuffleSO")]
public class BoosterSuffleSO : RewardItemSO
{
    public override void Claim(int quantity)
    {
        GlobalObject.instance.dataManager.gameData.boosterSuffleCount += quantity;
    }
}
