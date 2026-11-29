using Base;
using Base.Helper;
using Base.Sound;
using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GamePlay
{
    public class PanelWin : Base.UIPanelBase
    {
        [SerializeField] Button _btNext;
        [SerializeField] TextMeshProUGUI _nextLvTmp;
        [SerializeField] CanvasGroup _canvasGroup;
        [SerializeField] float _delayShow = 1;
        [SerializeField] TextMeshProUGUI _scoreTmp;
        [SerializeField] Image _levelRewardFill;
        [SerializeField] TextMeshProUGUI _levelRewardTmp;
        [SerializeField] GameObject _chestOpen;
        [SerializeField] GameObject _chestClose;
        [SerializeField] GameObject _newHighScore;
        private void Start()
        {
            _btNext.onClick.AddListener(OnClickNext);
        }
        private void OnEnable()
        {
            GameEvent.PopupOpen?.Invoke(this);
            SoundManager.instance.PlayAudioOnce(SFXEnum.Win);
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            GameEvent.PopupClose?.Invoke(this);
        }
        void OnClickNext()
        {
            UIHelper.SingleInteractUI(() =>
            {
                BoardManager.instance.GenerateLevel();
                Close();
            });
        }
        public override void Show(UnityAction callback = null)
        {
            base.Show(callback);
            _canvasGroup.alpha = 0;
            _canvasGroup.interactable = false;
            _nextLvTmp.SetText($"Level {GlobalObject.instance.dataManager.gameData.level}");
            Invoke(nameof(ShowContent), _delayShow);

            int level = GlobalObject.instance.dataManager.gameData.level - 1;
            LevelRewardSO rewardSO = GlobalObject.instance.dataManager.levelRewardSO;
            LevelReward reward = rewardSO.GetLevelReward(level);
            int offset = level % rewardSO.rewardRange;
            if (offset == 0)
            {
                _levelRewardFill.fillAmount = 1;
                _levelRewardTmp.gameObject.SetActive(false);
                _chestClose.SetActive(false);
                _chestOpen.SetActive(true);
                reward.ClaimRewards();
            }
            else
            {
                _levelRewardFill.fillAmount = (float)offset / rewardSO.rewardRange;
                int targetLevel = Mathf.CeilToInt((float)level / rewardSO.rewardRange) * rewardSO.rewardRange;
                _levelRewardTmp.gameObject.SetActive(true);
                _levelRewardTmp.SetText($"Reach level {targetLevel}");
                _chestClose.SetActive(true);
                _chestOpen.SetActive(false);
            }
        }
        void ShowContent()
        {
            _canvasGroup.DOFade(1, 0.5f);
            _canvasGroup.interactable = true;
            ScoreCalculator scoreCal = UIManager.instance.Get<PanelGamePlay>().scoreCalculator;
            int score = scoreCal.score;
            int count = 0;
            DOTween.To(() => 0, x => count = x, score, 1).OnUpdate(() =>
            {
                _scoreTmp.SetText(count.ToString());
            });
            _newHighScore.SetActive(scoreCal.isHighScore);
        }
        void Close()
        {
            _canvasGroup.interactable = false;
            _canvasGroup.DOFade(0, 0.5f).OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }
    }
}
