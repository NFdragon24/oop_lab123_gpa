using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Shapes;
using System.Windows.Media;

namespace lab2_GraphicEditor.Models
{
    public class LineShape : Figure {
        public override Shape Draw() {
            return new Line {
                X1 = StartX,
                Y1 = StartY,
                X2 = EndX,
                Y2 = EndY,
                Stroke = StrokeColor,
                StrokeThickness = 2
            };
        }
    }
}
