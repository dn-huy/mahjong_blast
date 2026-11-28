using UnityEngine;

[CreateAssetMenu(fileName = "BoosterHintSO", menuName = "Scriptable Objects/Boosters/BoosterHintSO")]
public class BoosterHintSO : RewardItemSO
{
    public override void Claim(int quantity)
    {
        GlobalObject.instance.dataManager.gameData.boosterHintCount += quantity;
    }
}
