using UnityEngine;
using UnityEngine.Events;

namespace GamePlay
{
    public static class GamePlayEvent
    {
        public static UnityAction GameLose;
        public static UnityAction GameWin;
        public static UnityAction GameRevive;
        public static UnityAction LevelStart;
        public static UnityAction<bool> HighlightActiveCard;
        public static UnityAction<bool> EnableSelectPair;
        public static UnityAction<bool> EnableDragCard;
        public static UnityAction CompleteCardPair;
        public static UnityAction<int> CollectScore;
        public static UnityAction<bool, object> PauseInput;
        public static UnityAction ActiveBooster;
        public static UnityAction ActiveGamePlay;
        public static UnityAction<LevelProgressData> RestoreGameProgress;
        public static UnityAction<int, int> HintFound;
        public static UnityAction<int> LevelScore;
        public static UnityAction FullCombo;
    }
}
