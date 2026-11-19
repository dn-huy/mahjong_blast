using Base;
using Base.Helper;
using UnityEngine;
using UnityEngine.UI;

public class PanelHome : UIPanelBase
{
    [SerializeField] Button _btPlay;
    [SerializeField] Button _btSetting;

    private void Start()
    {
        _btPlay.onClick.AddListener(OnClickPlay);
        _btSetting.onClick.AddListener(OnClickSetting);
    }
    void OnClickPlay()
    {
        UIHelper.SingleInteractUI(() =>
        {
            AsyncOperation asyncOp = GlobalObject.instance.loadSceneManager.LoadSceneAsync(SceneEnum.GamePlay, true);
            GlobalObject.instance.loadingScreen.ShowLoading(2, false, () =>
            {
                //asyncOp.allowSceneActivation = true;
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
}
