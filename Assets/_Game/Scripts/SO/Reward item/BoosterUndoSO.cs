using UnityEngine;

[CreateAssetMenu(fileName = "BoosterUndoSO", menuName = "Scriptable Objects/Boosters/BoosterUndoSO")]
public class BoosterUndoSO : RewardItemSO
{
    public override void Claim(int quantity)
    {
        GlobalObject.instance.dataManager.gameData.boosterUndoCount += quantity;
    }
}
