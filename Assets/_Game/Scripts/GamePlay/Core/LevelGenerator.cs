using System.Collections.Generic;
using System.Linq;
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

            if (config.minLayers < 1 ||
                config.maxLayers < config.minLayers ||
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

            int difficulty = config.GetDifficulty(GlobalObject.instance.dataManager.gameData.level);
            int totalPair = config.GetTotalPair(difficulty);

            if (config.minLayers > totalPair * 2)
            {
                Debug.LogError("Invalid Mahjong configuration: Min Layers exceeds the tile count of this difficulty.");
                return null;
            }

            // Reverse construction: every layout is cleared pair by pair and each
            // pair receives its face, so every generated board is solvable by
            // design and no solver search is needed.
            for (int attempt = 0; attempt < config.maxAttempts; attempt++)
            {
                int seed = config.seed + attempt;
                System.Random random = new System.Random(seed);

                List<Tile> tiles = GenerateLayout(
                    config, random, difficulty,
                    attempt < (config.maxAttempts + 1) / 2);

                if (tiles == null || tiles.Count != totalPair * 2)
                    continue;

                List<int> solution = new List<int>(tiles.Count);

                if (!SolvableFaceAssigner.TryAssign(
                        tiles,
                        GetPairFaceIds(totalPair),
                        difficulty,
                        config,
                        random,
                        solution))
                    continue;

                Debug.Log(
                    $"Difficulty: {difficulty} | " +
                    $"Tiles: {tiles.Count} | " +
                    "Constructed solvable board"
                );

                return new LevelData
                {
                    seed = seed,
                    tiles = tiles,
                    solution = solution
                };
            }

            Debug.LogError(
                "Cannot generate board. No layout satisfies board bounds " +
                "and complete lower-layer support, or no solvable face " +
                "assignment could be built. Increase Board Size, " +
                "reduce Total Pair, or reduce Max Layers."
            );

            return null;
        }

        private List<Tile> GenerateLayout(
            GamePlayConfigSO config,
            System.Random random,
            int difficulty,
            bool requireSymmetry)
        {
            int total = config.GetTotalPair(difficulty) * 2;

            // Pick the actual layer count randomly from the inclusive
            // minLayers..maxLayers range. Difficulty does not restrict this range.
            int minLayers = Mathf.Max(1, config.minLayers);
            int maxLayers = Mathf.Max(minLayers, config.maxLayers);
            int effectiveLayers = random.Next(minLayers, maxLayers + 1);

            // Base ratio comes from the per-difficulty table in the config.
            // A lower ratio builds upward, a higher one spreads horizontally.
            // The base layer is capped by the board lattice further below.
            float baseRatio = config.GetBaseRatio(difficulty);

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

            // The base layer cannot hold more cells than the lattice offers.
            // Cap it and let the upper layers take the rest instead of failing
            // the whole layout (e.g. a high base ratio with many pairs).
            if (basePositions.Count < baseCount)
            {
                baseCount = basePositions.Count;
                remaining = total - baseCount;
            }

            // boardSize is only a hard boundary. It is NOT the target
            // dimensions of the generated layout.
            //
            // Build the base layer as a compact cluster around local origin.
            // Do not choose a random anchor from the whole board bounds,
            // otherwise the generated cluster can drift to the edges.
            // Build the base cluster symmetrically (x <-> -x) around the origin.
            // A random stretch and per-ring jitter keep layouts varied between
            // seeds without breaking the symmetry.
            bool symmetric = true;

            float baseXScale = 0.8f + (float)random.NextDouble() * 0.5f;

            List<Vector2Int> baseSelected = SelectSymmetric(
                basePositions, baseCount, 0f, config, random, baseXScale, 0.08f);

            if (baseSelected.Count < baseCount)
            {
                FillNearest(baseSelected, basePositions, baseCount, 0f, config);
                symmetric = false;
            }

            HashSet<Vector2Int> usedBase = new HashSet<Vector2Int>(baseSelected);
            List<Vector2Int> unusedBase = new List<Vector2Int>();

            for (int i = 0; i < basePositions.Count; i++)
            {
                if (!usedBase.Contains(basePositions[i]))
                    unusedBase.Add(basePositions[i]);
            }

            List<Tile> result = new List<Tile>(total);
            List<Tile> previousLayer = new List<Tile>();

            int nextId = 0;

            for (int i = 0; i < baseCount; i++)
            {
                Vector2Int p = baseSelected[i];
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
                // Rank candidates symmetrically around the vertical center of the
                // lower layer so the stack stays centered and mirror-symmetric.
                float lowerCenterY = 0f;

                for (int i = 0; i < previousLayer.Count; i++)
                    lowerCenterY += previousLayer[i].y;

                lowerCenterY /= previousLayer.Count;

                Dictionary<Vector2Int, Tile> candidateByCell =
                    new Dictionary<Vector2Int, Tile>(candidates.Count);
                List<Vector2Int> cells = new List<Vector2Int>(candidates.Count);

                for (int i = 0; i < candidates.Count; i++)
                {
                    Vector2Int cell = new Vector2Int(candidates[i].x, candidates[i].y);
                    candidateByCell[cell] = candidates[i];
                    cells.Add(cell);
                }

                // Mirror symmetry needs an even count unless the layer has a cell
                // on the center axis. Move to the nearest even count that fits.
                if (targetCount % 2 == 1 && !HasOddCell(cells))
                {
                    int maxForLayer = Mathf.Min(cells.Count, remaining - (layersLeft - 1));

                    targetCount = targetCount + 1 <= maxForLayer
                        ? targetCount + 1
                        : targetCount - 1;
                }

                if (targetCount <= 0)
                    break;

                List<Vector2Int> chosen = SelectSymmetric(
                    cells, targetCount, lowerCenterY, config, random, 1f, 0.05f);

                if (chosen.Count == 0)
                    break;

                List<Tile> currentLayer = new List<Tile>(chosen.Count);

                for (int i = 0; i < chosen.Count; i++)
                {
                    Tile candidate = candidateByCell[chosen[i]];
                    candidate.id = nextId++;

                    result.Add(candidate);
                    currentLayer.Add(candidate);
                }

                previousLayer = currentLayer;
                remaining -= chosen.Count;
            }

            // Top-up: tiles that upper layers could not hold go onto unused
            // base-lattice positions (the base layer needs no support). They are
            // picked symmetrically, next to the existing cluster.
            if (remaining > 0)
            {
                if (unusedBase.Count < remaining)
                    return new List<Tile>();

                List<Vector2Int> extraCells = SelectSymmetric(
                    unusedBase, remaining, 0f, config, random, 1f, 0f);

                if (extraCells.Count < remaining)
                {
                    FillNearest(extraCells, unusedBase, remaining, 0f, config);
                    symmetric = false;
                }

                for (int i = 0; i < extraCells.Count; i++)
                {
                    Vector2Int p = extraCells[i];
                    result.Add(new Tile(nextId++, p.x, p.y, 0));
                }

                remaining = 0;
            }

            if (result.Count != total)
                return new List<Tile>();

            // Early attempts reject layouts that could not be made mirror-symmetric;
            // the last attempts accept them so generation never fails because of it.
            if (requireSymmetry && !symmetric)
                return new List<Tile>();

            return result;
        }

        private sealed class SymmetricGroup
        {
            public int distanceKey;
            public float tieBreak;
            public readonly List<Vector2Int> members = new List<Vector2Int>();
        }

        // Picks up to `count` cells closest to (0, centerY) so that the result is
        // mirror-symmetric around x = 0: a cell is always taken together with its
        // mirror (-x, y). Cells sharing |x| and |y - centerY| form a group that is
        // taken as a whole whenever it fits, so top and bottom match too.
        // xScale stretches the cluster horizontally and jitter perturbs each
        // group's distance; both keep the result symmetric while letting layouts
        // differ between seeds. May return fewer than `count` cells when the
        // parity cannot be matched (odd count and no cell on the x = 0 axis).
        private List<Vector2Int> SelectSymmetric(
            List<Vector2Int> cells,
            int count,
            float centerY,
            GamePlayConfigSO config,
            System.Random random,
            float xScale,
            float jitter)
        {
            List<Vector2Int> selected = new List<Vector2Int>(Mathf.Max(0, count));

            if (count <= 0 || cells == null || cells.Count == 0)
                return selected;

            HashSet<Vector2Int> all = new HashSet<Vector2Int>(cells);
            Dictionary<Vector2Int, SymmetricGroup> groups =
                new Dictionary<Vector2Int, SymmetricGroup>();

            for (int i = 0; i < cells.Count; i++)
            {
                Vector2Int cell = cells[i];

                // Left cells are taken through their right-hand mirror.
                if (cell.x < 0 && all.Contains(new Vector2Int(-cell.x, cell.y)))
                    continue;

                int absY2 = Mathf.RoundToInt(Mathf.Abs(cell.y - centerY) * 2f);
                Vector2Int key = new Vector2Int(Mathf.Abs(cell.x), absY2);

                if (!groups.TryGetValue(key, out SymmetricGroup group))
                {
                    float dx = Mathf.Abs(cell.x) * config.tileWidth * 0.5f * xScale;
                    float dy = Mathf.Abs(cell.y - centerY) * config.tileHeight * 0.5f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    distance *= 1f + ((float)random.NextDouble() - 0.5f) * 2f * jitter;

                    group = new SymmetricGroup
                    {
                        distanceKey = Mathf.RoundToInt(distance * 1000f),
                        tieBreak = (float)random.NextDouble()
                    };

                    groups.Add(key, group);
                }

                group.members.Add(cell);
            }

            List<SymmetricGroup> ordered = new List<SymmetricGroup>(groups.Values);

            ordered.Sort((a, b) =>
            {
                int byDistance = a.distanceKey.CompareTo(b.distanceKey);
                return byDistance != 0 ? byDistance : a.tieBreak.CompareTo(b.tieBreak);
            });

            int remaining = count;

            for (int g = 0; g < ordered.Count && remaining > 0; g++)
            {
                List<Vector2Int> members = ordered[g].members;

                if (members.Count == 0)
                    continue;

                int groupCost = 0;

                for (int m = 0; m < members.Count; m++)
                    groupCost += MirrorCost(members[m], all);

                if (groupCost <= remaining)
                {
                    for (int m = 0; m < members.Count; m++)
                        TakeWithMirror(members[m], all, selected);

                    remaining -= groupCost;
                    continue;
                }

                // The group does not fit as a whole: take mirror pairs one by one.
                Shuffle(members, random);

                for (int m = 0; m < members.Count && remaining > 0; m++)
                {
                    int cost = MirrorCost(members[m], all);

                    if (cost > remaining)
                        continue;

                    TakeWithMirror(members[m], all, selected);
                    remaining -= cost;
                }
            }

            return selected;
        }

        // Number of cells taken together with this one: 2 when its mirror exists,
        // otherwise 1 (cells on the x = 0 axis have no separate mirror).
        private int MirrorCost(Vector2Int cell, HashSet<Vector2Int> all)
        {
            if (cell.x == 0)
                return 1;

            return all.Contains(new Vector2Int(-cell.x, cell.y)) ? 2 : 1;
        }

        private void TakeWithMirror(
            Vector2Int cell,
            HashSet<Vector2Int> all,
            List<Vector2Int> selected)
        {
            selected.Add(cell);

            if (cell.x == 0)
                return;

            Vector2Int mirror = new Vector2Int(-cell.x, cell.y);

            if (all.Contains(mirror))
                selected.Add(mirror);
        }

        private bool HasOddCell(List<Vector2Int> cells)
        {
            HashSet<Vector2Int> all = new HashSet<Vector2Int>(cells);

            for (int i = 0; i < cells.Count; i++)
            {
                if (MirrorCost(cells[i], all) == 1)
                    return true;
            }

            return false;
        }

        // Safety net: tops `selected` up to `count` with the nearest unused cells.
        private void FillNearest(
            List<Vector2Int> selected,
            List<Vector2Int> pool,
            int count,
            float centerY,
            GamePlayConfigSO config)
        {
            if (selected.Count >= count)
                return;

            HashSet<Vector2Int> taken = new HashSet<Vector2Int>(selected);
            List<Vector2Int> rest = new List<Vector2Int>();

            for (int i = 0; i < pool.Count; i++)
            {
                if (!taken.Contains(pool[i]))
                    rest.Add(pool[i]);
            }

            rest.Sort((a, b) =>
            {
                float da = CellDistanceSqr(a, centerY, config);
                float db = CellDistanceSqr(b, centerY, config);
                return da.CompareTo(db);
            });

            for (int i = 0; i < rest.Count && selected.Count < count; i++)
                selected.Add(rest[i]);
        }

        private float CellDistanceSqr(Vector2Int cell, float centerY, GamePlayConfigSO config)
        {
            float dx = cell.x * config.tileWidth * 0.5f;
            float dy = (cell.y - centerY) * config.tileHeight * 0.5f;
            return dx * dx + dy * dy;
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

        private List<int> GetPairFaceIds(int pairCount)
        {
            CardCollectionSO collection = GetCardCollection();
            List<int> faces = new List<int>(pairCount);

            for (int i = 0; i < pairCount; i++)
                faces.Add(collection.GetCardInfo(i).faceId);

            return faces;
        }

        private void AssignFaces(List<Tile> tiles, System.Random random)
        {
            CardCollectionSO collection = GetCardCollection();
            int pairCount = tiles.Count / 2;
            List<int> faces = new List<int>();

            for (int i = 0; i < pairCount; i++)
            {
                int faceId = collection.GetCardInfo(i).faceId;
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
