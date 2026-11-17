using TMPro;
using UnityEngine;

namespace Base
{
    public class FPSCounter : MonoBehaviour
    {
        [SerializeField] TMP_Text _fpsTmp;
        [SerializeField] float _updateInterval = 0.5f;
        uint _frameCount;
        float _deltaTime;

        private void Update()
        {
            _frameCount++;
            _deltaTime += Time.deltaTime;

            if (_deltaTime >= _updateInterval)
            {
                _fpsTmp.text = Mathf.RoundToInt(_frameCount / _deltaTime).ToString();
                _deltaTime = _frameCount = 0;
            }
        }
    }
}
