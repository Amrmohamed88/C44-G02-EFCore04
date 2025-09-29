using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelsInherntance
{
    internal class DBContextInhertance : Microsoft.EntityFrameworkCore.DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Companytestsession04;Trusted_Connection=True;TrustServerCertificate=True");
        }

        DbSet<FullTimeEmployee> FullTimeEmployees { get; set; } 
        DbSet<PartTimeEmployee> partTimeEmployees { get; set; } 
    }
}
