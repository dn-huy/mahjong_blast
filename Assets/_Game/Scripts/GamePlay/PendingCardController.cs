
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public class PendingCardController : MonoBehaviour
    {
        private List<Card> _pendingCards = new();
        private List<Card> _undoHistory = new();

        public List<Card> pendingCards => _pendingCards;

        [SerializeField] Transform[] _slots;

        public int maxCapacity => _slots.Length;
        public bool CanUndo => _undoHistory.Count > 0;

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
            _undoHistory.Clear();
        }

        public void AddCard(Card card)
        {
            if (card == null || _pendingCards.Count >= maxCapacity)
                return;

            card.SetHint(false);

            BoardManager.instance.SelectTile(card.data.id);

            // Kiểm tra ghép đôi
            for (int i = 0; i < _pendingCards.Count; i++)
            {
                if (_pendingCards[i].data.faceId == card.data.faceId)
                {
                    Card matchedCard = _pendingCards[i];

                    // Card đã ghép đôi không còn có thể Undo
                    _undoHistory.Remove(matchedCard);

                    BoardManager.instance.RemovePair(
                        card.data.id,
                        matchedCard.data.id
                    );

                    _pendingCards.RemoveAt(i);

                    SortCards();
                    return;
                }
            }

            _pendingCards.Add(card);

            // Lưu lịch sử Undo
            _undoHistory.Add(card);

            card.SetInteractable(false);

            SortCards();

            if (_pendingCards.Count == maxCapacity)
                GamePlayEvent.GameLose?.Invoke();
        }

        public void Undo()
        {
            if (!CanUndo)
                return;

            int lastIndex = _undoHistory.Count - 1;

            Card card = _undoHistory[lastIndex];

            _undoHistory.RemoveAt(lastIndex);

            if (card == null)
                return;

            int pendingIndex = _pendingCards.IndexOf(card);

            if (pendingIndex < 0)
                return;

            _pendingCards.RemoveAt(pendingIndex);

            BoardManager.instance.RestorePendingCard(card);

            SortCards();
        }

        void SortCards()
        {
            for (int i = 0; i < _pendingCards.Count; i++)
            {
                if (_pendingCards[i] == null)
                    continue;

                _pendingCards[i].transform.DOKill();

                _pendingCards[i].transform.DOMove(
                    _slots[i].position,
                    CardMoveTime
                );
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
    }
}
