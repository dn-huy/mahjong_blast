using Base;
using Base.Helper;
using Base.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionItem : MonoBehaviour
{
    PanelMission _panelMission;
    MissionSO _missionSO;
    [SerializeField] TextMeshProUGUI _desTmp;
    [SerializeField] TextMeshProUGUI _progressTmp;
    [SerializeField] Image _progressFill;
    [SerializeField] GameObject _chestClose;
    [SerializeField] GameObject _chestOpen;
    [SerializeField] Button _btChest;
    private void Awake()
    {
        _btChest.onClick.AddListener(OnClickChest);
    }
    public void Init(PanelMission panel, MissionSO missionSO)
    {
        _panelMission = panel;
        _missionSO = missionSO;
        _desTmp.SetText(missionSO.description);
        _chestOpen.SetActive(missionSO.Claimed());
        _chestClose.SetActive(!missionSO.Claimed());
        _progressTmp.SetText($"{missionSO.progress}/{missionSO.target}");
        _progressFill.fillAmount = (float)missionSO.progress / missionSO.target;
    }
    void OnClickChest()
    {
        UIHelper.SingleInteractUI(() =>
        {
            if (_missionSO.Claimed())
                return;
            if (_missionSO.CanClaim())
            {
                _missionSO.ClaimReward();
                _chestOpen.SetActive(true);
                _chestClose.SetActive(false);
                HapticManager.PlayHaptic();
                SoundManager.instance.PlayAudioOnce(SFXEnum.CollectReward);
            }
            else
            {
                _panelMission.ShowChestInfo(_btChest.transform.position, _missionSO.rewards);
            }
        });
    }
}
