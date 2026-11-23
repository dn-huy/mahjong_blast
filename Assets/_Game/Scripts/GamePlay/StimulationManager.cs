using Sirenix.OdinInspector;
using UnityEngine;

namespace GamePlay
{
    public class StimulationManager : MonoBehaviour
    {
        [SerializeField] Stimulation _stimulation;
        [SerializeField] Sprite[] _imgList;
        [SerializeField] Vector2 _spawnRange;
        private void OnEnable()
        {
            GamePlayEvent.CompleteCardPair += OnCompleteCardPair;
        }
        private void OnDisable()
        {
            GamePlayEvent.CompleteCardPair -= OnCompleteCardPair;
        }
        [Button]
        void OnCompleteCardPair(int point)
        {
            Vector3 spawnPoint = transform.position + new Vector3(Random.Range(-_spawnRange.x, _spawnRange.x), Random.Range(-_spawnRange.y, _spawnRange.y));
            _stimulation.Show(_imgList[Random.Range(0, _imgList.Length)], spawnPoint);
        }
    }
}
