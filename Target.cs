using System.Drawing;

namespace Kulki_i_Kreski
{
    internal class Target
    {
        public const float Radius = 20f;

        public PointF Position { get; }

        public Target(PointF position)
        {
            Position = position;
        }

        public void Draw(Graphics graphics)
        {
            using (Brush brush = new SolidBrush(Color.LimeGreen))
            {
                graphics.FillEllipse(
                    brush,
                    Position.X - Radius,
                    Position.Y - Radius,
                    Radius * 2,
                    Radius * 2);
            }
        }
    }
}
