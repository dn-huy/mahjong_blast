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
        [SerializeField] Transform _rightEdge;
        public Vector3 rightEgdePos => _rightEdge.position;
        [SerializeField] Transform _leftEdge;
        public Vector3 leftEdgePos => _leftEdge.position;

        Vector3 _initPos;
        const float ShakeOffset = 0.2f;
        const float ShakeDurationStep = 0.1f;
        Sequence _sequence;
        [SerializeField] Transform _content;
        List<CardCompleteEffect> _completeEffects;
        [SerializeField] BlockEffect _blockEffectPrefab;
        public void Initialize(Tile data, Sprite sprite, bool firstInit)
        {
            this.data = data;

            _face.sprite = sprite;
            ResetSortingOrder();
            SetInteractable(true);
            if (firstInit)
                _initPos = transform.position;
        }
        public void AddSpecialEffect(CardCompleteEffect effectPrefab)
        {
            if (_completeEffects == null)
                _completeEffects = new();
            CardCompleteEffect effect = Instantiate(effectPrefab, _group.transform);
            _completeEffects.Add(effect);
        }
        public void ResetSortingOrder()
        {
            SetSortingOrder(data.layer);
        }
        public void Return2Board(Vector3 position, float duration)
        {
            MoveTo(position, duration);
            DOScale(1, duration);
            ResetSortingOrder();
        }
        public void SetSortingOrder(int sortingOrder)
        {
            _group.sortingOrder = sortingOrder * 10;
            _shadow.sortingOrder = sortingOrder * 10 - 1;
        }
        public void Remove()
        {
            if (_completeEffects != null)
                foreach (CardCompleteEffect effect in _completeEffects)
                    effect.Active();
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
        public Vector3 homePosition => _initPos;

        // Trượt từ ngoài màn hình (startX) về vị trí gốc.
        public void PlaySlideIn(float startX, float duration, float delay)
        {
            KillTween();
            SetInteractable(false);

            Vector3 start = _initPos;
            start.x = startX;
            transform.position = start;

            transform.DOMove(_initPos, duration)
                .SetDelay(delay)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnComplete(() => SetInteractable(true));
        }

        // Trượt từ vị trí hiện tại ra ngoài màn hình (endX).
        public void PlaySlideOut(float endX, float duration, float delay)
        {
            KillTween();
            SetInteractable(false);

            Vector3 end = transform.position;
            end.x = endX;

            transform.DOMove(end, duration)
                .SetDelay(delay)
                .SetEase(Ease.InCubic)
                .SetLink(gameObject);
        }

        public void ReturnOrgPositon()
        {
            MoveTo(_initPos, 0.2f);
        }
        public Tween MoveTo(Vector3 position, float duration, UnityAction onComplete)
        {
            KillTween();
            return transform.DOMove(position, duration).OnComplete(() =>
            {
                onComplete?.Invoke();
            });
        }
        public Tween MoveTo(Vector3 position, float duration, Ease ease = Ease.OutQuad)
        {
            KillTween();
            return transform.DOMove(position, duration).SetEase(ease);
        }
        public void DOScale(float scale, float duration)
        {
            _content.DOKill();
            _content.DOScale(scale, duration);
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
        public Vector3 GetRightEdgeOffset()
        {
            return transform.position - rightEgdePos;
        }
        public Vector3 GetLeftEdgeOffset()
        {
            return transform.position - leftEdgePos;
        }
        public void ShowBlocked(List<Card> blockedList)
        {
            bool blockTop = false;
            Shake();
            foreach (Card card in blockedList)
            {
                if (card.data.layer > data.layer)
                {
                    blockTop = true;
                    card.Shake();
                }
            }
            if (blockTop)
                return;
            foreach (Card card in blockedList)
            {
                if (card.data.layer == data.layer)
                {
                    BlockEffect effect = GamePlayManager.instance.pool.Spawn<BlockEffect>(_blockEffectPrefab);
                    if (card.data.x < data.x)
                    {
                        effect.Show(_leftEdge.position);
                    }
                    else
                    {
                        effect.Show(_rightEdge.position);
                    }
                    card.Shake();
                }
            }
        }
    }
}
