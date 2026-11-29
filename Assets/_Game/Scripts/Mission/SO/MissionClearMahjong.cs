using GamePlay;
using UnityEngine;

[CreateAssetMenu(fileName = "MissionClearMahjong", menuName = "Scriptable Objects/Missions/MissionClearMahjong")]
public class MissionClearMahjong : MissionSO
{
    public override void ActiveMission()
    {
        GamePlayEvent.CompleteCardPair += OnCompletePair;
    }

    public override void CloseMission()
    {
        GamePlayEvent.CompleteCardPair -= OnCompletePair;
    }
    void OnCompletePair()
    {
        UpdateProgress(progress + 2);
    }
}
