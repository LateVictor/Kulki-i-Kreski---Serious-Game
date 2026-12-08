using System.Collections.Generic;
using System.Drawing;

namespace Kulki_i_Kreski
{
    internal class LineDrawer
    {
        private readonly List<LineSegment> lines = new List<LineSegment>();
        private PointF? firstPoint;
        private const int LineThickness = 3;
        private const int PreviewThickness = 2;

        public IReadOnlyList<LineSegment> Lines
        {
            get
            {
                return lines.AsReadOnly();
            }
        }

        public PointF? FirstPoint
        {
            get
            {
                return firstPoint;
            }
        }

        public void AddPoint(PointF point)
        {
            if (!firstPoint.HasValue)
            {
                firstPoint = point;
                return;
            }

            lines.Add(new LineSegment(firstPoint.Value, point));
            firstPoint = null;
        }

        public void ResetCurrentLine()
        {
            firstPoint = null;
        }

        public void Draw(Graphics graphics, PointF? previewPosition)
        {
            DrawLines(graphics);
            DrawPreview(graphics, previewPosition);
            DrawStartPoint(graphics);
        }

        private void DrawLines(Graphics graphics)
        {
            using (Pen pen = new Pen(Color.FromArgb(0, 200, 0), LineThickness))
            {
                foreach (LineSegment line in lines)
                {
                    line.Draw(graphics, pen);
                }
            }
        }

        private void DrawStartPoint(Graphics graphics)
        {
            if (!firstPoint.HasValue)
            {
                return;
            }

            using (Brush brush = new SolidBrush(Color.Yellow))
            {
                float x = firstPoint.Value.X - 5;
                float y = firstPoint.Value.Y - 5;
                graphics.FillEllipse(brush, x, y, 10, 10);
            }
        }

        private void DrawPreview(Graphics graphics, PointF? previewPosition)
        {
            if (!firstPoint.HasValue || !previewPosition.HasValue)
            {
                return;
            }

            using (Pen pen = new Pen(Color.FromArgb(160, 160, 160), PreviewThickness))
            {
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                graphics.DrawLine(pen, firstPoint.Value, previewPosition.Value);
            }
        }
    }
}