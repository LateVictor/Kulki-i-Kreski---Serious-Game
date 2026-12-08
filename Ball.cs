using System.Drawing;
using System.Numerics;

namespace Kulki_i_Kreski
{
    internal sealed class Ball
    {
        public const float Radius = 14f;

        public PointF StartPosition { get; }
        public PointF Position { get; private set; }
        public Vector2 Trajectory { get; set; }

        public Ball(PointF startPosition, Vector2 trajectory)
        {
            StartPosition = startPosition;
            Position = startPosition;
            Trajectory = trajectory;
        }

        public void Move(float elapsedSeconds)
        {
            if (elapsedSeconds <= 0)
            {
                return;
            }

            Position = new PointF(
                Position.X + Trajectory.X * elapsedSeconds,
                Position.Y + Trajectory.Y * elapsedSeconds);
        }

        internal void SetPosition(PointF position)
        {
            Position = position;
        }

        public void Draw(Graphics graphics)
        {
            graphics.FillEllipse(
                Brushes.OrangeRed,
                Position.X - Radius,
                Position.Y - Radius,
                Radius * 2,
                Radius * 2);
        }

        public void DrawLaunchArrow(Graphics graphics)
        {
            if (Trajectory.LengthSquared() == 0)
            {
                return;
            }

            Vector2 direction = Vector2.Normalize(Trajectory);
            Vector2 perpendicular = new Vector2(-direction.Y, direction.X);
            Vector2 start = new Vector2(StartPosition.X, StartPosition.Y);
            Vector2 end = start + direction * 60;
            Vector2 arrowBase = end - direction * 12;
            Vector2 arrowSide1 = arrowBase + perpendicular * 6;
            Vector2 arrowSide2 = arrowBase - perpendicular * 6;

            using (Pen pen = new Pen(Color.Yellow, 3))
            {
                graphics.DrawLine(pen, start.X, start.Y, end.X, end.Y);
                graphics.DrawLine(pen, end.X, end.Y, arrowSide1.X, arrowSide1.Y);
                graphics.DrawLine(pen, end.X, end.Y, arrowSide2.X, arrowSide2.Y);
            }
        }
    }
}
