using RectanglesIntersects;

namespace RectanglesIntersections.Tests
{
    [TestClass]
    public class IntersectionLogicTests
    {
        [TestMethod]
        public void GetIntersections_SimpleThreeRectangles_CorrectCount()
        {
            var rects = new List<Rect>
            {
                new Rect { x = 0, y = 0, w = 10, h = 10 },
                new Rect { x = 5, y = 5, w = 10, h = 10 },
                new Rect { x = 8, y = 8, w = 5, h = 5 }
            };

            var intersections = IntersectionFinder.FindAllIntersections(rects);

            Assert.IsTrue(intersections.Keys.Any(k => k.SetEquals([0, 1])));
            Assert.IsTrue(intersections.Keys.Any(k => k.SetEquals([0, 2])));
            Assert.IsTrue(intersections.Keys.Any(k => k.SetEquals([1, 2])));
            Assert.IsTrue(intersections.Keys.Any(k => k.SetEquals([0, 1, 2])));

            var tripleRect = intersections.First(kv => kv.Key.SetEquals([0, 1, 2])).Value;
            var pair01 = intersections.First(kv => kv.Key.SetEquals([0, 1])).Value;
            var pair12 = intersections.First(kv => kv.Key.SetEquals([1, 2])).Value;

            Assert.IsTrue(tripleRect.w <= pair01.w);
            Assert.IsTrue(tripleRect.h <= pair01.h);
            Assert.IsTrue(tripleRect.w <= pair12.w);
            Assert.IsTrue(tripleRect.h <= pair12.h);
        }

        [TestMethod]
        public void GetIntersections_RectanglesNoOverlap_ReturnsEmpty()
        {
            var rects = new List<Rect>
            {
                new Rect { x = 0, y = 0, w = 2, h = 2 },
                new Rect { x = 10, y = 10, w = 3, h = 3 },
                new Rect { x = 20, y = 20, w = 5, h = 5 }
            };

            var intersections = IntersectionFinder.FindAllIntersections(rects);

            Assert.AreEqual(0, intersections.Count);
        }

        [TestMethod]
        public void GetIntersections_SixRectangles_IntersectionsFound()
        {
            var rects = new List<Rect>
            {
                new Rect { x = 0, y = 0, w = 20, h = 20 },
                new Rect { x = 5, y = 5, w = 20, h = 20 },
                new Rect { x = 7, y = 7, w = 20, h = 20 },
                new Rect { x = 8, y = 8, w = 20, h = 20 },
                new Rect { x = 10, y = 10, w = 20, h = 20 },
                new Rect { x = 12, y = 12, w = 20, h = 20 }
            };

            var intersections = IntersectionFinder.FindAllIntersections(rects);

            Assert.IsTrue(intersections.Keys.Any(k => k.SetEquals([0, 1, 2, 3, 4, 5])));
        }

        [TestMethod]
        public void GetIntersections_FiveRectanglesAndOneOutside_OnlyFiveRectanglesIntersects()
        {
            var rects = new List<Rect>
            {
                new Rect { x = 0, y = 0, w = 20, h = 20 },
                new Rect { x = 5, y = 5, w = 20, h = 20 },
                new Rect { x = 7, y = 7, w = 20, h = 20 },
                new Rect { x = 8, y = 8, w = 20, h = 20 },
                new Rect { x = 10, y = 10, w = 20, h = 20 },
                new Rect { x = 31, y = 31, w = 20, h = 20 }
            };

            var intersections = IntersectionFinder.FindAllIntersections(rects);

            Assert.IsTrue(intersections.Keys.Any(k => k.SetEquals([0, 1, 2, 3, 4])));
            Assert.IsFalse(intersections.Keys.Any(k => k.Contains(5)));
        }

        [TestMethod]
        public void GetIntersections_FourRectanglesThreeIntersections_CorrectCount()
        {
            var rects = new List<Rect>
            {
                new Rect { x = 0, y = 0, w = 9, h = 9 },
                new Rect { x = 5, y = 5, w = 9, h = 9 },
                new Rect { x = 10, y = 10, w = 9, h = 9 },
                new Rect { x = 15, y = 15, w = 9, h = 9 }
            };

            var intersections = IntersectionFinder.FindAllIntersections(rects);

            Assert.IsTrue(intersections.Keys.Any(k => k.SetEquals([0, 1])));
            Assert.IsTrue(intersections.Keys.Any(k => k.SetEquals([1, 2])));
            Assert.IsTrue(intersections.Keys.Any(k => k.SetEquals([2, 3])));

            Assert.AreEqual(intersections.Keys.Count, 3);
        }
    }
}
