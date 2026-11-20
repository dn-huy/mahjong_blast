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
        private void Awake()
        {
            _settingData = new();
            _globalVar = new();
            gameData = new();
        }
    }
}
