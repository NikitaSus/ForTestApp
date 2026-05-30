using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Models
{
    internal class Circle : Figure
    {
        public override string Name => "Круг";

        public Circle()
        {
            Width = 100;
            Height = 100;
        }
    }
}
