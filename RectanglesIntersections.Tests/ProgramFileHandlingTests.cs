using RectanglesIntersects;
using System.Text.Json;
using Program = RectanglesIntersects.Program;

namespace RectanglesIntersections.Tests
{
    [TestClass]
    public class ProgramFileHandlingTests
    {
        private const string TestJsonFolder = "TestJsonFiles";

        [TestInitialize]
        public void Setup()
        {
            if (!Directory.Exists(TestJsonFolder))
                Directory.CreateDirectory(TestJsonFolder);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(TestJsonFolder))
                Directory.Delete(TestJsonFolder, true);
        }

        [TestMethod]
        public void Main_InvalidJsonFile_PrintsError()
        {
            string filePath = Path.Combine(TestJsonFolder, "invalid.json");
            File.WriteAllText(filePath, "{ invalid json }");

            using var sw = new StringWriter();
            Console.SetOut(sw);

            Program.Main([filePath]);

            string output = sw.ToString();
            Assert.IsTrue(output.Contains("Error processing JSON file"));
        }

        [TestMethod]
        public void Main_FileDoesNotExist_PrintsError()
        {
            string filePath = Path.Combine(TestJsonFolder, "doesnotexist.json");

            using var sw = new StringWriter();
            Console.SetOut(sw);

            Program.Main([filePath]);

            string output = sw.ToString();
            Assert.IsTrue(output.Contains("File not found"));
        }

        [TestMethod]
        public void Main_HugeJsonFile_ProcessesFirst10Only()
        {
            var rects = new List<Rect>();
            for (int i = 0; i < 1000000; i++)
            {
                rects.Add(new Rect { x = i * 10, y = i * 10, w = 10, h = 10 });
            }
            string json = JsonSerializer.Serialize(new { rects });

            string filePath = Path.Combine(TestJsonFolder, "huge.json");
            File.WriteAllText(filePath, json);

            using var sw = new StringWriter();
            Console.SetOut(sw);

            Program.Main([filePath]);

            string output = sw.ToString();

            for (int i = 1; i <= RectanglesFileParser.MaxRectanglesCount; i++)
            {
                Assert.IsTrue(output.Contains($"{i}: Rectangle at ({(i-1) * 10},{(i - 1) * 10}), w=10, h=10."));
            }

            Assert.IsFalse(output.Contains(RectanglesFileParser.MaxRectanglesCount + 1 + ":"));
        }

        [TestMethod]
        public void Main_SingleRectangle_NoIntersections()
        {
            var rects = new List<Rect>
            {
                new Rect { x = 0, y = 0, w = 10, h = 10 }
            };
            string json = JsonSerializer.Serialize(new { rects });

            string filePath = Path.Combine(TestJsonFolder, "single.json");
            File.WriteAllText(filePath, json);

            using var sw = new StringWriter();
            Console.SetOut(sw);

            Program.Main([filePath]);

            string output = sw.ToString();
            Assert.IsTrue(output.Contains("Input:"));
            Assert.IsTrue(output.Contains("1: Rectangle at (0,0), w=10, h=10."));
            Assert.IsTrue(output.Contains("Intersections"));
            Assert.IsFalse(output.Contains("Between rectangle"));
        }

        [TestMethod]
        public void Main_EmptyJson_PrintsError()
        {
            var rects = new List<Rect>();
            string json = JsonSerializer.Serialize(new { rects });

            string filePath = Path.Combine(TestJsonFolder, "empty.json");
            File.WriteAllText(filePath, json);

            using var sw = new StringWriter();
            Console.SetOut(sw);

            Program.Main([filePath]);

            string output = sw.ToString();
            Assert.IsTrue(output.Contains("No rectangles found in input."));
        }
    }
}
