using System.Collections.Generic;
using UnityEngine;

public abstract class MissionSO : ScriptableObject
{
    [SerializeField] int _id;
    public int id => _id;
    [SerializeField] MissionReward[] _rewards;
    public MissionReward[] rewards => _rewards;
    [SerializeField] int _target;
    public int target => _target;
    public int progress { get; protected set; }
    [SerializeField] string _description;
    public string description => _description;
    public abstract void ActiveMission();
    public abstract void CloseMission();
    public void ClaimReward()
    {
        if (CanClaim())
        {
            foreach (MissionReward rw in _rewards)
                rw.Claim();
            GlobalObject.instance.dataManager.gameData.CompleteMission(_id);
        }
    }
    public bool IsComplete()
    {
        return progress >= _target;
    }
    public bool Claimed()
    {
        return GlobalObject.instance.dataManager.gameData.IsMissionComplete(_id);
    }
    public bool CanClaim()
    {
        if (IsComplete() && Claimed() == false)
            return true;
        return false;
    }
    public void UpdateProgress(int progress)
    {
        this.progress = Mathf.Clamp(progress, 0, target);
        GlobalObject.instance.dataManager.gameData.UpdateMissionProgress(_id, this.progress);
    }
    public void ResetProgress()
    {
        progress = 0;
    }
    public void Init()
    {
        progress = GlobalObject.instance.dataManager.gameData.missions.GetValueOrDefault(_id, 0);
        ActiveMission();
    }
}

[System.Serializable]
public class MissionReward
{
    [SerializeField] Sprite _icon;
    public Sprite icon => _icon;
    [SerializeField] MissionRewardEnum _reward;
    public MissionRewardEnum reward => _reward;
    [SerializeField] int _quantity;
    public int quantity => _quantity;
    public void Claim()
    {
        switch (_reward)
        {
            case MissionRewardEnum.Hint:
                GlobalObject.instance.dataManager.gameData.boosterHintCount += _quantity;
                break;
            case MissionRewardEnum.Suffle:
                GlobalObject.instance.dataManager.gameData.boosterHintCount += _quantity;
                break;
            case MissionRewardEnum.Undo:
                GlobalObject.instance.dataManager.gameData.boosterUndoCount += _quantity;
                break;
        }
    }
}
