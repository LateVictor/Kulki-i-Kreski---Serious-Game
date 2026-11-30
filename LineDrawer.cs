using System;
using System.Collections.Generic;
using System.Drawing;

namespace Kulki_i_Kreski
{
    internal class LineDrawer
    {
        private List<LineSegment> lines = new List<LineSegment>();
        private PointF? firstPoint = null;
        private const int LineThickness = 3;
        private const int PreviewThickness = 2;

        public IReadOnlyList<LineSegment> Lines => lines.AsReadOnly();

        public void AddPoint(PointF point)
        {
            if (firstPoint == null)
            {
                firstPoint = point;
            }
            else
            {
                lines.Add(new LineSegment((PointF)firstPoint, point));
                firstPoint = null;
            }
        }

        public void ResetCurrentLine()
        {
            firstPoint = null;
        }

        public void ClearAll()
        {
            lines.Clear();
            firstPoint = null;
        }

        public PointF? GetFirstPoint() => firstPoint;

        public void Draw(Graphics g, PointF? previewPosition)
        {
            DrawLines(g);
            DrawPreview(g, previewPosition);
            DrawStartPoint(g);
        }

        private void DrawLines(Graphics g)
        {
            using (Pen pen = new Pen(Color.FromArgb(0, 200, 0), LineThickness))
            {
                foreach (var line in lines)
                {
                    g.DrawLine(pen, line.Start, line.End);
                }
            }
        }

        private void DrawStartPoint(Graphics g)
        {
            if (firstPoint == null) return;

            using (Brush brush = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(brush, firstPoint.Value.X - 5, firstPoint.Value.Y - 5, 10, 10);
            }
        }

        private void DrawPreview(Graphics g, PointF? previewPosition)
        {
            if (firstPoint == null || previewPosition == null) return;

            using (Pen pen = new Pen(Color.FromArgb(160, 160, 160), PreviewThickness))
            {
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                g.DrawLine(pen, firstPoint.Value, previewPosition.Value);
            }
        }
    }
}