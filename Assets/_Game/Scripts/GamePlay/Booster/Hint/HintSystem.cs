
using System.Collections.Generic;

namespace GamePlay
{
    public static class HintSystem
    {
        public sealed class Workspace
        {
            internal readonly List<int> freeTiles = new List<int>();
            internal readonly Dictionary<int, int> faceMap =
                new Dictionary<int, int>();
        }

        // Tương thích với code cũ.
        public static bool TryGetHint(
            List<Tile> tiles,
            bool[] removed,
            out HintResult hint)
        {
            hint = new HintResult(-1, -1);

            if (!IsValidInput(tiles, removed))
                return false;

            Geometry.GeometryIndex geometry =
                Geometry.CreateIndex(tiles);

            return TryGetHint(
                tiles,
                removed,
                geometry,
                new Workspace(),
                out hint
            );
        }

        // Phiên bản tối ưu: tái sử dụng GeometryIndex và Workspace.
        public static bool TryGetHint(
            List<Tile> tiles,
            bool[] removed,
            Geometry.GeometryIndex geometry,
            Workspace workspace,
            out HintResult hint)
        {
            hint = new HintResult(-1, -1);

            if (!IsValidInput(tiles, removed) ||
                geometry == null ||
                workspace == null)
                return false;

            List<int> freeTiles = workspace.freeTiles;
            Dictionary<int, int> faceMap = workspace.faceMap;

            freeTiles.Clear();
            faceMap.Clear();

            Rules.GetFreeTiles(
                tiles,
                removed,
                geometry,
                freeTiles
            );

            for (int i = 0; i < freeTiles.Count; i++)
            {
                int index = freeTiles[i];
                int faceId = tiles[index].faceId;

                if (faceId < 0)
                    continue;

                if (faceMap.TryGetValue(faceId, out int firstIndex))
                {
                    hint = new HintResult(firstIndex, index);
                    return true;
                }

                faceMap.Add(faceId, index);
            }

            return false;
        }

        private static bool IsValidInput(
            List<Tile> tiles,
            bool[] removed)
        {
            return tiles != null &&
                   removed != null &&
                   tiles.Count == removed.Length;
        }
    }
}
