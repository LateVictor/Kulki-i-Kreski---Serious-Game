using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;

namespace Kulki_i_Kreski
{
    internal sealed class Level
    {
        public PointF StartPosition { get; }
        public Vector2 InitialTrajectory { get; }
        public TimeSpan InitialDelay { get; }
        public IReadOnlyList<RectangleF> Obstacles { get; }
        public Target Target { get; }

        private Level(
            PointF startPosition,
            Vector2 initialTrajectory,
            TimeSpan initialDelay,
            IEnumerable<RectangleF> obstacles,
            Target target)
        {
            StartPosition = startPosition;
            InitialTrajectory = initialTrajectory;
            InitialDelay = initialDelay;
            Obstacles = Array.AsReadOnly(obstacles.ToArray());
            Target = target;
        }

        public static Level Load(int levelNumber, Size areaSize)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Levels", $"level{levelNumber}.txt");
            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            List<string> obstacleValues = new List<string>();

            foreach (string sourceLine in File.ReadAllLines(path))
            {
                string line = sourceLine.Trim();
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                int separator = line.IndexOf('=');
                if (separator <= 0)
                {
                    throw new FormatException($"Invalid level data in '{path}': '{sourceLine}'.");
                }

                string key = line.Substring(0, separator).Trim();
                string value = line.Substring(separator + 1).Trim();
                if (key.Equals("obstacle", StringComparison.OrdinalIgnoreCase))
                {
                    obstacleValues.Add(value);
                    continue;
                }

                if (!IsKnownKey(key))
                {
                    throw new FormatException($"Unknown '{key}' entry in '{path}'.");
                }

                if (values.ContainsKey(key))
                {
                    throw new FormatException($"Duplicate '{key}' entry in '{path}'.");
                }

                values.Add(key, value);
            }

            float[] canvas = ParseValues(values, "canvas", 2, path);
            float[] start = ParseValues(values, "start", 2, path);
            float[] trajectory = ParseValues(values, "trajectory", 2, path);
            float[] target = ParseValues(values, "target", 2, path);
            float[] delay = ParseValues(values, "delay", 1, path);

            if (canvas[0] <= 0 || canvas[1] <= 0 || delay[0] < 0)
            {
                throw new FormatException($"Canvas dimensions must be positive and delay cannot be negative in '{path}'.");
            }

            if (!IsWithinCanvas(start[0], start[1], canvas) || !IsWithinCanvas(target[0], target[1], canvas))
            {
                throw new FormatException($"Start and target positions must be inside the canvas in '{path}'.");
            }

            float scaleX = areaSize.Width / canvas[0];
            float scaleY = areaSize.Height / canvas[1];
            List<RectangleF> obstacles = new List<RectangleF>();
            foreach (string obstacleValue in obstacleValues)
            {
                float[] corners = ParseValues(obstacleValue, "obstacle", 4, path);
                if (corners[2] <= corners[0] || corners[3] <= corners[1])
                {
                    throw new FormatException($"Obstacle corners must be ordered left-to-right and top-to-bottom in '{path}'.");
                }

                if (!IsWithinCanvas(corners[0], corners[1], canvas) || !IsWithinCanvas(corners[2], corners[3], canvas))
                {
                    throw new FormatException($"Obstacle corners must be inside the canvas in '{path}'.");
                }

                obstacles.Add(new RectangleF(
                    corners[0] * scaleX,
                    corners[1] * scaleY,
                    (corners[2] - corners[0]) * scaleX,
                    (corners[3] - corners[1]) * scaleY));
            }

            return new Level(
                new PointF(start[0] * scaleX, start[1] * scaleY),
                new Vector2(trajectory[0] * scaleX, trajectory[1] * scaleY),
                TimeSpan.FromSeconds(delay[0]),
                obstacles,
                new Target(new PointF(target[0] * scaleX, target[1] * scaleY)));
        }

        private static bool IsKnownKey(string key)
        {
            return key.Equals("canvas", StringComparison.OrdinalIgnoreCase)
                || key.Equals("start", StringComparison.OrdinalIgnoreCase)
                || key.Equals("trajectory", StringComparison.OrdinalIgnoreCase)
                || key.Equals("delay", StringComparison.OrdinalIgnoreCase)
                || key.Equals("target", StringComparison.OrdinalIgnoreCase);
        }

        private static float[] ParseValues(Dictionary<string, string> values, string key, int count, string path)
        {
            if (!values.TryGetValue(key, out string? value))
            {
                throw new FormatException($"Missing '{key}' entry in '{path}'.");
            }

            return ParseValues(value, key, count, path);
        }

        private static float[] ParseValues(string value, string key, int count, string path)
        {
            string[] parts = value.Split(',');
            if (parts.Length != count)
            {
                throw new FormatException($"'{key}' must contain {count} comma-separated values in '{path}'.");
            }

            float[] numbers = new float[count];
            for (int i = 0; i < count; i++)
            {
                bool parsed = float.TryParse(
                    parts[i].Trim(),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out numbers[i]);

                if (!parsed || float.IsNaN(numbers[i]) || float.IsInfinity(numbers[i]))
                {
                    throw new FormatException($"Invalid number in '{key}' entry in '{path}'.");
                }
            }

            return numbers;
        }

        private static bool IsWithinCanvas(float x, float y, float[] canvas)
        {
            bool insideHorizontalEdges = x >= 0 && x <= canvas[0];
            bool insideVerticalEdges = y >= 0 && y <= canvas[1];
            return insideHorizontalEdges && insideVerticalEdges;
        }
    }
}
