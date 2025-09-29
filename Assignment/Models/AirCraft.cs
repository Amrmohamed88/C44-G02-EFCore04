using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class AirCraft
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Capacity { get; set; }
        public int AirlineId { get; set; }
        public Airline airline { get; set; } = null!; // Navigation property to the related Airline 
        public Crew crew { get; set; } = null!; // Navigation property to the related Airline
        public ICollection<AircraftRoute> aircraftRoutes { get; set; } = new HashSet<AircraftRoute>();
    }
}
