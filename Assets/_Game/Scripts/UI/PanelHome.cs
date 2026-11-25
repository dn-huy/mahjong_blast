using Base;
using Base.Helper;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelHome : UIPanelBase
{
    [SerializeField] Button _btPlay;
    [SerializeField] TextMeshProUGUI _levelTmp;
    [SerializeField] Button _btSetting;
    [SerializeField] Button _btDailyMission;
    private void Start()
    {
        _btPlay.onClick.AddListener(OnClickPlay);
        _btSetting.onClick.AddListener(OnClickSetting);
        _levelTmp.SetText("Play level " + GlobalObject.instance.dataManager.gameData.level);
        _btDailyMission.onClick.AddListener(OnClickDailyMission);
    }
    void OnClickPlay()
    {
        UIHelper.SingleInteractUI(() =>
        {
            AsyncOperation asyncOp = GlobalObject.instance.loadSceneManager.LoadSceneAsync(SceneEnum.GamePlay, true);
            GlobalObject.instance.loadingScreen.ShowLoading(2, false, () =>
            {
                GamePlay.GamePlayEvent.ActiveGamePlay?.Invoke();
            });
        });
    }
    void OnClickSetting()
    {
        UIHelper.SingleInteractUI(() =>
        {
            UIManager.instance.Show<PanelSetting>();
        });
    }
    void OnClickDailyMission()
    {
        UIHelper.SingleInteractUI(() =>
        {
            UIManager.instance.Show<PanelMission>();
        });
    }
}
