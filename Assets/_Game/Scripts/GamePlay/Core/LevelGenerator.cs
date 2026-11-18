using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public class LevelGenerator
    {
        private const float GeometryEpsilon = 0.0001f;

        public LevelData Generate(GamePlayConfigSO config, Vector2 center, int pendingCapacity)
        {
            if (config == null)
            {
                Debug.LogError("GamePlayConfigSO is null.");
                return null;
            }

            if (config.totalPair < 1 ||
                config.minLayers < 1 ||
                config.maxLayers < config.minLayers ||
                config.minLayers > config.totalPair * 2 ||
                config.maxAttempts < 1 ||
                config.searchLimit < 1 ||
                config.tileWidth <= 0f ||
                config.tileHeight <= 0f ||
                config.boardSize.x <= 0f ||
                config.boardSize.y <= 0f)
            {
                Debug.LogError("Invalid Mahjong configuration or board bounds.");
                return null;
            }

            int difficulty = Mathf.Clamp(config.difficulty, 1, 5);
            LevelData fallbackData = null;

            // searchLimit is the total solver budget for one board generation,
            // not a fresh budget for every attempt. This prevents worst-case
            // work from growing as maxAttempts * searchLimit.
            int remainingSearchBudget = config.searchLimit;

            for (int attempt = 0;
                 attempt < config.maxAttempts && remainingSearchBudget > 0;
                 attempt++)
            {
                int seed = config.seed + attempt;
                System.Random random = new System.Random(seed);

                List<Tile> tiles = GenerateLayout(config, random, difficulty);

                if (tiles == null || tiles.Count != config.totalPair * 2)
                    continue;

                AssignRandomFaces(tiles, random);

                LevelData data = new LevelData
                {
                    level = config.level,
                    seed = seed,
                    tiles = tiles,
                    solution = new List<int>()
                };

                if (fallbackData == null)
                    fallbackData = data;

                Solver solver = new Solver();

                bool solved = solver.Solve(
                    tiles,
                    new List<int>(),
                    Mathf.Max(0, pendingCapacity),
                    remainingSearchBudget,
                    seed,
                    difficulty,
                    config.solverDifficultyWeight
                );

                remainingSearchBudget = Mathf.Max(
                    0,
                    remainingSearchBudget - solver.SearchCount
                );

                if (!solved)
                    continue;

                data.solution = solver.GetSolution();

                Debug.Log(
                    $"Generated solvable Level {config.level} | " +
                    $"Difficulty: {difficulty} | " +
                    $"Tiles: {tiles.Count} | " +
                    $"Search: {solver.SearchCount}"
                );

                return data;
            }

            if (fallbackData != null)
            {
                Debug.LogWarning(
                    "Could not find a solvable layout. " +
                    "Returning the first generated board without a solution."
                );

                return fallbackData;
            }

            Debug.LogError(
                "Cannot generate board. No layout satisfies board bounds " +
                "and complete lower-layer support. Increase Board Size, " +
                "reduce Total Pair, or reduce Max Layers."
            );

            return null;
        }

        private List<Tile> GenerateLayout(
            GamePlayConfigSO config,
            System.Random random,
            int difficulty)
        {
            int total = config.totalPair * 2;
            float difficulty01 = Mathf.InverseLerp(1f, 5f, difficulty);

            // Pick the actual layer count randomly from the inclusive
            // minLayers..maxLayers range. Difficulty does not restrict this range.
            int minLayers = Mathf.Max(1, config.minLayers);
            int maxLayers = Mathf.Max(minLayers, config.maxLayers);
            int effectiveLayers = random.Next(minLayers, maxLayers + 1);

            // Keep the base layer compact. A large base ratio makes the
            // board spread horizontally instead of building upward.
            // Preserve the difficulty trend, but cap the base layer so that
            // a meaningful number of tiles can be placed on upper layers.
            float baseRatio = Mathf.Clamp(
                Mathf.Lerp(
                    config.easyBaseRatio,
                    config.hardBaseRatio,
                    difficulty01
                ),
                0.4f,
                0.55f
            );

            int baseCount = effectiveLayers == 1
                ? total
                : Mathf.Clamp(
                    Mathf.CeilToInt(total * baseRatio),
                    effectiveLayers,
                    total - effectiveLayers + 1
                );

            int remaining = total - baseCount;

            float halfWidth = config.tileWidth * 0.5f;
            float halfHeight = config.tileHeight * 0.5f;

            // Board bounds are local to the board center. BoardManager
            // centers the generated layout on its _center transform.
            float minX = -config.boardSize.x * 0.5f;
            float maxX = config.boardSize.x * 0.5f;
            float minY = -config.boardSize.y * 0.5f;
            float maxY = config.boardSize.y * 0.5f;

            int maxGridX = Mathf.CeilToInt(
                config.boardSize.x / halfWidth
            ) + 2;

            int maxGridY = Mathf.CeilToInt(
                config.boardSize.y / halfHeight
            ) + 2;

            // Base lattice positions. The step of 2 matches the
            // existing grid-to-world conversion in BoardManager.
            List<Vector2Int> basePositions = new List<Vector2Int>();

            for (int y = -maxGridY; y <= maxGridY; y += 2)
            {
                for (int x = -maxGridX; x <= maxGridX; x += 2)
                {
                    Tile candidate = new Tile(-1, x, y, 0);

                    if (IsTileInsideBoard(
                        candidate, config,
                        minX, maxX, minY, maxY))
                    {
                        basePositions.Add(new Vector2Int(x, y));
                    }
                }
            }

            if (basePositions.Count < baseCount)
                return new List<Tile>();

            // boardSize is only a hard boundary. It is NOT the target
            // dimensions of the generated layout.
            //
            // Build the base layer as a compact cluster around local origin.
            // Do not choose a random anchor from the whole board bounds,
            // otherwise the generated cluster can drift to the edges.
            Vector2Int baseAnchor = Vector2Int.zero;

            // Randomize candidates with equal distance so layouts can vary,
            // while still preferring positions close to the center.
            Shuffle(basePositions, random);
            basePositions.Sort((a, b) =>
            {
                float da = (a - baseAnchor).sqrMagnitude;
                float db = (b - baseAnchor).sqrMagnitude;
                return da.CompareTo(db);
            });

            List<Tile> result = new List<Tile>(total);
            List<Tile> previousLayer = new List<Tile>();

            int nextId = 0;

            for (int i = 0; i < baseCount; i++)
            {
                Vector2Int p = basePositions[i];
                Tile tile = new Tile(nextId++, p.x, p.y, 0);

                result.Add(tile);
                previousLayer.Add(tile);
            }

            // Build each upper layer only from positions that:
            // 1. remain completely inside the board rectangle;
            // 2. are completely covered by the union of the layer below.
            for (int layer = 1; layer < effectiveLayers && remaining > 0; layer++)
            {
                int layersLeft = effectiveLayers - layer;

                // Allocate upper layers with a decreasing geometric profile.
                // Each layer is smaller than the one below it, producing a
                // compact pyramid/stack instead of a wide, evenly-filled board.
                const float upperLayerRatio = 0.5f;
                float weightSum = 0f;
                float weight = 1f;

                for (int i = 0; i < layersLeft; i++)
                {
                    weightSum += weight;
                    weight *= upperLayerRatio;
                }

                int targetCount = layersLeft == 1
                    ? remaining
                    : Mathf.CeilToInt(remaining / weightSum);

                targetCount = Mathf.Clamp(
                    targetCount,
                    1,
                    remaining - (layersLeft - 1)
                );

                int offsetX = layer % 2;
                int offsetY = (layer + 1) % 2;

                // Cache lower-layer rectangles and their x boundaries once.
                // The old implementation rebuilt intersection/breakpoint/
                // interval lists and sorted them for every candidate tile.
                Rect[] lowerRects = new Rect[previousLayer.Count];
                float[] lowerXBoundaries = new float[previousLayer.Count * 2];

                for (int i = 0; i < previousLayer.Count; i++)
                {
                    lowerRects[i] = GetTileRect(previousLayer[i], config);
                    lowerXBoundaries[i * 2] = lowerRects[i].xMin;
                    lowerXBoundaries[i * 2 + 1] = lowerRects[i].xMax;
                }

                System.Array.Sort(lowerXBoundaries);

                List<Tile> candidates = new List<Tile>();

                for (int i = 0; i < basePositions.Count; i++)
                {
                    Vector2Int p = basePositions[i];

                    Tile candidate = new Tile(
                        -1,
                        p.x + offsetX,
                        p.y + offsetY,
                        layer
                    );

                    if (!IsTileInsideBoard(
                        candidate, config,
                        minX, maxX, minY, maxY))
                    {
                        continue;
                    }

                    if (!IsRectangleCoveredByLowerLayer(
                        candidate, lowerRects, lowerXBoundaries, config))
                    {
                        continue;
                    }

                    candidates.Add(candidate);
                }

                // Not enough fully-supported positions on this layer: place what
                // fits and let later layers / the base-layer top-up take the rest
                // instead of discarding the whole attempt.
                if (candidates.Count < targetCount)
                    targetCount = candidates.Count;

                if (targetCount == 0)
                    break;

                // Keep each upper layer compact around the center of the
                // lower layer. Board bounds only reject out-of-range tiles;
                // they never force the layer to expand and fill the bounds.
                Vector2 lowerLayerCenter = GetLayerCenter(previousLayer, config);

                Shuffle(candidates, random);
                candidates.Sort((a, b) =>
                {
                    float da = (GetTileRect(a, config).center - lowerLayerCenter).sqrMagnitude;
                    float db = (GetTileRect(b, config).center - lowerLayerCenter).sqrMagnitude;
                    return da.CompareTo(db);
                });

                List<Tile> currentLayer = new List<Tile>(targetCount);

                for (int i = 0; i < targetCount; i++)
                {
                    Tile candidate = candidates[i];
                    candidate.id = nextId++;

                    result.Add(candidate);
                    currentLayer.Add(candidate);
                }

                previousLayer = currentLayer;
                remaining -= targetCount;
            }

            // Top-up: tiles that upper layers could not hold go onto unused
            // base-lattice positions (the base layer needs no support), which
            // are already sorted by distance from the center.
            if (remaining > 0)
            {
                int extraStart = baseCount;

                if (basePositions.Count - extraStart < remaining)
                    return new List<Tile>();

                for (int i = 0; i < remaining; i++)
                {
                    Vector2Int p = basePositions[extraStart + i];
                    result.Add(new Tile(nextId++, p.x, p.y, 0));
                }

                remaining = 0;
            }

            if (result.Count != total)
                return new List<Tile>();

            return result;
        }

        private Vector2 GetLayerCenter(List<Tile> tiles, GamePlayConfigSO config)
        {
            if (tiles == null || tiles.Count == 0)
                return Vector2.zero;

            Vector2 sum = Vector2.zero;

            for (int i = 0; i < tiles.Count; i++)
                sum += GetTileRect(tiles[i], config).center;

            return sum / tiles.Count;
        }

        private Rect GetTileRect(Tile tile, GamePlayConfigSO config)
        {
            float centerX =
                tile.x * config.tileWidth * 0.5f +
                tile.layer * config.layerOffsetX;

            float centerY =
                tile.y * config.tileHeight * 0.5f +
                tile.layer * config.layerOffsetY;

            return new Rect(
                centerX - config.tileWidth * 0.5f,
                centerY - config.tileHeight * 0.5f,
                config.tileWidth,
                config.tileHeight
            );
        }

        private bool IsTileInsideBoard(
            Tile tile,
            GamePlayConfigSO config,
            float minX,
            float maxX,
            float minY,
            float maxY)
        {
            Rect rect = GetTileRect(tile, config);

            return rect.xMin >= minX - GeometryEpsilon &&
                   rect.xMax <= maxX + GeometryEpsilon &&
                   rect.yMin >= minY - GeometryEpsilon &&
                   rect.yMax <= maxY + GeometryEpsilon;
        }

        // Exact rectangle-union coverage test without per-candidate
        // List allocations or sorting. Lower rectangles and their x edges
        // are cached once for the whole layer.
        private bool IsRectangleCoveredByLowerLayer(
            Tile upperTile,
            Rect[] lowerRects,
            float[] sortedLowerXBoundaries,
            GamePlayConfigSO config)
        {
            Rect upper = GetTileRect(upperTile, config);

            float slabStart = upper.xMin;

            for (int i = 0; i <= sortedLowerXBoundaries.Length; i++)
            {
                float slabEnd = upper.xMax;

                if (i < sortedLowerXBoundaries.Length)
                {
                    float boundary = sortedLowerXBoundaries[i];

                    if (boundary <= slabStart + GeometryEpsilon)
                        continue;

                    if (boundary < slabEnd)
                        slabEnd = boundary;
                }

                if (slabEnd - slabStart > GeometryEpsilon)
                {
                    float sampleX = (slabStart + slabEnd) * 0.5f;

                    if (!IsVerticalSliceCovered(
                        sampleX, upper.yMin, upper.yMax, lowerRects))
                    {
                        return false;
                    }
                }

                slabStart = slabEnd;

                if (slabStart >= upper.xMax - GeometryEpsilon)
                    break;
            }

            return true;
        }

        private bool IsVerticalSliceCovered(
            float sampleX,
            float minY,
            float maxY,
            Rect[] lowerRects)
        {
            float coveredUntil = minY;

            // Extend the covered y-range until the full upper slice is covered.
            // No temporary interval collection or sorting is required.
            while (coveredUntil < maxY - GeometryEpsilon)
            {
                float furthestY = coveredUntil;

                for (int i = 0; i < lowerRects.Length; i++)
                {
                    Rect rect = lowerRects[i];

                    if (sampleX <= rect.xMin + GeometryEpsilon ||
                        sampleX >= rect.xMax - GeometryEpsilon)
                    {
                        continue;
                    }

                    if (rect.yMin <= coveredUntil + GeometryEpsilon &&
                        rect.yMax > furthestY)
                    {
                        furthestY = rect.yMax;
                    }
                }

                if (furthestY <= coveredUntil + GeometryEpsilon)
                    return false;

                coveredUntil = furthestY;
            }

            return true;
        }

        private void AssignFaces(
            List<Tile> tiles,
            List<int> solution,
            System.Random random)
        {
            int pairCount = solution.Count / 2;
            List<int> faces = new List<int>();
            CardCollectionSO collection = GetCardCollection();

            for (int i = 0; i < pairCount; i++)
                faces.Add(collection.GetRandomCardInfo().id);

            Shuffle(faces, random);

            for (int i = 0; i < pairCount; i++)
            {
                int a = solution[i * 2];
                int b = solution[i * 2 + 1];

                tiles[a].faceId = faces[i];
                tiles[b].faceId = faces[i];
            }
        }

        private void AssignRandomFaces(
            List<Tile> tiles,
            System.Random random)
        {
            CardCollectionSO collection = GetCardCollection();
            int pairCount = tiles.Count / 2;
            List<int> faces = new List<int>();

            for (int i = 0; i < pairCount; i++)
            {
                int faceId = collection.GetRandomCardInfo().id;
                faces.Add(faceId);
                faces.Add(faceId);
            }

            Shuffle(faces, random);

            for (int i = 0; i < tiles.Count; i++)
                tiles[i].faceId = faces[i];
        }

        private void Shuffle<T>(List<T> list, System.Random random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }

        private CardCollectionSO GetCardCollection()
        {
            return GlobalObject.instance.dataManager.cardCollectionSO;
        }
    }
}
