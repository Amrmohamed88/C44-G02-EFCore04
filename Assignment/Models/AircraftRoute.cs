using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class AircraftRoute
    {
        public int Durtion { get; set; }
        public string? Arrival { get; set; }
        public string? Depature { get; set; }
        public decimal Price { get; set; }
        public int NumOfPassengers { get; set; }
        public int AircraftId { get; set; }
        public AirCraft aircraft { get; set; } = null!; // Navigation property to the related AirCraft
        public int RouteId { get; set; }
        public Route route { get; set; } = null!; // Navigation property to the related Route 
    }
}
