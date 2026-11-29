using GamePlay;
using UnityEngine;

[CreateAssetMenu(fileName = "MissonClearLevel", menuName = "Scriptable Objects/Missions/MissonClearLevel")]
public class MissonClearLevel : MissionSO
{
    public override void ActiveMission()
    {
        GamePlayEvent.GameWin += OnClearLevel;
    }

    public override void CloseMission()
    {
        GamePlayEvent.GameWin -= OnClearLevel;
    }
    void OnClearLevel()
    {
        UpdateProgress(progress + 1);
    }
}
