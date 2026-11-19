using Base.Helper;
using Base.Pool2;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

namespace GamePlay
{
    public class Card : PoolComponent
    {
        public Tile data { get; private set; }

        [SerializeField] BoxCollider2D _collider;

        [SerializeField] SpriteRenderer _face;
        [SerializeField] SortingGroup _group;
        public int layer => _group.sortingOrder;
        [SerializeField] SpriteRenderer _shadow;
        [SerializeField] GameObject _hintEffect;
        [SerializeField] GameObject _blockedEffect;
        Vector3 _initPos;
        const float ShakeOffset = 0.5f;
        const float ShakeDurationStep = 0.1f;
        Sequence _sequence;
        public void Initialize(Tile data, Sprite sprite, bool firstInit)
        {
            this.data = data;

            _face.sprite = sprite;
            ResetSortingOrder();
            SetInteractable(true);
            if (firstInit)
                _initPos = transform.position;
        }
        public void ResetSortingOrder()
        {
            SetSortingOrder(data.layer);
        }
        public void SetSortingOrder(int sortingOrder)
        {
            _group.sortingOrder = sortingOrder * 10;
            _shadow.sortingOrder = sortingOrder * 10 - 1;
        }
        public void Remove()
        {
            Destroy(gameObject);
        }

        public void SetInteractable(bool interactable)
        {
            _collider.enabled = interactable;
        }
        public void ViewHint(bool active)
        {
            _hintEffect.SetActive(active);
        }
        public void ViewBlocked(bool active)
        {
            _blockedEffect.SetActive(active);
        }
        public void Shake()
        {
            KillTween();
            transform.position = _initPos;

            _sequence = DOTween.Sequence();
            int step = 5;
            for (int i = 0; i < step; i++)
            {
                if (i % 2 == 0)
                    _sequence.Append(transform.DOMoveX(_initPos.x - ShakeOffset, ShakeDurationStep));
                else
                    _sequence.Append(transform.DOMoveX(_initPos.x + ShakeOffset, ShakeDurationStep));
            }
            _sequence.Append(transform.DOMoveX(_initPos.x, ShakeDurationStep));
        }
        public void ReturnOrgPositon()
        {
            MoveTo(_initPos, 0.2f);
        }
        public void MoveTo(Vector3 position, float duration, UnityAction onComplete)
        {
            KillTween();
            transform.DOMove(position, duration).OnComplete(() =>
            {
                onComplete?.Invoke();
            });
        }
        public void MoveTo(Vector3 position, float duration)
        {
            KillTween();
            transform.DOMove(position, duration);
        }
        void KillTween()
        {
            transform.DOKill();
            if (_sequence != null)
                _sequence.Kill();
        }
        public List<Card> GetOverlapCards()
        {
            Collider2D[] colliders = Physics2D.OverlapBoxAll(transform.position, _collider.size, 0, LayerHelper.GetMask(LayerHelper.CARD));
            List<Card> cards = new();
            foreach (Collider2D collider in colliders)
            {
                if (collider.TryGetComponent(out Card card) && card != this)
                    cards.Add(card);
            }
            return cards;
        }
        public static bool CheckPairMatch(Card card1, Card card2)
        {
            return card1.data.faceId == card2.data.faceId;
        }
    }
}
