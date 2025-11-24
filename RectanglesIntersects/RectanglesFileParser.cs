using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace RectanglesIntersects
{
    public class RectanglesFileParser
    {
        class RectCollection
        {
            public List<Rect> rects { get; set; } = new List<Rect>();
        }

        private readonly List<Rect> rects;
        private readonly Action<string> output;

        public const int MaxRectanglesCount = 10;

        public RectanglesFileParser(string filePath, Action<string> output)
        {
            this.output = output ?? Console.WriteLine;

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }

            try
            {
                var jsonText = File.ReadAllText(filePath);
                var inputRects = JsonSerializer.Deserialize<RectCollection>(jsonText);

                if (inputRects == null || inputRects.rects == null)
                {
                    throw new JsonException("Invalid JSON format: missing 'rects' array.");
                }
                else if (inputRects.rects.Count == 0)
                {
                    throw new InvalidOperationException("No rectangles found in input.");
                }

                rects = inputRects.rects.Take(MaxRectanglesCount).ToList();
            }
            catch (OperationCanceledException)
            {
                throw new TimeoutException("Reading or parsing JSON file timed out.");
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is JsonException ||
                ex is UnauthorizedAccessException ||
                ex is InvalidOperationException)
            {
                throw new Exception($"Error processing JSON file: {ex.Message}", ex);
            }
        }

        private void OutputRects()
        {
            output("Input:");
            for (int i = 0; i < rects.Count; i++)
            {
                output($"\t{i + 1}: {rects[i]}");
            }
        }

        public void OutputIntersections()
        {
            if (rects == null || rects.Count == 0)
            {
                return;
            }

            OutputRects();

            var intersections = IntersectionFinder.FindAllIntersections(rects);

            output("");
            output("Intersections");

            var sortedIntersections = intersections.OrderBy(kv => kv.Key.Count).ThenBy(kv => kv.Key.Min());

            foreach (var entry in sortedIntersections)
            {
                var indices = entry.Key.OrderBy(i => i).ToList();
                Rect r = entry.Value;

                string label;
                if (indices.Count == 2)
                {
                    label = $"\tBetween rectangle {indices[0] + 1} and {indices[1] + 1}";
                }
                else
                {
                    string allButLast = string.Join(", ", indices.Take(indices.Count - 1).Select(i => (i + 1).ToString()));
                    label = $"\tBetween rectangle {allButLast} and {indices.Last() + 1}";
                }

                output($"{label} at ({r.x},{r.y}), w={r.w}, h={r.h}.");
            }
        }
    }
}