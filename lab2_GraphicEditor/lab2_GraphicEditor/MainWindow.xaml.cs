using lab2_GraphicEditor.Models;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab2_GraphicEditor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window {
        public MainWindow() {
            InitializeComponent();
        }

        List<lab2_GraphicEditor.Models.Figure> shapes = new List<lab2_GraphicEditor.Models.Figure>();

        double startX;
        double startY;

        string currentTool = "Line";
        Brush currentColor = Brushes.Black;
        bool isDrawing = false;

        Shape selectedShape = null;
        bool isDragging = false;

        double offsetX;
        double offsetY;

        private void Line_Click(object sender, RoutedEventArgs e) {currentTool = "Line";}
        private void Rectangle_Click(object sender, RoutedEventArgs e) { currentTool = "Rectangle"; }
        private void Ellipse_Click(object sender, RoutedEventArgs e) { currentTool = "Ellipse"; }
        private void Red_Click(object sender, RoutedEventArgs e) {currentColor = Brushes.Red;}
        private void Green_Click(object sender, RoutedEventArgs e) { currentColor = Brushes.Green; }
        private void Blue_Click(object sender, RoutedEventArgs e) {currentColor = Brushes.Blue;}
        private void Yellow_Click(object sender, RoutedEventArgs e) { currentColor = Brushes.Yellow; }
        private void Black_Click(object sender, RoutedEventArgs e) { currentColor = Brushes.Black; }

        private void Clear_Click(object sender, RoutedEventArgs e) {
            DrawingCanvas.Children.Clear();
            shapes.Clear();
        }

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e) {
            var pos = e.GetPosition(DrawingCanvas);

            startX = pos.X;
            startY = pos.Y;
            isDrawing = true;
        }
        private void Canvas_MouseMove(object sender, MouseEventArgs e) {
            if (isDragging && selectedShape != null) {
                var pos = e.GetPosition(DrawingCanvas);

                if (selectedShape is Line line) {
                    double dx = pos.X - offsetX - line.X1;
                    double dy = pos.Y - offsetY - line.Y1;

                    line.X1 += dx;
                    line.Y1 += dy;
                    line.X2 += dx;
                    line.Y2 += dy;
                }
                else
                {
                    Canvas.SetLeft(selectedShape, pos.X - offsetX);
                    Canvas.SetTop(selectedShape, pos.Y - offsetY);
                }
            }
        }
        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e) {
            isDragging = false;

            if (!isDrawing)
                return;
            isDrawing = false;

            var pos = e.GetPosition(DrawingCanvas);

            lab2_GraphicEditor.Models.Figure shape = null;

            if (currentTool == "Line") shape = new LineShape();
            if (currentTool == "Rectangle") shape = new RectangleShape();
            if (currentTool == "Ellipse") shape = new EllipseShape();

            shape.StartX = startX;
            shape.StartY = startY;
            shape.EndX = pos.X;
            shape.EndY = pos.Y;
            shape.StrokeColor = currentColor;

            var element = shape.Draw();

            if (element is Line) { DrawingCanvas.Children.Add(element); }
            else {
                Canvas.SetLeft(element, startX);
                Canvas.SetTop(element, startY);
                DrawingCanvas.Children.Add(element);
            }
            element.MouseLeftButtonDown += Shape_MouseDown;
            shapes.Add(shape);
        }

        private void Shape_MouseDown(object sender, MouseButtonEventArgs e) {
            if (selectedShape != null) { selectedShape.StrokeThickness = 2;}
            selectedShape = sender as Shape;

            var pos = e.GetPosition(DrawingCanvas);

            if (selectedShape is Line line) {
                offsetX = pos.X - line.X1;
                offsetY = pos.Y - line.Y1;
            }

            else {
                offsetX = pos.X - Canvas.GetLeft(selectedShape);
                offsetY = pos.Y - Canvas.GetTop(selectedShape);
            }

            isDragging = true;
            selectedShape.StrokeThickness = 4;
            e.Handled = true;
        }
        private void Window_KeyDown(object sender, KeyEventArgs e) {
            if (e.Key == Key.Delete && selectedShape != null) {
                DrawingCanvas.Children.Remove(selectedShape);
                selectedShape = null;
            }
        }
    }
}