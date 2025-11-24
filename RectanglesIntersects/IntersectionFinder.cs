using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RectanglesIntersects
{
    public static class IntersectionFinder
    {
        public static Dictionary<HashSet<int>, Rect> FindAllIntersections(List<Rect> rects)
        {
            var intersections = new Dictionary<HashSet<int>, Rect>(HashSet<int>.CreateSetComparer());

            // Find all pair intersections
            int n = rects.Count;
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    Rect? inter = rects[i].Intersect(rects[j]);
                    if (inter != null)
                    {
                        var key = new HashSet<int> { i, j };
                        intersections[key] = inter;
                    }
                }
            }

            // Find intersections of 3 or more rectangles by intersecting existing intersections
            bool addedNew;
            do
            {
                addedNew = false;
                var newIntersections = new Dictionary<HashSet<int>, Rect>(HashSet<int>.CreateSetComparer());

                foreach (var entry in intersections)
                {
                    var indices = entry.Key;
                    var rectIntersection = entry.Value;

                    for (int k = 0; k < n; k++)
                    {
                        if (indices.Contains(k))
                            continue;

                        Rect? newInter = rectIntersection.Intersect(rects[k]);
                        if (newInter != null)
                        {
                            var newIndices = new HashSet<int>(indices) { k };
                            if (!intersections.ContainsKey(newIndices) && !newIntersections.ContainsKey(newIndices))
                            {
                                newIntersections[newIndices] = newInter;
                                addedNew = true;
                            }
                        }
                    }
                }

                foreach (var kvp in newIntersections)
                {
                    intersections[kvp.Key] = kvp.Value;
                }
            } while (addedNew);

            return intersections;
        }
    }
}
