using Base;
using Base.Helper;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamePlay
{
    public class PanelBooster : UIPanelBase
    {
        [SerializeField] ButtonBooster _btHint;
        [SerializeField] ButtonBooster _btSuffle;
        [SerializeField] ButtonBooster _btUndo;
        GameData _data => GlobalObject.instance.dataManager.gameData;
        private void Start()
        {
            _btHint.AddListener(OnClickBoosterHint);
            _btSuffle.AddListener(OnClickBoosterSuffle);
            _btUndo.AddListener(OnClickBoosterUndo);

            UpdateBoosters();
        }
        private void OnEnable()
        {
            GamePlayEvent.LevelStart += OnLevelStart;
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            GamePlayEvent.LevelStart -= OnLevelStart;
        }
        void OnLevelStart()
        {
            UpdateBoosters();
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
        void UpdateBoosters()
        {
            _btHint.UpdateCount(_data.boosterHintCount);
            _btSuffle.UpdateCount(_data.boosterSuffleCount);
            _btUndo.UpdateCount(_data.boosterUndoCount);
        }
        void ActiveHint()
        {
            if (_data.boosterHintCount > 0)
            {
                BoardManager.instance.ActiveHint();
                _btHint.UpdateCount(_data.boosterHintCount);
            }
        }
        void ActiveSuffle()
        {
            if (_data.boosterSuffleCount > 0)
            {
                BoardManager.instance.ShuffleBoard();
                _btSuffle.UpdateCount(_data.boosterSuffleCount);
            }
        }
        void ActiveUndo()
        {
            if (_data.boosterUndoCount > 0)
            {
                BoardManager.instance.Undo();
                _btUndo.UpdateCount(_data.boosterUndoCount);
            }
        }
    }
}
