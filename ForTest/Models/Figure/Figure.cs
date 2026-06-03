using Avalonia;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Models.Figure
{
    abstract public class Figure
    {

        #region Свойства

        public double X { get; set; }
        public double Y { get; set; }

        public double Width { get; set; }
        public double Height { get; set; }

        public IBrush Stroke { get; set; } = Brushes.Black;

        public double StrokeThickness { get; set; } = 2;

        public abstract string Name { get; }

        public double Offset { get; set; } = 5;

        #endregion
    }
}
