using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HomeManager : MonoBehaviour
{
    static bool FirstOpen = true;
    [SerializeField] int _missionCount = 2;
    private void Awake()
    {
        if (FirstOpen)
        {
            FirstOpen = false;
            GlobalObject.instance.loadingScreen.ShowFirstLoad(null);
            InitAllPrevMission();
        }
        if (GlobalObject.instance.dataManager.gameData.lastDate.Date < DateTime.Now.Date)
        {
            RefreshDailyMission();
        }
        GlobalObject.instance.dataManager.gameData.lastDate = DateTime.Now;
    }
    void RefreshDailyMission()
    {
        CloseAllMission();
        List<MissionSO> missionList = GlobalObject.instance.dataManager.missionList.ToList();
        Dictionary<int, int> missionDict = new();
        for (int i = 0; i < _missionCount; i++)
        {
            MissionSO ms = missionList[UnityEngine.Random.Range(0, missionList.Count)];
            missionList.Remove(ms);
            missionDict.Add(ms.id, 0);
            ms.ResetProgress();
            Debug.LogError("active mission " + ms.id);
        }
        GlobalObject.instance.dataManager.gameData.missions = missionDict;
        GlobalObject.instance.dataManager.gameData.completeMissionList = new();
        ActiveAllMission();
    }
    void InitAllPrevMission()
    {
        foreach (int missionId in GlobalObject.instance.dataManager.gameData.missions.Keys)
        {
            MissionSO mission = GlobalObject.instance.dataManager.GetMission(missionId);
            if (mission != null)
                mission.Init();
        }
    }
    void ActiveAllMission()
    {
        foreach (int missionId in GlobalObject.instance.dataManager.gameData.missions.Keys)
        {
            MissionSO mission = GlobalObject.instance.dataManager.GetMission(missionId);
            if (mission != null)
                mission.ActiveMission();
        }
    }
    void CloseAllMission()
    {
        foreach (int missionId in GlobalObject.instance.dataManager.gameData.missions.Keys)
        {
            MissionSO mission = GlobalObject.instance.dataManager.GetMission(missionId);
            if (mission != null)
                mission.CloseMission();
        }
    }
}
