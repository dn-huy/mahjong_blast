using DG.Tweening;
using TMPro;
using UnityEngine;

namespace GamePlay
{
    public class PointCalculator : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI _pointTmp;
        int _point;
        int _tempPoint;
        private void OnEnable()
        {
            GamePlayEvent.CompleteCardPair += OnCompleteCardPair;
            GamePlayEvent.LevelStart += OnLevelStart;
            GamePlayEvent.RestoreScore += OnRestoreScore;
        }
        private void OnDisable()
        {
            GamePlayEvent.CompleteCardPair -= OnCompleteCardPair;
            GamePlayEvent.LevelStart -= OnLevelStart;
            GamePlayEvent.RestoreScore -= OnRestoreScore;
        }
        #region Event
        void OnCompleteCardPair(int point)
        {
            _point += point;
            UpdatePoint(true);
        }
        void OnRestoreScore(int score)
        {
            _point = score;
            UpdatePoint(true);
        }
        void OnLevelStart()
        {
            _point = _tempPoint = 0;
            UpdatePoint(false);
        }
        #endregion
        void UpdatePoint(bool animation)
        {
            if (animation)
                DOTween.To(() => _tempPoint, x => _tempPoint = x, _point, 0.5f).OnUpdate(() =>
                {
                    _pointTmp.SetText(_tempPoint.ToString());
                });
            else
            {
                _tempPoint = _point;
                _pointTmp.SetText(_point.ToString());
            }
        }
    }
}
