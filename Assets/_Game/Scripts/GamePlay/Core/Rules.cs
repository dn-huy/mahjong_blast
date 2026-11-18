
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

        // Trả về các tile phải gỡ để tile `index` trở thành free.
        // - Tile đã bị remove hoặc đang free: result rỗng.
        // - Tile đè lên: luôn nằm trong kết quả.
        // - Chỉ bị chặn khi cả trái và phải đều bị chặn. Mặc định chỉ lấy bên
        //   có ít blocker hơn (bothSides = true để lấy cả hai bên).
        public static void GetBlockers(
            int index,
            List<Tile> tiles,
            bool[] removed,
            Geometry.GeometryIndex geometry,
            List<int> result,
            bool bothSides = false)
        {
            result.Clear();

            if (index < 0 || index >= tiles.Count || removed[index])
                return;

            Tile tile = tiles[index];

            geometry.GetCoveringTiles(tile, removed, result);

            int start = result.Count;
            geometry.GetLeftBlockers(tile, removed, result);
            int leftCount = result.Count - start;

            geometry.GetRightBlockers(tile, removed, result);
            int rightCount = result.Count - start - leftCount;

            // Một bên trống thì hai bên không còn là blocker.
            if (leftCount == 0 || rightCount == 0)
            {
                result.RemoveRange(start, result.Count - start);
                return;
            }

            if (bothSides)
                return;

            if (leftCount <= rightCount)
                result.RemoveRange(start + leftCount, rightCount);
            else
                result.RemoveRange(start, leftCount);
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
