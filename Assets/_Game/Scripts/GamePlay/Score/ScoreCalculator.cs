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
        bool _fullCombo;
        [SerializeField] GameObject _newRecord;
        public bool isHighScore => _newRecord.activeSelf;
        private void Awake()
        {
            _config = GlobalObject.instance.dataManager.scoreConfigSO;
        }
        private void OnEnable()
        {
            GamePlayEvent.CompleteCardPair += OnCompleteCardPair;
            GamePlayEvent.LevelStart += OnLevelStart;
            GamePlayEvent.RestoreGameProgress += OnRestoreGame;
            GamePlayEvent.GameWin += OnGameWin;
        }
        private void OnDisable()
        {
            GamePlayEvent.CompleteCardPair -= OnCompleteCardPair;
            GamePlayEvent.LevelStart -= OnLevelStart;
            GamePlayEvent.RestoreGameProgress -= OnRestoreGame;
            GamePlayEvent.GameWin -= OnGameWin;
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

            if (_fullCombo == false && IsFullCombo())
            {
                _fullCombo = true;
                GamePlayEvent.FullCombo?.Invoke();
            }
            UpdateUI(true);
        }
        void OnRestoreGame(LevelProgressData data)
        {
            _score = data.score;
            _pairCount = data.completedPair;
            _fullCombo = IsFullCombo();
            UpdateUI(true);
        }
        void OnLevelStart()
        {
            _score = _tempPoint = 0;
            _pairCount = 0;
            _fullCombo = false;
            UpdateUI(false);
        }
        void OnGameWin()
        {
            GamePlayEvent.LevelScore?.Invoke(_score);
            if (_score > GlobalObject.instance.dataManager.gameData.highScore)
                GlobalObject.instance.dataManager.gameData.highScore = _score;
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
            float fill = _fullCombo ? 1 : (float)totalPair / combo.nextComboRequire;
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
            if (_fullCombo)
                _pairCountTmp.SetText("Full Combo");
            else
                _pairCountTmp.SetText($"{totalPair}/{combo.nextComboRequire}");
            _multiplyTmp.SetText($"x{combo.multiply}");

            if (_score <= GlobalObject.instance.dataManager.gameData.highScore)
                _newRecord.SetActive(false);
            else
                _newRecord.SetActive(true);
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
        bool IsFullCombo()
        {
            return GetComboData(_pairCount).nextComboRequire == 0;
        }
    }
}
