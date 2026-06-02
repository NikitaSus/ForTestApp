using Avalonia;
using Avalonia.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Models.Figure
{
    public class Quadrilateral : Figure
    {
        public override string Name => "Четерехугольник";

        public AvaloniaList<Point> Points { get; } = new AvaloniaList<Point>
        {
            new Point(0, 0),     // левый верхний угол
            new Point(80, 10),   // правый верхний угол
            new Point(70, 50),   // правый нижний угол
            new Point(10, 45)    // левый нижний угол
        };

        public Quadrilateral()
        {
            Width = 100; 
            Height = 100;
        }
    }
}
