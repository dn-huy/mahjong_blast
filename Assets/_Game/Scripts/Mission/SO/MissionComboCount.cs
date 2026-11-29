using GamePlay;
using UnityEngine;

[CreateAssetMenu(fileName = "MissionComboCount", menuName = "Scriptable Objects/Missions/MissionComboCount")]
public class MissionComboCount : MissionSO
{
    public override void ActiveMission()
    {
        GamePlayEvent.CompleteCardPair += OnCountCombo;
    }

    public override void CloseMission()
    {
        GamePlayEvent.CompleteCardPair -= OnCountCombo;
    }
    void OnCountCombo()
    {
        UpdateProgress(progress + 1);
    }
}
