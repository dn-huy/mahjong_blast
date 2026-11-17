using UnityEngine;

namespace Base
{
    public class CameraScaler : MonoBehaviour
    {
        [SerializeField] Camera _mainCam;
        [SerializeField] Orientation _orientation;
        [SerializeField] Vector2 _targetScreenRatio = new Vector2(9, 16);
        float _targetAspect => _targetScreenRatio.x / _targetScreenRatio.y;
        private void Awake()
        {
            if (_orientation == Orientation.Portrait)
            {
                if (_mainCam.orthographic)
                {
                    if (_mainCam.aspect < _targetAspect)
                    {
                        _mainCam.orthographicSize *= _targetAspect / _mainCam.aspect;
                        Debug.Log(_targetAspect / _mainCam.aspect);
                    }
                }
                else
                {
                    float defaultFOV = _mainCam.fieldOfView;
                    float aspectRatio = _mainCam.aspect;
                    float newFOV = Mathf.Rad2Deg * 2 * Mathf.Atan(Mathf.Tan(defaultFOV * Mathf.Deg2Rad / 2) * (_targetScreenRatio.x / (_targetScreenRatio.y * aspectRatio)));
                    if (newFOV > defaultFOV)
                    {
                        _mainCam.fieldOfView = newFOV;
                    }
                }
            }
        }
        enum Orientation
        {
            Portrait,
        }
    }
}
