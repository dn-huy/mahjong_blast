
using UnityEngine;

namespace GamePlay
{
    public class Validator
    {
        public static bool Validate(LevelData data)
        {
            if (data == null || data.tiles == null)
                return false;

            if (data.tiles.Count % 2 != 0)
                return false;

            bool[] removed = new bool[data.tiles.Count];

            if (data.solution == null ||
                data.solution.Count != data.tiles.Count)
                return false;

            // Tạo GeometryIndex một lần.
            Geometry.GeometryIndex geometry =
                Geometry.CreateIndex(data.tiles);

            for (int i = 0; i < data.solution.Count; i += 2)
            {
                int a = data.solution[i];
                int b = data.solution[i + 1];

                if (a < 0 || b < 0 ||
                    a >= data.tiles.Count ||
                    b >= data.tiles.Count ||
                    a == b)
                    return false;

                if (removed[a] || removed[b])
                    return false;

                if (data.tiles[a].faceId !=
                    data.tiles[b].faceId)
                    return false;

                if (!Rules.IsFree(
                        a, data.tiles, removed, geometry) ||
                    !Rules.IsFree(
                        b, data.tiles, removed, geometry))
                    return false;

                removed[a] = true;
                removed[b] = true;
            }

            return true;
        }
    }
}
