using Base.Pool2;
using UnityEngine;
using UnityEngine.Rendering;

namespace GamePlay
{
    public class Card : PoolComponent
    {
        public Tile data { get; private set; }

        [SerializeField] Collider2D _collider;

        [SerializeField] SpriteRenderer _face;
        [SerializeField] SortingGroup _group;
        public int layer => _group.sortingOrder;
        [SerializeField] GameObject _hintEffect;
        public void Initialize(
            Tile data,
            Sprite sprite,
            int sortingOrder)
        {
            this.data = data;

            _face.sprite = sprite;
            _group.sortingOrder = sortingOrder;

            SetInteractable(true);
        }

        public void Remove()
        {
            Destroy(gameObject);
        }

        public void SetInteractable(bool interactable)
        {
            _collider.enabled = interactable;
        }
        public void SetHint(bool active)
        {
            _hintEffect.SetActive(active);
        }
    }
}
