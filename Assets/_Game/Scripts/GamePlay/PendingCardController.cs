
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public class PendingCardController : MonoBehaviour
    {
        private List<Card> _pendingCards = new();
        public bool _canUndo => _pendingCards.Count > 0;

        [SerializeField] Transform[] _slots;

        public int maxCapacity => _slots.Length;

        const float CardMoveTime = 0.3f;

        private void OnEnable()
        {
            GamePlayEvent.LevelStart += OnLevelStart;
        }

        private void OnDisable()
        {
            GamePlayEvent.LevelStart -= OnLevelStart;
        }

        void OnLevelStart()
        {
            _pendingCards.Clear();
        }

        public void AddCard(Card card)
        {
            if (card == null || _pendingCards.Count >= maxCapacity)
                return;

            card.ViewHint(false);

            BoardManager.instance.RemoveTile(card.data.id);

            // Kiểm tra ghép đôi
            for (int i = 0; i < _pendingCards.Count; i++)
            {
                if (Card.CheckPairMatch(_pendingCards[i], card))
                {
                    Card matchedCard = _pendingCards[i];

                    card.MoveTo(_slots[i].position, CardMoveTime, () =>
                    {
                        BoardManager.instance.RemovePair(card.data.id, matchedCard.data.id);
                    });
                    _pendingCards.RemoveAt(i);

                    SortCards();
                    return;
                }
            }

            _pendingCards.Add(card);
            card.SetSortingOrder(100);
            card.SetInteractable(false);

            SortCards();

            if (_pendingCards.Count == maxCapacity)
                GamePlayEvent.GameLose?.Invoke();
        }

        public void Undo()
        {
            if (!_canUndo)
                return;


            Card card = _pendingCards[_pendingCards.Count - 1];

            _pendingCards.RemoveAt(_pendingCards.Count - 1);

            //if (card == null)
            //    return;

            //int pendingIndex = _pendingCards.IndexOf(card);

            //if (pendingIndex < 0)
            //    return;

            //_pendingCards.RemoveAt(pendingIndex);

            BoardManager.instance.RestorePendingCard(card);

            SortCards();
        }

        void SortCards()
        {
            for (int i = 0; i < _pendingCards.Count; i++)
            {
                _pendingCards[i].MoveTo(_slots[i].position, CardMoveTime);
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
        public int EmptySlotCount()
        {
            return maxCapacity - _pendingCards.Count;
        }
    }
}
