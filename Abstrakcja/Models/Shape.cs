using System;
using System.Collections.Generic;
using System.Text;

namespace Abstrakcja.Models
{
    public class Shape
    {
        public virtual string GetName()
        {
            return "Figure";
        }
        public virtual double GetArea()
        {
            return 0;
        }
    }
}
