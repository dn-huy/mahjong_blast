using UnityEngine;
using UnityEngine.Events;

namespace GamePlay
{
    public static class GamePlayEvent
    {
        public static UnityAction GameLose;
        public static UnityAction GameWin;
        public static UnityAction LevelStart;
        public static UnityAction<bool> HighlightActiveCard;
        public static UnityAction<bool> EnableSelectPair;
        public static UnityAction<bool> EnableDragCard;
        public static UnityAction<int> CompleteCardPair;
        public static UnityAction<int> RestoreScore;
        public static UnityAction<bool, object> PauseInput;
        public static UnityAction ActiveBooster;
        public static UnityAction ActiveGamePlay;
        public static UnityAction<int, int> HintFound;
    }
}
