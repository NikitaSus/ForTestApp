using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Models.Figure
{
    public class Ellipse : Figure
    {
        public override string Name => "Эллипс";

        public Ellipse()
        {
            Width = 100;
            Height = 100;
        }
    }
}
