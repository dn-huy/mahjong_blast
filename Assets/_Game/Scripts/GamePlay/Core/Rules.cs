
using System.Collections.Generic;

namespace GamePlay
{
    public static class Rules
    {
        public static bool IsFree(
            int index,
            List<Tile> tiles,
            bool[] removed,
            Geometry.GeometryIndex geometry)
        {
            if (removed[index])
                return false;

            Tile tile = tiles[index];

            if (geometry.IsCovered(tile, removed))
                return false;

            bool leftBlocked =
                geometry.IsLeftBlocked(tile, removed);

            bool rightBlocked =
                geometry.IsRightBlocked(tile, removed);

            return !leftBlocked || !rightBlocked;
        }

        public static List<int> GetFreeTiles(
            List<Tile> tiles,
            bool[] removed,
            Geometry.GeometryIndex geometry)
        {
            List<int> result = new List<int>(tiles.Count);

            GetFreeTiles(tiles, removed, geometry, result);

            return result;
        }

        public static void GetFreeTiles(
            List<Tile> tiles,
            bool[] removed,
            Geometry.GeometryIndex geometry,
            List<int> result)
        {
            result.Clear();

            for (int i = 0; i < tiles.Count; i++)
            {
                if (IsFree(i, tiles, removed, geometry))
                    result.Add(i);
            }
        }

        public static bool HasAvailableMove(
            List<Tile> tiles,
            bool[] removed)
        {
            return HintSystem.TryGetHint(
                tiles,
                removed,
                out _
            );
        }
    }
}
