using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Models
{
    public class MoveDirectionItem
    {
        public MoveDirection Value { get; set; }

        public string Description { get; set; }

        public MoveDirectionItem(MoveDirection value, string description)
        {
            Value = value;
            Description = description;
        }
    }
}
