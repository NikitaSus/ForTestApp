using Avalonia;
using Avalonia.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Models.Figure
{
    public class Triangle : Figure
    {
        public override string Name => "Треугольник";

        public AvaloniaList<Point> Points { get; } = new AvaloniaList<Point>
        {
            new Point(25, 0),       
            new Point(50, 50),
            new Point(0, 50)

            // верхняя точка
            // правая нижняя точка
            // левая нижняя точка
        };

        public Triangle()
        {
            Width = 50;
            Height = 50;
        }
    }
}
