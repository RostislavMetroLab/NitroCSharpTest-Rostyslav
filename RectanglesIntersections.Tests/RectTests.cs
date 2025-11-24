using RectanglesIntersects;

namespace RectanglesIntersections.Tests
{
    [TestClass]
    public class RectTests
    {
        [TestMethod]
        public void Intersect_NoOverlap_ReturnsNull()
        {
            var r1 = new Rect { x = 0, y = 0, w = 10, h = 10 };
            var r2 = new Rect { x = 20, y = 20, w = 5, h = 5 };

            var result = r1.Intersect(r2);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void Intersect_PartialOverlap_ReturnsCorrectRect()
        {
            var r1 = new Rect { x = 0, y = 0, w = 10, h = 10 };
            var r2 = new Rect { x = 5, y = 5, w = 10, h = 10 };

            var expected = new Rect { x = 5, y = 5, w = 5, h = 5 };
            var result = r1.Intersect(r2);

            Assert.IsNotNull(result);
            Assert.IsTrue(expected == result);
        }

        [TestMethod]
        public void Intersect_FullOverlap_ReturnsSmallerRect()
        {
            var r1 = new Rect { x = 0, y = 0, w = 20, h = 20 };
            var r2 = new Rect { x = 5, y = 5, w = 10, h = 10 };

            var expected = new Rect { x = 5, y = 5, w = 10, h = 10 };
            var result = r1.Intersect(r2);

            Assert.IsNotNull(result);
            Assert.IsTrue(expected == result);
        }

        [TestMethod]
        public void Intersect_IdenticalRectangles_ReturnsSameRect()
        {
            var r1 = new Rect { x = 10, y = 10, w = 10, h = 10 };
            var r2 = new Rect { x = 10, y = 10, w = 10, h = 10 };

            var expected = new Rect { x = 10, y = 10, w = 10, h = 10 };
            var result = r1.Intersect(r2);

            Assert.IsNotNull(result);
            Assert.IsTrue(expected == result);
        }

        [TestMethod]
        public void Intersect_NegativeCoordinates_ReturnsCorrectRect()
        {
            var r1 = new Rect { x = 5, y = 5, w = 10, h = 10 };
            var r2 = new Rect { x = -10, y = 8, w = 20, h = 21 };

            var expected = new Rect { x = 5, y = 8, w = 5, h = 7 };
            var result = r1.Intersect(r2);

            Assert.IsNotNull(result);
            Assert.IsTrue(expected == result);
        }

        [TestMethod]
        public void Intersect_RectanglesHaveOneCommonPoint_ReturnsCorrectRect()
        {
            var r1 = new Rect { x = 0, y = 0, w = 5, h = 5 };
            var r2 = new Rect { x = 5, y = 5, w = 10, h = 10 };

            var expected = new Rect { x = 5, y = 5, w = 0, h = 0 };
            var result = r1.Intersect(r2);

            Assert.IsNotNull(result);
            Assert.IsTrue(expected == result);
        }

        [TestMethod]
        public void Intersect_RectanglesHaveOneCommonSide_ReturnsCorrectRect()
        {
            var r1 = new Rect { x = 0, y = 0, w = 5, h = 5 };
            var r2 = new Rect { x = 0, y = 5, w = 10, h = 10 };

            var expected = new Rect { x = 0, y = 5, w = 5, h = 0 };
            var result = r1.Intersect(r2);

            Assert.IsNotNull(result);
            Assert.IsTrue(expected == result);
        }
    }
}
