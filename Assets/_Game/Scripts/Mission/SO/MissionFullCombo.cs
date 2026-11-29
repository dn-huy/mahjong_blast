using GamePlay;
using UnityEngine;

[CreateAssetMenu(fileName = "MissionFullCombo", menuName = "Scriptable Objects/Missions/MissionFullCombo")]
public class MissionFullCombo : MissionSO
{
    public override void ActiveMission()
    {
        GamePlayEvent.FullCombo += OnFullCombo;
    }

    public override void CloseMission()
    {
        GamePlayEvent.FullCombo -= OnFullCombo;
    }
    void OnFullCombo()
    {
        UpdateProgress(progress + 1);
    }
}
