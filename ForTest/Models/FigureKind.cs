using System.ComponentModel;

namespace ForTest.Models
{
    public enum FigureKind
    {
        [Description("Круг")]
        Circle,
        [Description("Эллипс")]
        Ellipse,
        [Description("Треугольник")]
        Triangle,
        [Description("Квадрат")]
        Square,
        [Description("Четерехугольник")]
        Quadrilateral
    }
}
