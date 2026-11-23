using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    // Builds solvable boards by reverse construction: the tiles are played out by
    // repeatedly removing free tiles and giving each removed pair the same face.
    // Replaying that order (click a, click b, ...) clears the board, so the board
    // is solvable by construction and needs no search.
    public static class SolvableFaceAssigner
    {
        private const int MaxRestarts = 40;
        private const int PairCandidates = 12;

        // Low difficulty prefers pairing tiles that are close to each other, high
        // difficulty prefers pairs that are far apart (harder to spot).
        private const float DistanceBias = 0.75f;

        public static bool TryAssign(
            List<Tile> tiles,
            List<int> pairFaceIds,
            int difficulty,
            GamePlayConfigSO config,
            System.Random random,
            List<int> solution)
        {
            if (tiles == null || pairFaceIds == null || solution == null)
                return false;

            if (tiles.Count == 0 || tiles.Count % 2 != 0 || pairFaceIds.Count != tiles.Count / 2)
                return false;

            Geometry.GeometryIndex geometry = Geometry.CreateIndex(tiles);
            float exponent = (3f - Mathf.Clamp(difficulty, 1, 5)) * DistanceBias;

            List<int> order = new List<int>(tiles.Count);

            for (int restart = 0; restart < MaxRestarts; restart++)
            {
                if (!TryBuildOrder(tiles, geometry, exponent, config, random, order))
                    continue;

                List<int> faces = new List<int>(pairFaceIds);
                Shuffle(faces, random);

                for (int pair = 0; pair < faces.Count; pair++)
                {
                    tiles[order[pair * 2]].faceId = faces[pair];
                    tiles[order[pair * 2 + 1]].faceId = faces[pair];
                }

                solution.Clear();
                solution.AddRange(order);
                return true;
            }

            return false;
        }

        // Re-deals the faces of the tiles still on the board. Every face waiting in
        // Pending keeps exactly one partner on the board, and the board stays
        // solvable from the current Pending state. `solution` (optional) receives
        // the click order, as indices into boardTiles.
        // Returns false when the face counts are inconsistent or construction fails.
        public static bool TryShuffle(
            List<Tile> boardTiles,
            List<int> pendingFaces,
            int pendingCapacity,
            int difficulty,
            System.Random random,
            List<int> solution = null)
        {
            if (boardTiles == null || boardTiles.Count == 0 || random == null)
                return false;

            if (pendingFaces == null)
                pendingFaces = new List<int>();

            Dictionary<int, int> boardCount = new Dictionary<int, int>();
            int[] originalFaces = new int[boardTiles.Count];

            for (int i = 0; i < boardTiles.Count; i++)
            {
                int face = boardTiles[i].faceId;
                originalFaces[i] = face;
                boardCount.TryGetValue(face, out int count);
                boardCount[face] = count + 1;
            }

            // Every face waiting in Pending needs exactly one partner on the board.
            for (int i = 0; i < pendingFaces.Count; i++)
            {
                int face = pendingFaces[i];

                if (!boardCount.TryGetValue(face, out int count) || count <= 0)
                    return false;

                boardCount[face] = count - 1;
            }

            List<int> pairFaces = new List<int>();

            foreach (KeyValuePair<int, int> entry in boardCount)
            {
                if (entry.Value % 2 != 0)
                    return false;

                for (int i = 0; i < entry.Value / 2; i++)
                    pairFaces.Add(entry.Key);
            }

            if (pendingFaces.Count + pairFaces.Count * 2 != boardTiles.Count)
                return false;

            Geometry.GeometryIndex geometry = Geometry.CreateIndex(boardTiles);
            float exponent = (3f - Mathf.Clamp(difficulty, 1, 5)) * DistanceBias;

            ShuffleBuilder builder = new ShuffleBuilder(
                boardTiles, geometry, pendingCapacity, exponent, random);

            for (int restart = 0; restart < MaxRestarts; restart++)
            {
                if (!builder.Run(pendingFaces, pairFaces))
                    continue;

                // A shuffle must change something (unless there is nothing to change).
                bool changed = boardTiles.Count <= 2;

                for (int i = 0; i < boardTiles.Count && !changed; i++)
                {
                    if (builder.assigned[i] != originalFaces[i])
                        changed = true;
                }

                if (!changed)
                    continue;

                for (int i = 0; i < boardTiles.Count; i++)
                    boardTiles[i].faceId = builder.assigned[i];

                if (solution != null)
                {
                    solution.Clear();
                    solution.AddRange(builder.order);
                }

                return true;
            }

            return false;
        }

        private static bool TryBuildOrder(
            List<Tile> tiles,
            Geometry.GeometryIndex geometry,
            float exponent,
            GamePlayConfigSO config,
            System.Random random,
            List<int> order)
        {
            order.Clear();

            bool[] removed = new bool[tiles.Count];
            List<int> free = new List<int>(tiles.Count);
            List<float> weights = new List<float>(tiles.Count);
            int remaining = tiles.Count;

            while (remaining > 0)
            {
                Rules.GetFreeTiles(tiles, removed, geometry, free);

                if (free.Count < 2)
                    return false;

                bool picked = false;
                int a = -1;
                int b = -1;

                for (int c = 0; c < PairCandidates && !picked; c++)
                {
                    a = free[random.Next(free.Count)];
                    b = PickPartner(a, free, tiles, exponent, config, random, weights);

                    if (b < 0)
                        continue;

                    // Look ahead: after removing the pair at least two tiles must stay
                    // free (unless this was the last pair), otherwise we dead-end.
                    removed[a] = true;
                    removed[b] = true;

                    bool enough = HasAtLeastFree(
                        tiles, removed, geometry, Mathf.Min(2, remaining - 2));

                    removed[a] = false;
                    removed[b] = false;

                    if (!enough)
                        continue;

                    picked = true;
                }

                if (!picked)
                    return false;

                removed[a] = true;
                removed[b] = true;
                order.Add(a);
                order.Add(b);
                remaining -= 2;
            }

            return true;
        }

        // Plays the board out with two kinds of steps: clearing a free pair (which
        // needs a free Pending slot) or matching a free tile with a face already
        // waiting in Pending.
        private sealed class ShuffleBuilder
        {
            private readonly List<Tile> tiles;
            private readonly Geometry.GeometryIndex geometry;
            private readonly int capacity;
            private readonly float exponent;
            private readonly System.Random random;
            private readonly List<int> partnersLeft = new List<int>();
            private readonly List<int> pairsLeft = new List<int>();
            private readonly List<int> free = new List<int>();
            private readonly List<float> weights = new List<float>();
            private bool[] removed;
            private int remaining;

            public readonly int[] assigned;
            public readonly List<int> order = new List<int>();

            public ShuffleBuilder(
                List<Tile> tiles,
                Geometry.GeometryIndex geometry,
                int capacity,
                float exponent,
                System.Random random)
            {
                this.tiles = tiles;
                this.geometry = geometry;
                this.capacity = capacity;
                this.exponent = exponent;
                this.random = random;
                assigned = new int[tiles.Count];
            }

            public bool Run(List<int> pendingFaces, List<int> pairFaces)
            {
                order.Clear();
                removed = new bool[tiles.Count];
                remaining = tiles.Count;

                partnersLeft.Clear();
                partnersLeft.AddRange(pendingFaces);
                Shuffle(partnersLeft, random);

                pairsLeft.Clear();
                pairsLeft.AddRange(pairFaces);
                Shuffle(pairsLeft, random);

                while (remaining > 0)
                {
                    Rules.GetFreeTiles(tiles, removed, geometry, free);

                    // Clicking the first tile of a pair puts it in Pending, so that
                    // needs one more free slot than the faces already waiting.
                    bool canPair = pairsLeft.Count > 0 &&
                                   free.Count >= 2 &&
                                   (capacity <= 0 || partnersLeft.Count + 1 < capacity);
                    bool canPartner = partnersLeft.Count > 0 && free.Count >= 1;

                    if (!canPair && !canPartner)
                        return false;

                    bool preferPartner = canPartner &&
                        (!canPair ||
                         random.NextDouble() <
                         partnersLeft.Count / (double)(partnersLeft.Count + pairsLeft.Count));

                    bool ok = preferPartner
                        ? StepPartner() || (canPair && StepPair())
                        : StepPair() || (canPartner && StepPartner());

                    if (!ok)
                        return false;
                }

                return true;
            }

            private bool StepPartner()
            {
                for (int c = 0; c < PairCandidates; c++)
                {
                    int t = free[random.Next(free.Count)];

                    removed[t] = true;

                    if (!HasAtLeastFree(tiles, removed, geometry, Mathf.Min(2, remaining - 1)))
                    {
                        removed[t] = false;
                        continue;
                    }

                    int last = partnersLeft.Count - 1;
                    assigned[t] = partnersLeft[last];
                    partnersLeft.RemoveAt(last);
                    order.Add(t);
                    remaining--;
                    return true;
                }

                return false;
            }

            private bool StepPair()
            {
                for (int c = 0; c < PairCandidates; c++)
                {
                    int a = free[random.Next(free.Count)];
                    int b = PickPartner(a, free, tiles, exponent, null, random, weights);

                    if (b < 0)
                        continue;

                    removed[a] = true;
                    removed[b] = true;

                    if (!HasAtLeastFree(tiles, removed, geometry, Mathf.Min(2, remaining - 2)))
                    {
                        removed[a] = false;
                        removed[b] = false;
                        continue;
                    }

                    int last = pairsLeft.Count - 1;
                    assigned[a] = pairsLeft[last];
                    assigned[b] = pairsLeft[last];
                    pairsLeft.RemoveAt(last);
                    order.Add(a);
                    order.Add(b);
                    remaining -= 2;
                    return true;
                }

                return false;
            }
        }

        private static bool HasAtLeastFree(
            List<Tile> tiles,
            bool[] removed,
            Geometry.GeometryIndex geometry,
            int need)
        {
            if (need <= 0)
                return true;

            int count = 0;

            for (int i = 0; i < tiles.Count; i++)
            {
                if (removed[i] || !Rules.IsFree(i, tiles, removed, geometry))
                    continue;

                count++;

                if (count >= need)
                    return true;
            }

            return false;
        }

        // `config` may be null (Shuffle has no config): default tile metrics are used.
        private static int PickPartner(
            int a,
            List<int> free,
            List<Tile> tiles,
            float exponent,
            GamePlayConfigSO config,
            System.Random random,
            List<float> weights)
        {
            weights.Clear();

            float tileWidth = config != null ? config.tileWidth : 1f;
            float tileHeight = config != null ? config.tileHeight : 1.25f;
            float offsetX = config != null ? config.layerOffsetX : 0.15f;
            float offsetY = config != null ? config.layerOffsetY : 0.15f;

            Tile ta = tiles[a];
            float total = 0f;

            for (int i = 0; i < free.Count; i++)
            {
                int index = free[i];

                if (index == a)
                {
                    weights.Add(0f);
                    continue;
                }

                Tile tb = tiles[index];

                float dx = (ta.x - tb.x) * 0.5f * tileWidth +
                           (ta.layer - tb.layer) * offsetX;
                float dy = (ta.y - tb.y) * 0.5f * tileHeight +
                           (ta.layer - tb.layer) * offsetY;
                float distance = Mathf.Sqrt(dx * dx + dy * dy) / tileWidth;

                float weight = Mathf.Pow(1f + distance, -exponent);

                weights.Add(weight);
                total += weight;
            }

            if (total <= 0f)
                return -1;

            float roll = (float)random.NextDouble() * total;
            int last = -1;

            for (int i = 0; i < free.Count; i++)
            {
                if (weights[i] <= 0f)
                    continue;

                last = free[i];
                roll -= weights[i];

                if (roll <= 0f)
                    return free[i];
            }

            return last;
        }

        private static void Shuffle<T>(List<T> list, System.Random random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
    }
}
