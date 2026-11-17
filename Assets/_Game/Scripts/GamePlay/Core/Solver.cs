using System;
using System.Collections.Generic;
using System.Text;

namespace GamePlay
{
    public class Solver
    {
        private List<Tile> tiles;
        private bool[] removed;
        private List<int> solution;
        private HashSet<string> failedStates;
        private Random random;

        private readonly List<int> pendingFaces = new List<int>();

        private int searchCount;
        private int searchLimit;
        private int pendingCapacity;

        private int difficulty;
        private float difficultyWeight;
        private float targetDifficulty;
        private float difficultyScore;

        private readonly List<float> difficultyPath =
            new List<float>();
        private Geometry.GeometryIndex geometry;
        private SearchWorkspace[] searchWorkspaces;
        private enum MoveType
        {
            PairOnBoard,
            MatchPending,
            AddToPending
        }

        private struct MoveCandidate
        {
            public int a;
            public int b;
            public int faceId;
            public MoveType type;
            public float stateDifficulty;
            public float sortScore;
        }

        // Solver cũ: không có Pending.
        public bool Solve(
            List<Tile> input,
            int limit,
            int seed,
            int difficulty = 1,
            float difficultyWeight = 0.8f)
        {
            return Solve(
                input,
                new List<int>(),
                0,
                limit,
                seed,
                difficulty,
                difficultyWeight
            );
        }

        // Solver mới: có Pending.
        public bool Solve(
            List<Tile> input,
            List<int> initialPendingFaces,
            int maxPending,
            int limit,
            int seed,
            int difficulty = 1,
            float difficultyWeight = 0.8f)
        {
            if (input == null || input.Count == 0)
            {
                return false;
            }

            if (initialPendingFaces == null)
            {
                initialPendingFaces = new List<int>();

            }

            if (maxPending < initialPendingFaces.Count)
            {
                return false;
            }

            if ((input.Count + initialPendingFaces.Count) % 2 != 0)
            {
                return false;
            }

            tiles = input;
            removed = new bool[tiles.Count];

            // Tạo index đúng một lần cho toàn bộ board.
            geometry = Geometry.CreateIndex(tiles);

            // Mỗi tầng tìm kiếm có bộ nhớ riêng.
            searchWorkspaces = new SearchWorkspace[tiles.Count + 1];

            for (int i = 0; i < searchWorkspaces.Length; i++)
                searchWorkspaces[i] = new SearchWorkspace();

            solution = new List<int>();
            failedStates = new HashSet<string>();

            pendingFaces.Clear();
            pendingFaces.AddRange(initialPendingFaces);
            pendingFaces.Sort();

            difficultyPath.Clear();

            random = new Random(seed);

            searchCount = 0;
            searchLimit = Math.Max(1, limit);
            pendingCapacity = maxPending;

            this.difficulty = Math.Max(1, Math.Min(5, difficulty));
            this.difficultyWeight = Math.Max(
                0f, Math.Min(1f, difficultyWeight)
            );

            targetDifficulty =
                DifficultyEvaluator.GetTargetDifficulty(this.difficulty);

            difficultyScore = 0f;

            if (!HasValidFacePairs())
            {
                return false;
            }

            return Search(tiles.Count, 0);
        }


        private bool Search(int remaining, int depth)
        {
            if (remaining == 0)
            {
                if (pendingFaces.Count != 0)
                    return false;

                difficultyScore = CalculatePathDifficulty();
                return true;
            }

            if (++searchCount > searchLimit)
                return false;

            string key = GetStateKey();

            if (failedStates.Contains(key))
                return false;

            SearchWorkspace workspace = searchWorkspaces[depth];

            List<int> free = workspace.freeTiles;

            Rules.GetFreeTiles(
                tiles,
                removed,
                geometry,
                free
            );

            if (free.Count == 0)
            {
                failedStates.Add(key);
                return false;
            }

            List<MoveCandidate> candidates =
                GetCandidates(free, workspace);

            candidates.Sort((a, b) =>
                a.sortScore.CompareTo(b.sortScore));

            foreach (MoveCandidate move in candidates)
            {
                int pendingIndex = -1;

                removed[move.a] = true;

                if (move.type == MoveType.PairOnBoard)
                {
                    removed[move.b] = true;
                    solution.Add(move.a);
                    solution.Add(move.b);
                }
                else if (move.type == MoveType.MatchPending)
                {
                    pendingIndex = pendingFaces.BinarySearch(move.faceId);

                    if (pendingIndex < 0)
                    {
                        removed[move.a] = false;
                        continue;
                    }

                    pendingFaces.RemoveAt(pendingIndex);
                    solution.Add(move.a);
                }
                else
                {
                    pendingIndex = ~pendingFaces.BinarySearch(move.faceId);
                    pendingFaces.Insert(pendingIndex, move.faceId);
                    solution.Add(move.a);
                }

                difficultyPath.Add(move.stateDifficulty);

                int removedCount =
                    move.type == MoveType.PairOnBoard ? 2 : 1;

                if (Search(remaining - removedCount, depth + 1))
                    return true;

                difficultyPath.RemoveAt(difficultyPath.Count - 1);

                if (move.type == MoveType.PairOnBoard)
                {
                    solution.RemoveAt(solution.Count - 1);
                    solution.RemoveAt(solution.Count - 1);
                    removed[move.b] = false;
                }
                else
                {
                    solution.RemoveAt(solution.Count - 1);

                    if (move.type == MoveType.MatchPending)
                        pendingFaces.Insert(pendingIndex, move.faceId);
                    else
                        pendingFaces.RemoveAt(pendingIndex);
                }

                removed[move.a] = false;
            }

            failedStates.Add(key);
            return false;
        }



