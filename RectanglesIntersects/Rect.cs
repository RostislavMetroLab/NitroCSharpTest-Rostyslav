using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RectanglesIntersects
{
    public record Rect
    {
        public int x { get; init; }
        public int y { get; init; }
        public uint w { get; init; }
        public uint h { get; init; }

        public int Right => (int)(x + w);
        public int Bottom => (int)(y + h);

        public override string ToString() => $"Rectangle at ({x},{y}), w={w}, h={h}.";

        public Rect? Intersect(Rect other)
        {
            int maxX = Math.Max(this.x, other.x);
            int maxY = Math.Max(this.y, other.y);
            int minRight = Math.Min(this.Right, other.Right);
            int minBottom = Math.Min(this.Bottom, other.Bottom);

            int intersectedWidth = minRight - maxX;
            int intersectedHeight = minBottom - maxY;

            if (intersectedWidth >= 0 && intersectedHeight >= 0)
                return new Rect { x = maxX, y = maxY, w = (uint)intersectedWidth, h = (uint)intersectedHeight };
            else
                return null;
        }
    }
}
