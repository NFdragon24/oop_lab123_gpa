using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
using System.Windows.Shapes;

namespace lab2_GraphicEditor.Models
{
    public class RectangleShape : Figure {
        public override Shape Draw() {
            return new Rectangle {
                Width = Math.Abs(EndX - StartX),
                Height = Math.Abs(EndY - StartY),
                Stroke = StrokeColor,
                StrokeThickness = 2
            };
        }
    }
}
