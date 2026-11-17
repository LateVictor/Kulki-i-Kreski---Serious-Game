using System;
using System.Collections.Generic;
using System.Text;

namespace Kulki_i_Kreski
{
    internal class LineSegment
    {
        public PointF Start { get; set; }
        public PointF End { get; set; }

        public LineSegment(PointF start, PointF end)
        {
            Start = start;
            End = end;
        }
        
    }
}
