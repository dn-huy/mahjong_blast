
using System;
using System.Collections.Generic;

namespace GamePlay
{
    public static class SuffleController
    {
        public static bool Shuffle(
            List<Tile> tiles,
            bool[] removed,
            List<int> pendingFaces,
            int pendingCapacity,
            int solverLimit,
            int seed,
            int difficulty,
            float difficultyWeight,
            int maxAttempts = 100)
        {
            if (tiles == null || removed == null)
                return false;

            if (tiles.Count != removed.Length)
                return false;

            if (pendingFaces == null)
                pendingFaces = new List<int>();

            List<Tile> activeTiles = new List<Tile>();

            for (int i = 0; i < tiles.Count; i++)
            {
                // Bao gồm cả tile Pending và tile đã ghép.
                if (removed[i])
                    continue;

                activeTiles.Add(tiles[i]);
            }

            if (activeTiles.Count == 0)
                return false;

            int[] originalFaces = new int[activeTiles.Count];

            for (int i = 0; i < activeTiles.Count; i++)
                originalFaces[i] = activeTiles[i].faceId;

            Random random = new Random(seed);

            // Fast path: re-deal the faces by reverse construction. The result is
            // solvable by design (faces already waiting in Pending included), so
            // no solver search is needed.
            if (SolvableFaceAssigner.TryShuffle(
                    activeTiles,
                    pendingFaces,
                    pendingCapacity,
                    difficulty,
                    random))
                return true;

            // Fallback (unexpected face counts): bounded solver-based shuffle.
            maxAttempts = Math.Min(maxAttempts, 5);
            solverLimit = Math.Min(solverLimit, 20000);

            Solver solver = new Solver();

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                List<int> shuffled =
                    new List<int>(originalFaces);

                // Fisher-Yates.
                for (int i = shuffled.Count - 1; i > 0; i--)
                {
                    int j = random.Next(i + 1);

                    int temp = shuffled[i];
                    shuffled[i] = shuffled[j];
                    shuffled[j] = temp;
                }

                if (shuffled.Count == originalFaces.Length)
                {
                    bool unchanged = true;

                    for (int i = 0; i < shuffled.Count; i++)
                    {
                        if (shuffled[i] != originalFaces[i])
                        {
                            unchanged = false;
                            break;
                        }
                    }

                    if (unchanged)
                        continue;
                }

                for (int i = 0; i < activeTiles.Count; i++)
                    activeTiles[i].faceId = shuffled[i];

                if (!solver.Solve(
                    activeTiles,
                    pendingFaces,
                    pendingCapacity,
                    solverLimit,
                    seed + attempt + 1,
                    difficulty,
                    difficultyWeight))
                {
                    continue;
                }

                return true;
            }

            // Đã hết số lần validate nhưng vẫn tạo board.
            // Shuffle ngẫu nhiên lần cuối, không kiểm tra Solver.
            List<int> fallbackFaces = new List<int>(originalFaces);

            for (int i = fallbackFaces.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                int temp = fallbackFaces[i];
                fallbackFaces[i] = fallbackFaces[j];
                fallbackFaces[j] = temp;
            }

            for (int i = 0; i < activeTiles.Count; i++)
                activeTiles[i].faceId = fallbackFaces[i];

            UnityEngine.Debug.LogWarning(
                 "Shuffle: Maximum validation attempts reached. " +
                 "Board was shuffled without Solver validation."
             );

            return true;
        }
    }
}
