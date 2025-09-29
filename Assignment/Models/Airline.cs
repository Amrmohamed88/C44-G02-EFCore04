using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Models
{
    internal class Airline
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? ContactPerson { get; set; }
        public int Phone { get; set; }
        public ICollection<Employee> employees { get; set; } = new HashSet<Employee>(); // Navigation property for related Employees
        public ICollection<AirCraft> airCrafts { get; set; } = new HashSet<AirCraft>(); // Navigation property for related AirCrafts
        public ICollection<Transaction> transactions { get; set; } = new HashSet<Transaction>(); // Navigation property for related Transactions

    }
}
