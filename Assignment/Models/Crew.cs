using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class Crew
    {
        public int Id { get; set; }
        public int Host1 { get; set; }
        public int Host2 { get; set; }
        public string? MajPilot { get; set; }
        public string? AssisPilot { get; set; }
        public int AirCraftId { get; set; }
        public AirCraft airCraft { get; set; } = null!; // Navigation property to the related AirCraft
    }
}
