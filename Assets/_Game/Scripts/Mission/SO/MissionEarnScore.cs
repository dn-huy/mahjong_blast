using GamePlay;
using UnityEngine;

[CreateAssetMenu(fileName = "MissionEarnScore", menuName = "Scriptable Objects/Missions/MissionEarnScore")]
public class MissionEarnScore : MissionSO
{
    public override void ActiveMission()
    {
        GamePlayEvent.CollectScore += OnEarnScore;
    }

    public override void CloseMission()
    {
        GamePlayEvent.CollectScore -= OnEarnScore;
    }
    void OnEarnScore(int point)
    {
        UpdateProgress(progress + point);
    }
}
