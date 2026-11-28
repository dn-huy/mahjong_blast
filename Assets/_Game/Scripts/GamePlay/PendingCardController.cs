
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public class PendingCardController : MonoBehaviour
    {
        private List<Card> _pendingCards = new();
        public List<Card> pendingCards => _pendingCards;
        private List<int> _pendingCardIdList = new();

        [SerializeField] Transform[] _slots;

        public int maxCapacity => _slots.Length;

        const float CARD_MOVE_TIME = 0.3f;
        const int PENDING_ORDER = 100;
        const int MERGE_ORDER = 200;
        const float MERGE_IN_DURATION = 0.1f;
        const float MERGE_OUT_DURATION = 0.1f;
        [SerializeField] Transform _anchorePos;
        float _cardScale => transform.localScale.x;
        int _autoCompleteCount;
        bool _isAutoMatching;
        private void Start()
        {
            transform.position = _anchorePos.position;
        }
        private void OnEnable()
        {
            GamePlayEvent.LevelStart += OnLevelStart;
            GamePlayEvent.RestoreGameProgress += OnRestoreGame;
        }

        private void OnDisable()
        {
            GamePlayEvent.LevelStart -= OnLevelStart;
            GamePlayEvent.RestoreGameProgress -= OnRestoreGame;
        }
        #region Event
        void OnLevelStart()
        {
            _pendingCards.Clear();
            _autoCompleteCount = 0;
        }
        void OnRestoreGame(LevelProgressData data)
        {
            List<Card> cards = new();
            if (data.pending != null && data.pending.Count > 0)
            {
                foreach (int id in data.pending)
                {
                    cards.Add(BoardManager.instance.GetCard(id));
                }
            }
            RestoreCards(cards);
        }
        #endregion
        public void AddCard(Card card)
        {
            if (card == null || _pendingCards.Count >= maxCapacity)
                return;

            card.ViewHint(false);
            card.SetInteractable(false);
            card.SetSortingOrder(PENDING_ORDER);
            card.DOScale(_cardScale, CARD_MOVE_TIME);

            BoardManager.instance.RemoveTile(card.data.id);

            // Kiểm tra ghép đôi
            for (int i = 0; i < _pendingCards.Count; i++)
            {
                if (Card.CheckPairMatch(_pendingCards[i], card))
                {
                    Card matchedCard = _pendingCards[i];

                    card.MoveTo(GetEmptySlotPos(), CARD_MOVE_TIME, () =>
                    {
                        MergeCards(matchedCard, card);
                    });
                    _pendingCards.RemoveAt(i);

                    UpdateProgress();
                    return;
                }
            }

            _pendingCards.Add(card);
            SortCards();
            UpdateProgress();
            if (_pendingCards.Count == maxCapacity)
                GamePlayEvent.GameLose?.Invoke();
        }
        void UpdateProgress()
        {
            _pendingCardIdList.Clear();
            for (int i = 0; i < _pendingCards.Count; i++)
            {
                _pendingCardIdList.Add(_pendingCards[i].data.id);
            }
            BoardManager.instance.progress.pending = _pendingCardIdList;
            BoardManager.instance.SaveProgress();
        }
        public void Undo()
        {
            if (CanUndo())
                return;


            Card card = _pendingCards[_pendingCards.Count - 1];

            _pendingCards.RemoveAt(_pendingCards.Count - 1);

            BoardManager.instance.ActiveBoosterUndo(card);

            SortCards();
        }

        Vector2 GetEmptySlotPos()
        {
            return _slots[_pendingCards.Count].position;
        }
        void SortCards()
        {
            for (int i = 0; i < _pendingCards.Count; i++)
            {
                _pendingCards[i].MoveTo(_slots[i].position, CARD_MOVE_TIME);
            }
        }

        public List<int> GetPendingFaces()
        {
            List<int> result = new();

            foreach (Card card in _pendingCards)
            {
                if (card != null)
                    result.Add(card.data.faceId);
            }

            return result;
        }
        // Tile ids of the cards waiting in Pending, in slot order.
        public List<int> GetPendingCardIds()
        {
            List<int> result = new();

            foreach (Card card in _pendingCards)
            {
                if (card != null)
                    result.Add(card.data.id);
            }

            return result;
        }

        // Puts cards back into the Pending slots (resuming a saved level).
        public void RestoreCards(List<Card> cards)
        {
            _pendingCards.Clear();

            foreach (Card card in cards)
            {
                if (card == null || _pendingCards.Count >= maxCapacity)
                    continue;

                card.transform.DOKill();
                card.ViewHint(false);
                card.SetInteractable(false);
                card.SetSortingOrder(PENDING_ORDER);
                card.transform.localScale = Vector3.one * _cardScale;
                card.transform.position = _slots[_pendingCards.Count].position;
                _pendingCards.Add(card);
            }
        }
        public int EmptySlotCount()
        {
            return maxCapacity - _pendingCards.Count;
        }
        void MergeCards(Card cardL, Card cardR)
        {
            cardL.SetSortingOrder(MERGE_ORDER);
            cardR.SetSortingOrder(MERGE_ORDER);
            Vector3 midPoint = Vector3.Lerp(cardL.rightEgdePos, cardR.leftEdgePos, 0.5f);

            Vector3 mergePointL = midPoint + cardL.GetRightEdgeOffset();
            Vector3 mergePointR = midPoint + cardR.GetLeftEdgeOffset();

            Sequence seqL = DOTween.Sequence();
            seqL.Append(cardL.MoveTo(cardL.transform.position + Vector3.left, MERGE_OUT_DURATION))
                .Append(cardL.MoveTo(mergePointL, MERGE_IN_DURATION));
            Sequence seqR = DOTween.Sequence();
            seqR.Append(cardR.MoveTo(cardR.transform.position + Vector3.right, MERGE_OUT_DURATION))
                .Append(cardR.MoveTo(mergePointR, MERGE_IN_DURATION))
                .OnComplete(() =>
                {
                    BoardManager.instance.RemovePair(cardL.data.id, cardR.data.id);
                    SortCards();
                });
        }
        public void AutoComplete(int pairCount)
        {
            _autoCompleteCount += pairCount;
            if (_isAutoMatching == false)
                StartCoroutine(IEAutoComplete());
        }
        IEnumerator IEAutoComplete()
        {
            WaitForSeconds wait = new WaitForSeconds(1);
            _isAutoMatching = true;
            GamePlayEvent.PauseInput?.Invoke(true, this);
            while (_autoCompleteCount > 0)
            {
                _autoCompleteCount--;
                yield return wait;
                //check pending first
                if (_pendingCards.Count > 0)
                {
                    bool matched = false;
                    for (int i = _pendingCards.Count - 1; i >= 0; i--)
                    {
                        if (matched)
                            break;
                        List<Card> list = BoardManager.instance.FindCardByFaceId(_pendingCards[i].data.faceId);
                        foreach (Card card in list)
                        {
                            if (BoardManager.instance.IsCardFree(card))
                            {
                                BoardManager.instance.SelectCard(card);
                                matched = true;
                                break;
                            }
                        }
                    }
                    if (matched)
                        continue;
                }
                //find pair on board
                if (BoardManager.instance.GetHint(out HintResult hint))
                {
                    BoardManager.instance.SelectCardPair(hint.firstIndex, hint.secondIndex);
                }
                else
                {
                    _autoCompleteCount = 0;
                }
            }
            _isAutoMatching = false;
            GamePlayEvent.PauseInput?.Invoke(false, this);
        }
        public void ResetPendingCards()
        {
            while (CanUndo())
            {
                Card card = _pendingCards[_pendingCards.Count - 1];

                _pendingCards.RemoveAt(_pendingCards.Count - 1);

                BoardManager.instance.RestorePendingCard(card);

            }
            SortCards();
        }
        public bool CanUndo()
        {
            return _pendingCards.Count > 0;
        }
    }
}
