using Base;
using Base.Helper;
using UnityEngine;
using UnityEngine.UI;

public class PanelHome : UIPanelBase
{
    [SerializeField] Button _btPlay;

    private void Start()
    {
        _btPlay.onClick.AddListener(OnClickPlay);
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
}
