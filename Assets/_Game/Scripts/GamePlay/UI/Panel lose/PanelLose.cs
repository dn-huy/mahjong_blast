using Base;
using Base.Helper;
using Base.Sound;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GamePlay
{
    public class PanelLose : Base.UIPanelBase
    {
        [SerializeField] Button _btRetry;
        [SerializeField] Button _btRevive;
        [SerializeField] LoseItem[] _loseItems;
        [SerializeField] float _delayShow = 1f;
        [SerializeField] CanvasGroup _canvasGroup;
        private void Start()
        {
            _btRetry.onClick.AddListener(OnClickRetry);
            _btRevive.onClick.AddListener(OnClickRevive);
        }
        private void OnEnable()
        {
            GameEvent.PopupOpen?.Invoke(this);
            SoundManager.instance.PlayAudioOnce(SFXEnum.Lose);
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            GameEvent.PopupClose?.Invoke(this);
        }
        void OnClickRetry()
        {
            UIHelper.SingleInteractUI(() =>
            {
                BoardManager.instance.GenerateLevel();
                Close();
            });
        }
        void OnClickRevive()
        {
            UIHelper.SingleInteractUI(() =>
            {
                BoardManager.instance.ReviveLevel();
                Close();
            });
        }
        public override void Show(UnityAction callback = null)
        {
            base.Show(callback);
            _canvasGroup.alpha = 0;
            _canvasGroup.interactable = false;
            Invoke(nameof(ShowContent), _delayShow);
        }
        void Close()
        {
            _canvasGroup.DOFade(0, 0.5f).OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }
        void ShowContent()
        {
            _canvasGroup.DOFade(1, 0.5f);
            CardCollectionSO collection = GlobalObject.instance.dataManager.cardCollectionSO;
            List<Card> pending = BoardManager.instance.pendingController.pendingCards;
            for (int i = 0; i < _loseItems.Length; i++)
            {
                Sprite face = collection.GetCardInfo(pending[i].data.faceId).image;
                _loseItems[i].Show(face);
            }
            _canvasGroup.interactable = true;
        }
    }
}
