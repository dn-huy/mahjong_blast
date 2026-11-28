using UnityEngine;

[CreateAssetMenu(fileName = "ScoreConfigSO", menuName = "Scriptable Objects/ScoreConfig")]
public class ScoreConfigSO : ScriptableObject
{
    [SerializeField] int _basePoint;
    public int basePoint => _basePoint;
    [SerializeField] ComboData[] _comboDatas;
    public ComboData[] comboDatas => _comboDatas;
    [System.Serializable]
    public class ComboData
    {
        [SerializeField] int _nextComboRequire;
        public int nextComboRequire => _nextComboRequire;
        [SerializeField] float _multiply;
        public float multiply => _multiply;
    }
}