using Base;
using Base.Helper;
using System.Data;
using UnityEngine;
using UnityEngine.UI;

namespace GamePlay
{
    public class PanelBooster : UIPanelBase
    {
        [SerializeField] Button _btBoosterHint;
        [SerializeField] Button _btBoosterSuffle;
        [SerializeField] Button _btBoosterUndo;
        private void Start()
        {
            _btBoosterHint.onClick.AddListener(OnClickBoosterHint);
            _btBoosterSuffle.onClick.AddListener(OnClickBoosterSuffle);
            _btBoosterUndo.onClick.AddListener(OnClickBoosterUndo);
        }
        #region Button OnCLick
        void OnClickBoosterHint()
        {
            UIHelper.SingleInteractUI(() =>
            {
                ActiveHint();
            });
        }
        void OnClickBoosterSuffle()
        {
            UIHelper.SingleInteractUI(() =>
            {
                ActiveSuffle();
            });
        }
        void OnClickBoosterUndo()
        {
            UIHelper.SingleInteractUI(() =>
            {
                ActiveUndo();
            });
        }
        #endregion
        void ActiveHint()
        {
            BoardManager.instance.ActiveHint();
        }
        void ActiveSuffle()
        {
            BoardManager.instance.ShuffleBoard();
        }
        void ActiveUndo()
        {
            BoardManager.instance.Undo();
        }
    }
}
