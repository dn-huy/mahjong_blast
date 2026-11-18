
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public static class Geometry
    {
        public const float HalfWidth = 1f;
        public const float HalfHeight = 1f;

        private struct TileKey : IEquatable<TileKey>
        {
            public int layer;
            public int x;
            public int y;

            public TileKey(int layer, int x, int y)
            {
                this.layer = layer;
                this.x = x;
                this.y = y;
            }

            public bool Equals(TileKey other)
            {
                return layer == other.layer &&
                       x == other.x &&
                       y == other.y;
            }

            public override bool Equals(object obj)
            {
                return obj is TileKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = layer;
                    hash = hash * 397 ^ x;
                    hash = hash * 397 ^ y;
                    return hash;
                }
            }
        }

        // Tạo một lần cho mỗi board, dùng lại trong toàn bộ quá trình Solver.
        public sealed class GeometryIndex
        {
            private readonly Dictionary<TileKey, int> _lookup;
            private readonly int _maxLayer;

            public GeometryIndex(List<Tile> tiles)
            {
                _lookup = new Dictionary<TileKey, int>(tiles.Count);
                _maxLayer = 0;

                for (int i = 0; i < tiles.Count; i++)
                {
                    Tile tile = tiles[i];

                    TileKey key = new TileKey(
                        tile.layer,
                        tile.x,
                        tile.y
                    );

                    // Giả định mỗi vị trí trên cùng layer chỉ có một tile.
                    _lookup[key] = i;

                    if (tile.layer > _maxLayer)
                        _maxLayer = tile.layer;
                }
            }

            private bool TryGet(
                int layer,
                int x,
                int y,
                out int index)
            {
                return _lookup.TryGetValue(
                    new TileKey(layer, x, y),
                    out index
                );
            }

            // Các tile đang đè lên tile này (layer cao hơn, chưa bị remove).
            public void GetCoveringTiles(
                Tile tile,
                bool[] removed,
                List<int> result)
            {
                for (int layer = tile.layer + 1;
                     layer <= _maxLayer;
                     layer++)
                {
                    for (int x = tile.x - 1; x <= tile.x + 1; x++)
                    {
                        for (int y = tile.y - 1; y <= tile.y + 1; y++)
                        {
                            if (TryGet(layer, x, y, out int index) &&
                                !removed[index])
                                result.Add(index);
                        }
                    }
                }
            }

            public void GetLeftBlockers(
                Tile tile,
                bool[] removed,
                List<int> result)
            {
                GetSideBlockers(tile, -2, removed, result);
            }

            public void GetRightBlockers(
                Tile tile,
                bool[] removed,
                List<int> result)
            {
                GetSideBlockers(tile, 2, removed, result);
            }

            private void GetSideBlockers(
                Tile tile,
                int dx,
                bool[] removed,
                List<int> result)
            {
                int x = tile.x + dx;

                for (int y = tile.y - 1; y <= tile.y + 1; y++)
                {
                    if (TryGet(tile.layer, x, y, out int index) &&
                        !removed[index])
                        result.Add(index);
                }
            }

            public bool IsLeftBlocked(
                Tile tile,
                bool[] removed)
            {
                int x = tile.x - 2;

                for (int y = tile.y - 1; y <= tile.y + 1; y++)
                {
                    if (TryGet(tile.layer, x, y, out int index) &&
                        !removed[index])
                        return true;
                }

                return false;
            }

            public bool IsRightBlocked(
                Tile tile,
                bool[] removed)
            {
                int x = tile.x + 2;

                for (int y = tile.y - 1; y <= tile.y + 1; y++)
                {
                    if (TryGet(tile.layer, x, y, out int index) &&
                        !removed[index])
                        return true;
                }

                return false;
            }

            public bool IsCovered(
                Tile tile,
                bool[] removed)
            {
                for (int layer = tile.layer + 1;
                     layer <= _maxLayer;
                     layer++)
                {
                    for (int x = tile.x - 1; x <= tile.x + 1; x++)
                    {
                        for (int y = tile.y - 1; y <= tile.y + 1; y++)
                        {
                            if (TryGet(layer, x, y, out int index) &&
                                !removed[index])
                                return true;
                        }
                    }
                }

                return false;
            }
        }

        public static GeometryIndex CreateIndex(List<Tile> tiles)
        {
            return new GeometryIndex(tiles);
        }

        public static bool Overlap(Tile a, Tile b)
        {
            return Mathf.Abs(a.x - b.x) < 2f &&
                   Mathf.Abs(a.y - b.y) < 2f;
        }
    }
}
