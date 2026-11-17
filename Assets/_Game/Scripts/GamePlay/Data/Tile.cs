using System;

namespace GamePlay
{
    [Serializable]
    public class Tile
    {
        public int id;
        public int x;
        public int y;
        public int layer;
        public int faceId;

        public Tile(
            int id,
            int x,
            int y,
            int layer)
        {
            this.id = id;
            this.x = x;
            this.y = y;
            this.layer = layer;
            this.faceId = -1;
        }
    }
}