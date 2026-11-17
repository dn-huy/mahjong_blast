using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Base
{
    public class ScaleObjectWithScreenRatio : MonoBehaviour
    {
        [Tooltip("Vertical screen ratio smaller than this will be scaled down")]
        [SerializeField] Vector2 _minRatio = new Vector2(9, 21);
        public float scaleRatio { get; private set; } = 1;
        private void Awake()
        {
            float ratio = _minRatio.x / _minRatio.y;
            float currentRatio = (float)Screen.width / Screen.height;
            if (currentRatio < ratio)
            {
                scaleRatio = currentRatio / ratio;
                transform.localScale = Vector3.one * scaleRatio;
            }
        }
    }
}
