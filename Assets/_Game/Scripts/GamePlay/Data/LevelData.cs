using System;
using System.Collections.Generic;

namespace GamePlay
{
    [Serializable]
    public class LevelData
    {
        public int level;
        public int seed;

        public List<Tile> tiles = new List<Tile>();

        // Mỗi hai ID liên tiếp là một cặp được giải
        public List<int> solution = new List<int>();

        public int TotalTiles => tiles.Count;
    }
}