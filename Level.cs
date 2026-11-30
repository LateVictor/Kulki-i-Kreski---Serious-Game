using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;

namespace Kulki_i_Kreski
{
    internal sealed class Level
    {
        public const float TargetRadius = 20f;

        public PointF StartPosition { get; }
        public Vector2 InitialTrajectory { get; }
        public TimeSpan InitialDelay { get; }
        public IReadOnlyList<RectangleF> Obstacles { get; }
        public PointF TargetPosition { get; }

        private Level(
            PointF startPosition,
            Vector2 initialTrajectory,
            TimeSpan initialDelay,
            IEnumerable<RectangleF> obstacles,
            PointF targetPosition)
        {
            StartPosition = startPosition;
            InitialTrajectory = initialTrajectory;
            InitialDelay = initialDelay;
            Obstacles = Array.AsReadOnly(obstacles.ToArray());
            TargetPosition = targetPosition;
        }

        public static Level Load(int levelNumber, Size areaSize)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Levels", $"level{levelNumber}.txt");
            Dictionary<string, string> values = new(StringComparer.OrdinalIgnoreCase);
            List<string> obstacleValues = new();

            foreach (string sourceLine in File.ReadAllLines(path))
            {
                string line = sourceLine.Trim();
                if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
                    continue;

                int separator = line.IndexOf('=');
                if (separator <= 0)
                    throw new FormatException($"Invalid level data in '{path}': '{sourceLine}'.");

                string key = line[..separator].Trim();
                string value = line[(separator + 1)..].Trim();
                if (key.Equals("obstacle", StringComparison.OrdinalIgnoreCase))
                {
                    obstacleValues.Add(value);
                }
                else if (!key.Equals("canvas", StringComparison.OrdinalIgnoreCase)
                    && !key.Equals("start", StringComparison.OrdinalIgnoreCase)
                    && !key.Equals("trajectory", StringComparison.OrdinalIgnoreCase)
                    && !key.Equals("delay", StringComparison.OrdinalIgnoreCase)
                    && !key.Equals("target", StringComparison.OrdinalIgnoreCase))
                {
                    throw new FormatException($"Unknown '{key}' entry in '{path}'.");
                }
                else if (!values.TryAdd(key, value))
                {
                    throw new FormatException($"Duplicate '{key}' entry in '{path}'.");
                }
            }

            float[] canvas = ParseValues(values, "canvas", 2, path);
            float[] start = ParseValues(values, "start", 2, path);
            float[] trajectory = ParseValues(values, "trajectory", 2, path);
            float[] target = ParseValues(values, "target", 2, path);
            float[] delay = ParseValues(values, "delay", 1, path);

            if (canvas[0] <= 0 || canvas[1] <= 0 || delay[0] < 0)
                throw new FormatException($"Canvas dimensions must be positive and delay cannot be negative in '{path}'.");
            if (!IsWithinCanvas(start[0], start[1], canvas) || !IsWithinCanvas(target[0], target[1], canvas))
                throw new FormatException($"Start and target positions must be inside the canvas in '{path}'.");

            float scaleX = areaSize.Width / canvas[0];
            float scaleY = areaSize.Height / canvas[1];
            List<RectangleF> obstacles = new();
            foreach (string obstacleValue in obstacleValues)
            {
                float[] corners = ParseValues(obstacleValue, "obstacle", 4, path);
                if (corners[2] <= corners[0] || corners[3] <= corners[1])
                    throw new FormatException($"Obstacle corners must be ordered left-to-right and top-to-bottom in '{path}'.");
                if (!IsWithinCanvas(corners[0], corners[1], canvas) || !IsWithinCanvas(corners[2], corners[3], canvas))
                    throw new FormatException($"Obstacle corners must be inside the canvas in '{path}'.");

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
                new PointF(target[0] * scaleX, target[1] * scaleY));
        }

        private static float[] ParseValues(Dictionary<string, string> values, string key, int count, string path)
        {
            if (!values.TryGetValue(key, out string? value))
                throw new FormatException($"Missing '{key}' entry in '{path}'.");

            return ParseValues(value, key, count, path);
        }

        private static float[] ParseValues(string value, string key, int count, string path)
        {
            string[] parts = value.Split(',');
            if (parts.Length != count)
                throw new FormatException($"'{key}' must contain {count} comma-separated values in '{path}'.");

            float[] numbers = new float[count];
            for (int i = 0; i < count; i++)
            {
                if (!float.TryParse(parts[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out numbers[i]) || !float.IsFinite(numbers[i]))
                    throw new FormatException($"Invalid number in '{key}' entry in '{path}'.");
            }

            return numbers;
        }

        private static bool IsWithinCanvas(float x, float y, float[] canvas)
        {
            return x >= 0 && x <= canvas[0] && y >= 0 && y <= canvas[1];
        }
    }
}
