using Base;
using Base.Helper;
using UnityEngine;
using UnityEngine.UI;

namespace GamePlay
{
    public class PanelGamePlay : UIPanelBase
    {
        [SerializeField] Button _btSetting;
        [SerializeField] Button _btHome;
        [SerializeField] GameObject _waitScreen;
        [SerializeField] ScoreCalculator _scoreCalculator;
        public ScoreCalculator scoreCalculator => _scoreCalculator;
        private void Start()
        {
            _btSetting.onClick.AddListener(OnClickSetting);
            _btHome.onClick.AddListener(OnClickHome);
        }

        void OnClickSetting()
        {
            UIHelper.SingleInteractUI(() =>
            {
                UIManager.instance.Show<PanelSettingGamePlay>();
            });
        }
        void OnClickHome()
        {
            UIHelper.SingleInteractUI(() =>
            {
                GlobalObject.instance.loadingScreen.ShowLoading(2, false);
                GlobalObject.instance.loadSceneManager.LoadSceneAsync(SceneEnum.Home);
            });
        }
    }
}
