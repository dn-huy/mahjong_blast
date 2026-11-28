using System.Collections.Generic;
using Unity.AppUI.Redux;
using UnityEngine;

// One tile of a saved level. Position (x, y, layer) and face are enough to rebuild
// the exact board; state tells where the card is when the level is resumed.
[System.Serializable]
public class SavedTile
{
    public const int OnBoard = 0;
    public const int Matched = 1;
    public const int Pending = 2;

    public int id;
    public int x;
    public int y;
    public int layer;
    public int faceId;
    public int state;
    public int effect = -1;
}

// Progress of an unfinished level: every card (board / matched / Pending), the
// order of the Pending slots, and the score. Stored as JSON through GameData.
[System.Serializable]
public class LevelProgressData
{
    public string version;
    public int level;
    public int score;
    public List<SavedTile> tiles = new List<SavedTile>();
    public List<int> pending = new List<int>();
    public int completedPair;
    public LevelProgressData(
        int level,
        int score,
        int completedPair,
        List<GamePlay.Tile> boardTiles,
        bool[] removed,
        List<int> pendingIds,
        int[] effectIndex)
    {
        this.level = level;
        this.score = score;
        this.completedPair = completedPair;

        version = Application.version;

        pending.AddRange(pendingIds);
        UpdateTiles(boardTiles, removed, effectIndex);
    }
    public void UpdateTiles(List<GamePlay.Tile> boardTiles, bool[] removed, int[] effectIndex)
    {
        tiles.Clear();
        HashSet<int> pendingSet = new HashSet<int>(pending);
        foreach (GamePlay.Tile tile in boardTiles)
        {
            int state = pendingSet.Contains(tile.id)
                ? SavedTile.Pending
                : removed[tile.id] ? SavedTile.Matched : SavedTile.OnBoard;

            tiles.Add(new SavedTile
            {
                id = tile.id,
                x = tile.x,
                y = tile.y,
                layer = tile.layer,
                faceId = tile.faceId,
                state = state,
                effect = effectIndex != null && tile.id < effectIndex.Length ? effectIndex[tile.id] : -1
            });
        }
    }
    // Integrity check: a save that fails it is discarded and a new level is generated.
    public bool IsValid(int currentLevel, int pendingCapacity)
    {
        if (version != Application.version || level != currentLevel)
            return false;

        if (tiles == null || tiles.Count == 0 || pending == null)
            return false;

        // A full Pending means the level was already lost.
        if (pending.Count >= pendingCapacity)
            return false;

        int onBoard = 0;
        int inPending = 0;
        Dictionary<int, int> faceCount = new Dictionary<int, int>();

        for (int i = 0; i < tiles.Count; i++)
        {
            SavedTile tile = tiles[i];

            if (tile == null || tile.id != i || tile.faceId < 0)
                return false;

            if (tile.state == SavedTile.Matched)
                continue;

            if (tile.state == SavedTile.OnBoard)
                onBoard++;
            else if (tile.state == SavedTile.Pending)
                inPending++;
            else
                return false;

            faceCount.TryGetValue(tile.faceId, out int count);
            faceCount[tile.faceId] = count + 1;
        }

        // Nothing left on the board means the level was already won.
        if (onBoard == 0 || inPending != pending.Count)
            return false;

        HashSet<int> seen = new HashSet<int>();

        foreach (int id in pending)
        {
            if (id < 0 || id >= tiles.Count || tiles[id].state != SavedTile.Pending || !seen.Add(id))
                return false;
        }

        // Every face still in play must be complete (a Pending card keeps its partner on the board).
        foreach (KeyValuePair<int, int> entry in faceCount)
        {
            if (entry.Value % 2 != 0)
                return false;
        }

        return true;
    }

    public List<GamePlay.Tile> ToTiles()
    {
        List<GamePlay.Tile> result = new List<GamePlay.Tile>(tiles.Count);

        foreach (SavedTile tile in tiles)
            result.Add(new GamePlay.Tile(tile.id, tile.x, tile.y, tile.layer) { faceId = tile.faceId });

        return result;
    }
}
