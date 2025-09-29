using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        public string? Postion { get; set; }
        public string? Qualifiction { get; set; }
        public DateOnly Birthday { get; set; }
        public int AirlineId { get; set; }
        public Airline airline { get; set; } = null!;
    }
}
