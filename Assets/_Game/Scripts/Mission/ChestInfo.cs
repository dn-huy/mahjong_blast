using TMPro;
using UnityEngine;

public class ChestInfo : MonoBehaviour
{
    [SerializeField] RewardItemInfo[] _items;
    [SerializeField] RectTransform _container;
    [SerializeField] float _itemWitdh;
    [SerializeField] float _padding = 50f;
    public void Show(Vector3 position, RewardItem[] rewards)
    {
        gameObject.SetActive(true);
        transform.position = position;
        int count = 0;
        for (int i = 0; i < _items.Length; i++)
        {
            if (i < rewards.Length)
            {
                _items[i].Show(rewards[i].item.icon, rewards[i].quantity);
                count++;
            }
            else
                _items[i].gameObject.SetActive(false);
        }
        _container.sizeDelta = new Vector2(count * _itemWitdh + _padding, _container.sizeDelta.y);
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
