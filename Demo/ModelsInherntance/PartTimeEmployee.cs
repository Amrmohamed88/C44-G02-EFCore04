using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelsInherntance
{
    internal class PartTimeEmployee : EMP
    {
        public decimal HourRate { get; set; }
        public int HoursWorked { get; set; }
    }
}
