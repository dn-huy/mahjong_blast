using Base;
using Base.Helper;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

namespace GamePlay
{
    public class InputHandle : MonoBehaviour
    {
        bool _isBlocked;
        bool _gamePlaying;
        List<object> _activePanelList = new();
        bool _dragEnable;
        bool _selectPairEnable;
        Card _tempCard;
        #region Drag
        bool _draging;
        //[SerializeField] float _deadZone = 0.2f;
        Vector2 _cardInitPos;
        Vector2 _dragPos;
        Vector2 _dragOffset;
        List<object> _pauseList = new();
        bool _pausing;
        #endregion
        private void Awake()
        {
            _dragEnable = GlobalObject.instance.dataManager.settingData.dragCard;
            _selectPairEnable = GlobalObject.instance.dataManager.settingData.selectPair;
        }
        private void OnEnable()
        {
            GamePlayEvent.LevelStart += OnLevelStart;
            GamePlayEvent.GameLose += OnLevelEnd;
            GamePlayEvent.GameWin += OnLevelEnd;
            GameEvent.PopupOpen += OnPopupOpen;
            GameEvent.PopupClose += OnPopupClose;
            GamePlayEvent.EnableDragCard += OnEnableDragCard;
            GamePlayEvent.EnableSelectPair += OnEnableSelectPair;
            GamePlayEvent.PauseInput += OnPauseInput;
            GamePlayEvent.GameRevive += OnLevelRevive;
        }
        private void OnDisable()
        {
            GamePlayEvent.LevelStart -= OnLevelStart;
            GamePlayEvent.GameLose -= OnLevelEnd;
            GamePlayEvent.GameWin -= OnLevelEnd;
            GameEvent.PopupOpen -= OnPopupOpen;
            GameEvent.PopupClose -= OnPopupClose;
            GamePlayEvent.EnableDragCard -= OnEnableDragCard;
            GamePlayEvent.EnableSelectPair -= OnEnableSelectPair;
            GamePlayEvent.PauseInput -= OnPauseInput;
            GamePlayEvent.GameRevive -= OnLevelRevive;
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
        void OnEnableDragCard(bool enable)
        {
            _dragEnable = enable;
        }
        void OnEnableSelectPair(bool enable)
        {
            _selectPairEnable = enable;
        }
        void OnPauseInput(bool pause, object sender)
        {
            if (pause)
            {
                if (_pauseList.Contains(sender) == false)
                    _pauseList.Add(sender);
                _pausing = true;
                Stop();
            }
            else
            {
                _pauseList.Remove(sender);
                _pausing = false;
            }
        }
        void OnLevelRevive()
        {
            _gamePlaying = true;
        }
        #endregion
        void Update()
        {
            if (_gamePlaying == false || _isBlocked || _pausing)
                return;
            if (_dragEnable == false && _selectPairEnable == false)
                SingleTapAction();
            else
            {
                if (_dragEnable)
                {
                    DragAction();
                }
            }
        }
        void SingleTapAction()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Card card = GetCard(Input.mousePosition);
                BoardManager.instance.SelectCard(card);
            }
        }
        void DragAction()
        {
#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0))
            {
                Card card = GetCard(Input.mousePosition);
                if (card != null)
                    if (BoardManager.instance.IsCardFree(card))
                        _tempCard = card;
                    else
                        BoardManager.instance.ShowWarningBlocked(card);
                if (_tempCard != null)
                {
                    _dragPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                StopDrag();
            }
            if (_draging)
                _dragPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            goto drag;
#endif
            if (Input.touchCount == 1)
            {
                if (Input.GetTouch(0).phase == TouchPhase.Began)
                {
                    Card card = GetCard(Input.GetTouch(0).position);
                    if (card != null)
                        if (BoardManager.instance.IsCardFree(card))
                            _tempCard = card;
                        else
                            BoardManager.instance.ShowWarningBlocked(card);

                    if (_tempCard != null)
                    {
                        _dragPos = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
                    }
                }
                if (_draging)
                    _dragPos = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
            }
            else
                StopDrag();

        drag:
            if (_tempCard != null)
            {
                _tempCard.SetSortingOrder(100);
                if (_draging == false)
                {
                    _draging = true;
                    _dragOffset = (Vector2)_tempCard.transform.position - _dragPos;
                    _cardInitPos = _tempCard.transform.position;
                }
                else
                {
                    _tempCard.transform.position = _dragPos + _dragOffset;
                }
            }
        }
        void StopDrag()
        {
            if (_tempCard != null)
            {
                if ((Vector2)_tempCard.transform.position == _cardInitPos)
                {
                    _tempCard.ResetSortingOrder();
                    BoardManager.instance.SelectCard(_tempCard);
                }
                else
                {
                    List<Card> overlapList = _tempCard.GetOverlapCards();
                    bool matchSuccess = false;
                    foreach (Card card in overlapList)
                    {
                        if (BoardManager.instance.IsCardFree(card) && Card.CheckPairMatch(card, _tempCard))
                        {
                            matchSuccess = BoardManager.instance.SelectCardPair(_tempCard, card);
                            break;
                        }
                    }
                    if (matchSuccess == false)
                    {
                        _tempCard.ReturnOrgPositon();
                        _tempCard.ResetSortingOrder();
                        HapticManager.PlayHaptic();
                    }
                }
            }
            _tempCard = null;
            _draging = false;
        }
        Card GetCard(Vector2 screenPosition, bool checkFree = false)
        {
            Vector2 point = Camera.main.ScreenToWorldPoint(screenPosition);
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
                if (checkFree == false || BoardManager.instance.IsCardFree(target))
                    return target;
            }
            return null;
        }
        void Stop()
        {
            _tempCard = null;
            _draging = false;
        }
    }
}
