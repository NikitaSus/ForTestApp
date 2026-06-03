using Avalonia.Media;


namespace ForTest.Models
{
    public class FigureSettings
    {
        public double Width { get; set; } = 50;

        public double Height { get; set; } = 50;

        // сама кисть для рисования
        public IBrush Stroke { get; set; } = Brushes.Blue;

        // имя выбранного цвета, чтобы потом найти его в ComboBox
        public string StrokeColorName { get; set; } = "Blue";

        public double StrokeThickness { get; set; } = 2;

        public double X { get; set; } = 0;

        public double Y { get; set; } = 0;

        public double Offset {  get; set; } = 0;

        public MoveDirection MoveDirection { get; set; } = MoveDirection.RightDown;
    }
}
