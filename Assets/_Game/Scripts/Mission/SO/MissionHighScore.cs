using GamePlay;
using UnityEngine;

[CreateAssetMenu(fileName = "MissionHighScore", menuName = "Scriptable Objects/Missions/MissionHighScore")]
public class MissionHighScore : MissionSO
{
    [SerializeField] int _targetScore;
    public override void ActiveMission()
    {
        GamePlayEvent.LevelScore += OnLevelScore;
    }

    public override void CloseMission()
    {
        GamePlayEvent.LevelScore -= OnLevelScore;
    }
    void OnLevelScore(int score)
    {
        if (score >= _targetScore)
            UpdateProgress(progress + 1);
    }
}
