using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GamePlay
{
    public class ScoreCalculator : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI _scoreTmp;
        [SerializeField] Image _comboFill;
        [SerializeField] TextMeshProUGUI _multiplyTmp;
        [SerializeField] TextMeshProUGUI _pairCountTmp;
        int _score;
        public int score => _score;
        int _tempPoint;
        int _pairCount;
        ScoreConfigSO _config;
        const float ANIM_DURATION = 0.5f;
        private void Awake()
        {
            _config = GlobalObject.instance.dataManager.scoreConfigSO;
        }
        private void OnEnable()
        {
            GamePlayEvent.CompleteCardPair += OnCompleteCardPair;
            GamePlayEvent.LevelStart += OnLevelStart;
            GamePlayEvent.RestoreGameProgress += OnRestoreGame;
        }
        private void OnDisable()
        {
            GamePlayEvent.CompleteCardPair -= OnCompleteCardPair;
            GamePlayEvent.LevelStart -= OnLevelStart;
            GamePlayEvent.RestoreGameProgress -= OnRestoreGame;
        }
        #region Event
        void OnCompleteCardPair()
        {
            _pairCount++;
            ScoreConfigSO.ComboData combo = GetComboData(_pairCount);
            int earnScore = Mathf.RoundToInt(_config.basePoint * combo.multiply);
            _score += earnScore;

            BoardManager.instance.progress.completedPair = _pairCount;
            BoardManager.instance.progress.score = _score;
            BoardManager.instance.SaveProgress();
            GamePlayEvent.CollectScore?.Invoke(earnScore);
            UpdateUI(true);
        }
        void OnRestoreGame(LevelProgressData data)
        {
            _score = data.score;
            _pairCount = data.completedPair;
            UpdateUI(true);
        }
        void OnLevelStart()
        {
            _score = _tempPoint = 0;
            _pairCount = 0;
            UpdateUI(false);
        }
        #endregion
        void UpdateUI(bool animation)
        {
            int totalPair = _pairCount;
            ScoreConfigSO.ComboData[] comboList = _config.comboDatas;
            ScoreConfigSO.ComboData combo = comboList[comboList.Length - 1];
            for (int i = 0; i < comboList.Length; i++)
            {
                if (totalPair - comboList[i].nextComboRequire >= 0)
                {
                    totalPair -= comboList[i].nextComboRequire;
                    continue;
                }
                combo = comboList[i];
                break;
            }
            bool maxCombo = combo.nextComboRequire == 0;
            float fill = maxCombo ? 1 : (float)totalPair / combo.nextComboRequire;
            if (animation)
            {
                DOTween.To(() => _tempPoint, x => _tempPoint = x, _score, ANIM_DURATION).OnUpdate(() =>
                {
                    _scoreTmp.SetText(_tempPoint.ToString());
                });
                _comboFill.DOFillAmount(fill, ANIM_DURATION);
            }
            else
            {
                _tempPoint = _score;
                _scoreTmp.SetText(_score.ToString());
                _comboFill.fillAmount = fill;
            }
            if (maxCombo)
                _pairCountTmp.SetText("max");
            else
                _pairCountTmp.SetText($"{totalPair}/{combo.nextComboRequire}");
            _multiplyTmp.SetText($"x{combo.multiply}");
        }
        ScoreConfigSO.ComboData GetComboData(int totalPair)
        {
            ScoreConfigSO.ComboData[] comboList = _config.comboDatas;
            for (int i = 0; i < comboList.Length; i++)
            {
                totalPair -= comboList[i].nextComboRequire;
                if (totalPair < 0)
                    return comboList[i];
            }
            return comboList[comboList.Length - 1];
        }
    }
}
