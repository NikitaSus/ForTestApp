using Avalonia.Media;

namespace ForTest.Models
{
    public class ColorItem
    {
        public string Name { get; set; }

        public Color Color { get; set; }

        public IBrush Brush
        {
            get
            {
                return new SolidColorBrush(Color);
            }
        }

        public ColorItem(string name, Color color)
        {
            Name = name;
            Color = color;
        }
    }
}
