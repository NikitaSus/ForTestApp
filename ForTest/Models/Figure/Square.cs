using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Models.Figure
{
    public class Square : Figure
    {
        public override string Name => "Прямоугольник";

        public Square()
        {
            Width = 100; 
            Height = 100;
        }
    }
}
