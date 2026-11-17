using Base.Helper;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public class InputHandle : MonoBehaviour
    {
        bool _isBlocked;
        bool _gamePlaying;
        List<object> _activePanelList = new();
        private void OnEnable()
        {
            GamePlayEvent.LevelStart += OnLevelStart;
            GamePlayEvent.GameLose += OnLevelEnd;
            GamePlayEvent.GameWin += OnLevelEnd;
            GameEvent.PopupOpen += OnPopupOpen;
            GameEvent.PopupClose += OnPopupClose;
        }
        private void OnDisable()
        {
            GamePlayEvent.LevelStart -= OnLevelStart;
            GamePlayEvent.GameLose -= OnLevelEnd;
            GamePlayEvent.GameWin -= OnLevelEnd;
            GameEvent.PopupOpen -= OnPopupOpen;
            GameEvent.PopupClose -= OnPopupClose;
        }
        #region Event
        void OnLevelStart()
        {
            _gamePlaying = true;
        }
        void OnLevelEnd()
        {
            _gamePlaying = false;
        }
        void OnPopupOpen(object sender)
        {
            if (_activePanelList.Contains(sender) == false)
            {
                _activePanelList.Add(sender);
            }
            _isBlocked = true;
        }
        void OnPopupClose(object sender)
        {
            _activePanelList.Remove(sender);
            if (_activePanelList.Count == 0)
                _isBlocked = false;
        }
        #endregion
        void Update()
        {
            if (_gamePlaying == false || _isBlocked)
                return;
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 point = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Collider2D[] colliders = Physics2D.OverlapPointAll(point, LayerHelper.GetMask(LayerHelper.CARD));
                if (colliders.Length > 0)
                {
                    Card target = null;
                    foreach (Collider2D col in colliders)
                    {
                        if (col.TryGetComponent(out Card card))
                        {
                            if (target == null || target.layer < card.layer)
                                target = card;
                        }
                    }
                    if (target != null)
                        BoardManager.instance.OnTileClicked(target);
                }
            }
        }
    }
}
