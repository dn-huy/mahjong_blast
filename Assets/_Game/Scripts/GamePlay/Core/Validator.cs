using System.Collections.Generic;

namespace GamePlay
{
    public class Validator
    {
        // Replays data.solution as a sequence of single tile clicks, the same
        // way the game plays it: a click on a free tile either matches a face
        // waiting in Pending (pair removed) or goes into Pending.
        // pendingCapacity <= 0 means unlimited Pending (pair-only solutions).
        public static bool Validate(LevelData data, int pendingCapacity = 0)
        {
            if (data == null || data.tiles == null)
                return false;

            if (data.tiles.Count % 2 != 0)
                return false;

            if (data.solution == null ||
                data.solution.Count != data.tiles.Count)
                return false;

            int capacity = pendingCapacity > 0 ? pendingCapacity : int.MaxValue;
            bool[] removed = new bool[data.tiles.Count];
            List<int> pending = new List<int>();
            Geometry.GeometryIndex geometry = Geometry.CreateIndex(data.tiles);

            for (int i = 0; i < data.solution.Count; i++)
            {
                int a = data.solution[i];

                if (a < 0 || a >= data.tiles.Count)
                    return false;

                if (removed[a])
                    return false;

                if (!Rules.IsFree(a, data.tiles, removed, geometry))
                    return false;

                int face = data.tiles[a].faceId;
                removed[a] = true;

                int idx = pending.IndexOf(face);

                if (idx >= 0)
                {
                    pending.RemoveAt(idx);
                }
                else
                {
                    pending.Add(face);

                    // The game is lost when Pending is full.
                    if (pending.Count >= capacity)
                        return false;
                }
            }

            return pending.Count == 0;
        }
    }
}
