using System.Collections.Generic;
using GamePlay;
using UnityEngine;

// Preset level data for scripted levels (e.g. the tutorial).
// boardTiles are spawned on the board exactly as authored (position + faceId).
// pendingFaceIds are cards placed directly into the Pending slots at level
// start, before the player makes any move.
[CreateAssetMenu(fileName = "FixedLevelSO", menuName = "Scriptable Objects/FixedLevelSO")]
public class FixedLevelSO : ScriptableObject
{
    [System.Serializable]
    public class FixedTile
    {
        public int x;
        public int y;
        public int layer;
        public int faceId;
    }

    [Tooltip("Cards placed on the board at level start.")]
    public List<FixedTile> boardTiles = new List<FixedTile>();

    [Tooltip("Cards placed directly into the Pending slots at level start, in slot order. Must not exceed Pending capacity.")]
    public List<int> pendingFaceIds = new List<int>();

    // Builds a LevelData from this preset. Board tiles get ids 0..N-1 in
    // boardTiles order; pending tiles get the following ids, in
    // pendingFaceIds order, so PendingCardController/BoardManager can tell
    // them apart purely by id range.
    public LevelData BuildLevelData(out int pendingStartId)
    {
        LevelData data = new LevelData();

        int id = 0;

        foreach (FixedTile t in boardTiles)
        {
            Tile tile = new Tile(id, t.x, t.y, t.layer);
            tile.faceId = t.faceId;
            data.tiles.Add(tile);
            id++;
        }

        pendingStartId = id;

        int pendingIndex = 0;

        foreach (int faceId in pendingFaceIds)
        {
            // Pending tiles never render on the board, but they still go
            // through Geometry's (layer, x, y) lookup, so each one needs a
            // position that can't collide with a real board tile. Layer -1
            // is never used by board tiles, and each pending tile gets its
            // own y so pending tiles never collide with each other either.
            Tile tile = new Tile(id, 0, pendingIndex, -1);
            tile.faceId = faceId;
            data.tiles.Add(tile);
            id++;
            pendingIndex++;
        }

        return data;
    }

    public int TotalPendingCount => pendingFaceIds.Count;
    public int TotalBoardCount => boardTiles.Count;
}
