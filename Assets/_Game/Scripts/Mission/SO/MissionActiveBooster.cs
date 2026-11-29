using GamePlay;
using UnityEngine;

[CreateAssetMenu(fileName = "MissionActiveBooster", menuName = "Scriptable Objects/Missions/MissionActiveBooster")]
public class MissionActiveBooster : MissionSO
{
    public override void ActiveMission()
    {
        GamePlayEvent.ActiveBooster += OnActiveBooster;
    }

    public override void CloseMission()
    {
        GamePlayEvent.ActiveBooster -= OnActiveBooster;
    }
    void OnActiveBooster()
    {
        UpdateProgress(progress + 1);
    }
}