        private List<MoveCandidate> GetCandidates(
            List<int> free,
            SearchWorkspace workspace)
        {
            List<MoveCandidate> candidates = workspace.candidates;
            List<int> nextFree = workspace.nextFreeTiles;

            candidates.Clear();

            float effectiveTarget =
                0.5f +
                (targetDifficulty - 0.5f) * difficultyWeight;

            // Thử các thao tác chọn một tile.
            for (int i = 0; i < free.Count; i++)
            {
                int a = free[i];
                int faceId = tiles[a].faceId;

                if (faceId < 0)
                    continue;

                MoveType type;

                if (pendingFaces.BinarySearch(faceId) >= 0)
                {
                    type = MoveType.MatchPending;
                }
                else
                {
                    if (pendingFaces.Count + 1 >= pendingCapacity)
                        continue;

                    type = MoveType.AddToPending;
                }

                removed[a] = true;

                Rules.GetFreeTiles(
                    tiles,
                    removed,
                    geometry,
                    nextFree
                );

                float stateDifficulty =
                    DifficultyEvaluator.EvaluateAfterMove(
                        tiles,
                        removed,
                        free,
                        nextFree
                    );

                removed[a] = false;

                candidates.Add(new MoveCandidate
                {
                    a = a,
                    b = -1,
                    faceId = faceId,
                    type = type,
                    stateDifficulty = stateDifficulty,
                    sortScore =
                        Math.Abs(stateDifficulty - effectiveTarget) +
                        (float)random.NextDouble() * 0.0001f
                });
            }

            // Thử ghép hai tile trên board.
            for (int i = 0; i < free.Count; i++)
            {
                int a = free[i];
                int faceId = tiles[a].faceId;

                if (faceId < 0)
                    continue;

                if (pendingFaces.BinarySearch(faceId) >= 0)
                    continue;

                if (pendingCapacity > 0 &&
                    pendingFaces.Count + 1 >= pendingCapacity)
                    continue;

                for (int j = i + 1; j < free.Count; j++)
                {
                    int b = free[j];

                    if (tiles[b].faceId != faceId)
                        continue;

                    removed[a] = true;
                    removed[b] = true;

                    Rules.GetFreeTiles(
                        tiles,
                        removed,
                        geometry,
                        nextFree
                    );

                    float stateDifficulty =
                        DifficultyEvaluator.EvaluateAfterMove(
                            tiles,
                            removed,
                            free,
                            nextFree
                        );

                    removed[a] = false;
                    removed[b] = false;

                    candidates.Add(new MoveCandidate
                    {
                        a = a,
                        b = b,
                        faceId = faceId,
                        type = MoveType.PairOnBoard,
                        stateDifficulty = stateDifficulty,
                        sortScore =
                            Math.Abs(stateDifficulty - effectiveTarget) +
                            (float)random.NextDouble() * 0.0001f
                    });
                }
            }

            return candidates;
        }


        private bool HasValidFacePairs()
        {
            Dictionary<int, int> counts =
                new Dictionary<int, int>();

            foreach (Tile tile in tiles)
            {
                if (tile.faceId < 0)
                {
                    return false;
                }

                if (!counts.ContainsKey(tile.faceId))
                    counts[tile.faceId] = 0;

                counts[tile.faceId]++;
            }

            foreach (int faceId in pendingFaces)
            {
                if (faceId < 0)
                {
                    return false;
                }

                if (!counts.ContainsKey(faceId))
                    counts[faceId] = 0;

                counts[faceId]++;
            }

            foreach (var pair in counts)
            {
                if (pair.Value % 2 != 0)
                {
                    return false;
                }
            }

            return true;
        }

        private float CalculatePathDifficulty()
        {
            if (difficultyPath.Count == 0)
                return 0f;

            float total = 0f;

            foreach (float value in difficultyPath)
                total += value;

            return total / difficultyPath.Count;
        }

        private string GetStateKey()
        {
            StringBuilder builder =
                new StringBuilder(removed.Length + 32);

            for (int i = 0; i < removed.Length; i++)
                builder.Append(removed[i] ? '1' : '0');

            // pendingFaces is maintained in sorted order while searching.
            // Avoid allocating and sorting a temporary list at every node.
            builder.Append('|');

            for (int i = 0; i < pendingFaces.Count; i++)
            {
                builder.Append(pendingFaces[i]);
                builder.Append(',');
            }

            return builder.ToString();
        }

        public List<int> GetSolution()
        {
            return new List<int>(solution);
        }

        public int SearchCount => searchCount;

        public float DifficultyScore => difficultyScore;
        private class SearchWorkspace
        {
            public readonly List<int> freeTiles = new List<int>();
            public readonly List<int> nextFreeTiles = new List<int>();

            public readonly List<MoveCandidate> candidates =
                new List<MoveCandidate>();
        }
    }
}
