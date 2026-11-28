using UnityEngine;

namespace Base
{
    public class DataManager : MonoBehaviour
    {
        SettingData _settingData;
        public SettingData settingData => _settingData;
        GlobalVariable _globalVar;
        public GlobalVariable globalVar => _globalVar;
        [SerializeField] CardCollectionSO _cardCollectionSO;
        public CardCollectionSO cardCollectionSO => _cardCollectionSO;
        [SerializeField] GamePlayConfigSO _gamePlayConfigSO;
        public GamePlayConfigSO gamePlayConfigSO => _gamePlayConfigSO;
        public GameData gameData { get; private set; }
        [SerializeField] MissionSO[] _missionList;
        public MissionSO[] missionList => _missionList;
        [SerializeField] ScoreConfigSO _scoreConfigSO;
        public ScoreConfigSO scoreConfigSO => _scoreConfigSO;
        [SerializeField] LevelRewardSO _levelRewardSO;
        public LevelRewardSO levelRewardSO => _levelRewardSO;
        private void Awake()
        {
            _settingData = new();
            _globalVar = new();
            gameData = new();
        }
        public MissionSO GetMission(int missionId)
        {
            foreach (MissionSO ms in _missionList)
                if (ms.id == missionId)
                    return ms;
            return null;
        }
    }
}
