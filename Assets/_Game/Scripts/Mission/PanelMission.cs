using Base;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PanelMission : UIPanelBase
{
    [SerializeField] Button _btClose;
    [SerializeField] ChestInfo _chestInfo;
    [SerializeField] MissionItem _itemPrefab;
    List<MissionItem> _missionList;
    [SerializeField] ScrollRect _scroll;
    [SerializeField] EventTrigger _triggerScroll;
    private void Start()
    {
        _btClose.onClick.AddListener(OnClickClose);
        _missionList = new();
        foreach (int missionId in GlobalObject.instance.dataManager.gameData.missions.Keys)
        {
            MissionSO mission = GlobalObject.instance.dataManager.GetMission(missionId);
            MissionItem item = Instantiate(_itemPrefab, _scroll.content);
            item.Init(this, mission);
            _missionList.Add(item);
        }

        EventTrigger.Entry entry = new();
        entry.eventID = EventTriggerType.PointerDown;
        entry.callback.AddListener(OnPointerDownScroll);
        _triggerScroll.triggers.Add(entry);
    }
    private void OnEnable()
    {
        _chestInfo.Hide();
        _triggerScroll.enabled = false;
    }
    public void ShowChestInfo(Vector3 position, MissionReward[] rewards)
    {
        _triggerScroll.enabled = true;
        _chestInfo.Show(position, rewards);
    }
    void OnPointerDownScroll(BaseEventData data)
    {
        _chestInfo.Hide();
        _triggerScroll.enabled = false;
    }
}
