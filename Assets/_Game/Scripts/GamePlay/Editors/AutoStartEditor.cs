using UnityEngine;
namespace GamePlay
{
    public class AutoStartEditor : MonoBehaviour
    {
        [SerializeField] bool _autoStart;
        bool _isActivated;
        private void OnEnable()
        {
            GamePlayEvent.ActiveGamePlay += OnActiveGame;
        }
        private void OnDisable()
        {
            GamePlayEvent.ActiveGamePlay -= OnActiveGame;
        }
        void Start()
        {
            if (_autoStart)
                Invoke(nameof(ActiveGame), 0.5f);
        }
        void ActiveGame()
        {
            if (_isActivated == false)
            {
                OnActiveGame();
                GamePlayEvent.ActiveGamePlay?.Invoke();
            }
        }
        void OnActiveGame()
        {
            _isActivated = true;
        }
    }
}
