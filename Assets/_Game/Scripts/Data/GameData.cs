using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class GameData : Base.CustomSaveData
{
    public int level
    {
        get => LoadValue("level", 1);
        set => SaveValue("level", value);
    }
    public int boosterHintCount
    {
        get => LoadValue("booster_hint_count", 10);
        set => SaveValue("booster_hint_count", value);
    }
    public int boosterSuffleCount
    {
        get => LoadValue("booster_suffle_count", 10);
        set => SaveValue("booster_suffle_count", value);
    }
    public int boosterUndoCount
    {
        get => LoadValue("booster_undo_count", 10);
        set => SaveValue("booster_undo_count", value);
    }
    Dictionary<int, int> _missions;
    public Dictionary<int, int> missions
    {
        get => _missions;
        set
        {
            _missions = value;
            SaveValue("mission_dict", value);
        }
    }
    List<int> _completeMissionList;
    public List<int> completeMissionList
    {
        get => _completeMissionList;
        set
        {
            _completeMissionList = value;
            SaveValue("complete_mission_list", value);
        }
    }
    public DateTime lastDate
    {
        get => LoadValue("last_date", new DateTime());
        set => SaveValue("last_date", value);
    }
    public int highScore
    {
        get => LoadValue("high_score", 0);
        set => SaveValue("high_score", value);
    }
    public GameData()
    {
        _missions = LoadValue("mission_dict", new Dictionary<int, int>());
        _completeMissionList = LoadValue("complete_mission_list", new List<int>());
    }
    // ---- Level progress (resume an unfinished level) ----
    public void SaveLevelProgress(LevelProgressData progress)
    {
        if (progress == null)
        {
            ClearLevelProgress();
            return;
        }

        SaveValue("level_progress", JsonUtility.ToJson(progress));
    }

    public bool TryLoadLevelProgress(out LevelProgressData progress)
    {
        progress = null;

        string json = LoadValue("level_progress", "");

        if (string.IsNullOrEmpty(json))
            return false;

        try
        {
            progress = JsonUtility.FromJson<LevelProgressData>(json);
        }
        catch (Exception)
        {
            progress = null;
        }

        return progress != null;
    }

    public void ClearLevelProgress()
    {
        if (ES3.KeyExists("level_progress", FilePath))
            ES3.DeleteKey("level_progress", FilePath);
    }

    public bool IsMissionComplete(int missionId)
    {
        if (_completeMissionList.Contains(missionId))
            return true;
        return false;
    }
    public void CompleteMission(int missionId)
    {
        _completeMissionList.Add(missionId);
        completeMissionList = _completeMissionList;
    }
    public void UpdateMissionProgress(int missionId, int progress)
    {
        if (_missions.ContainsKey(missionId))
        {
            _missions[missionId] = progress;
            missions = _missions;
        }
    }
}
