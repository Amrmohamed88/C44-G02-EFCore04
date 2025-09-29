using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
namespace Demo.Models
{
    
    internal class Employee
    {
        public int EmpId { get; set; }
        public string? EmpName { get; set; }
        public decimal Salary { get; set; }
        public int Age { get; set; }

        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? PhoneNumber { get; set; }
        public string? UserName => Email?.Split('@')[0];
        public virtual Department MangedDepartment { get; set; }
        public int DepartmentId { get; set; }
       // public Address address { get; set; } = null!;
        //[InverseProperty(nameof (EmployeeProject.employeee))]
        //public EmployeeProject? employeeProject { get; set; }
    }
}
