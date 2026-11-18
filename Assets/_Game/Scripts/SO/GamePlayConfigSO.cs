using UnityEngine;

[CreateAssetMenu(fileName = "GamePlayConfigSO", menuName = "Scriptable Objects/GamePlayConfigSO")]
public class GamePlayConfigSO : ScriptableObject
{
    [Header("Level")]
    public int level = 1;
    public int seed = 12345;

    [Header("Board")]
    public int totalPair = 72;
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


    [Header("Difficulty")]
    [Range(1, 5)]
    public int difficulty = 1;

    [Header("Difficulty - Layout")]
    [Range(0.3f, 0.95f)]
    [Tooltip("Tỷ lệ tile đặt ở layer đáy khi Difficulty = 1.")]
    public float easyBaseRatio = 0.8f;

    [Range(0.2f, 0.9f)]
    [Tooltip("Tỷ lệ tile đặt ở layer đáy khi Difficulty = 5.")]
    public float hardBaseRatio = 0.4f;

    [Header("Difficulty - Solver")]
    [Range(0f, 1f)]
    [Tooltip("0 = ít ưu tiên Difficulty, 1 = ưu tiên mạnh theo Difficulty.")]
    public float solverDifficultyWeight = 0.8f;
    [Header("Board Bounds")]
    [Tooltip("Kích thước hình chữ nhật giới hạn board theo World Unit.")]
    public Vector2 boardSize = new Vector2(12f, 8f);
}
