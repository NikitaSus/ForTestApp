using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Models
{
    abstract public class Figure
    {

        #region Свойства

        public double X { get; set; }
        public double Y { get; set; }

        public double Width { get; set; }
        public double Height { get; set; }

        public Color Color { get; set; }

        public abstract string Name { get; }

        #endregion
    }
}
