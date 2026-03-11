using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace lab2_GraphicEditor.Models
{
    public abstract class Figure {
        public Brush StrokeColor {  get; set; }
        public double StartX { get; set; }
        public double EndX { get; set; }

        public double StartY { get; set; }
        public double EndY { get; set; }

        public abstract Shape Draw();
    }
}
