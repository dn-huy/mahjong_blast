using GamePlay;
using UnityEngine;

[CreateAssetMenu(fileName = "MissionEarnPoint", menuName = "Scriptable Objects/MissionEarnPoint")]
public class MissionEarnPoint : MissionSO
{
    public override void ActiveMission()
    {
        GamePlayEvent.CompleteCardPair += OnEarnPoint;
    }

    public override void CloseMission()
    {
        GamePlayEvent.CompleteCardPair -= OnEarnPoint;
    }
    void OnEarnPoint(int point)
    {
        UpdateProgress(progress + point);
    }
}
