using System.Drawing;

namespace Kulki_i_Kreski
{
    internal class LineSegment
    {
        public PointF Start { get; }
        public PointF End { get; }

        public LineSegment(PointF start, PointF end)
        {
            Start = start;
            End = end;
        }

        public void Draw(Graphics graphics, Pen pen)
        {
            graphics.DrawLine(pen, Start, End);
        }
    }
}
