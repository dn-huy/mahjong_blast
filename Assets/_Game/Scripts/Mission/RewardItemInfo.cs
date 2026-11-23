using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardItemInfo : MonoBehaviour
{
    [SerializeField] Image _icon;
    [SerializeField] TextMeshProUGUI _countTmp;
    public void Show(Sprite icon, int quantity)
    {
        gameObject.SetActive(true);
        _icon.sprite = icon;
        _countTmp.SetText(quantity.ToString());
    }
}
