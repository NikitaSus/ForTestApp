using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Models
{
    public class FigureKindItem
    {
        public FigureKind Value { get; set; }

        public string Description { get; set; }

        public FigureKindItem(FigureKind value)
        {
            Value = value;
            Description = GetDescription(value);
        }

        public string GetDescription(FigureKind value)
        {
            var field = value.GetType().GetField(value.ToString());

            // Проверка, если нет
            if (field == null)
                return value.ToString();

            var attribute = field.GetCustomAttribute<DescriptionAttribute>();

            return attribute?.Description ?? value.ToString();
        }
    }
}
