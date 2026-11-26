using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public class Tutorial : MonoBehaviour
    {
        [SerializeField] int _pairCount = 1;
        private void OnEnable()
        {
            GamePlayEvent.HintFound += OnHintFound;
        }
        private void OnDisable()
        {
            GamePlayEvent.HintFound -= OnHintFound;
        }
        void OnHintFound(int id1, int id2)
        {
            List<Card> activeCards = BoardManager.instance.GetActiveCards();
            foreach (Card card in activeCards)
            {
                card.SetInteractable(false);
            }
            BoardManager.instance.GetCard(id1).SetInteractable(true);
            BoardManager.instance.GetCard(id2).SetInteractable(true);
        }
        public void Active()
        {
            BoardManager.instance.ActiveHint();
        }
    }
}
