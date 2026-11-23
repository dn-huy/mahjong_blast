using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GamePlay
{
    public class ButtonBooster : MonoBehaviour
    {
        [SerializeField] Button _button;
        [SerializeField] GameObject _count;
        [SerializeField] TextMeshProUGUI _countTmp;
        public void AddListener(UnityAction callback)
        {
            _button.onClick.AddListener(callback);
        }
        public void UpdateCount(int count)
        {
            _countTmp.SetText(count.ToString());
            _count.SetActive(count > 0);
        }
    }
}
