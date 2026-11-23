using TMPro;
using UnityEngine;

namespace GamePlay
{
    public class EffectAutoComplete : CardCompleteEffect
    {
        [SerializeField] int _pairCount;
        [SerializeField] TextMeshPro _countTmp;
        private void Awake()
        {
            _countTmp.SetText(_pairCount.ToString());
        }
        public override void Active()
        {
            BoardManager.instance.AutoComplete(_pairCount);
        }
    }
}
