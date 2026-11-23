using UnityEngine;

[System.Serializable]
public struct DifficultySettings
{
    [Min(1)]
    [Tooltip("Số cặp tile của level ở độ khó này (tổng tile = 2 x số cặp).")]
    public int totalPair;

    [Range(0.2f, 0.9f)]
    [Tooltip("Tỷ lệ tile đặt ở layer đáy. Càng thấp board càng chồng cao. Nếu vượt sức chứa layer đáy của board thì tự giới hạn theo board.")]
    public float baseRatio;

    public DifficultySettings(int totalPair, float baseRatio)
    {
        this.totalPair = totalPair;
        this.baseRatio = baseRatio;
    }
}

[CreateAssetMenu(fileName = "GamePlayConfigSO", menuName = "Scriptable Objects/GamePlayConfigSO")]
public class GamePlayConfigSO : ScriptableObject
{
    public int pairPoint = 200;
    [SerializeField] Vector2Int _seedRange = new Vector2Int(10000, 12000);
    public int seed => Random.Range(_seedRange.x, _seedRange.y);

    [Header("Board")]
    public int minLayers = 1;
    public int maxLayers = 5;

    [Header("Tile")]
    public float tileWidth = 1f;
    public float tileHeight = 1.25f;

    [Header("Visual")]
    public float layerOffsetX = 0.15f;
    public float layerOffsetY = 0.15f;

    [Header("Generation")]
    public int maxAttempts = 30;
    public int searchLimit = 300000;


    [SerializeField] int _maxDifficulty = 5;

    [Header("Difficulty - Layout")]
    [Tooltip("Phần tử 0 = Difficulty 1 ... phần tử 4 = Difficulty 5. Số phần tử tự khớp với Max Difficulty.")]
    public DifficultySettings[] difficultySettings =
    {
        new DifficultySettings(35, 0.55f),
        new DifficultySettings(35, 0.55f),
        new DifficultySettings(35, 0.55f),
        new DifficultySettings(35, 0.50f),
        new DifficultySettings(35, 0.40f),
    };

    [Header("Board Bounds")]
    [Tooltip("Kích thước hình chữ nhật giới hạn board theo World Unit.")]
    public Vector2 boardSize = new Vector2(12f, 8f);

    public int GetDifficulty(int level)
    {
        int dif = level % _maxDifficulty;
        if (dif == 0)
            return _maxDifficulty;
        return dif;
    }

    public DifficultySettings GetDifficultySettings(int difficulty)
    {
        if (difficultySettings == null || difficultySettings.Length == 0)
            return new DifficultySettings(35, 0.5f);

        int index = Mathf.Clamp(difficulty - 1, 0, difficultySettings.Length - 1);
        return difficultySettings[index];
    }

    public int GetTotalPair(int difficulty)
    {
        return Mathf.Max(1, GetDifficultySettings(difficulty).totalPair);
    }

    public float GetBaseRatio(int difficulty)
    {
        return Mathf.Clamp(GetDifficultySettings(difficulty).baseRatio, 0.05f, 0.95f);
    }

    // Keep the table length in sync with Max Difficulty; new entries copy the last one.
    private void OnValidate()
    {
        int count = Mathf.Max(1, _maxDifficulty);

        if (difficultySettings != null && difficultySettings.Length == count)
            return;

        DifficultySettings[] old = difficultySettings ?? new DifficultySettings[0];
        DifficultySettings[] resized = new DifficultySettings[count];

        for (int i = 0; i < count; i++)
        {
            if (i < old.Length)
                resized[i] = old[i];
            else
                resized[i] = old.Length > 0 ? old[old.Length - 1] : new DifficultySettings(35, 0.5f);
        }

        difficultySettings = resized;
    }
}
