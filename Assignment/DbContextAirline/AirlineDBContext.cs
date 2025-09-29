using Assignment.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.DbContextAirline
{
    internal class AirlineDBContext : DbContext
    {
        public AirlineDBContext() : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=AirlineAssignmentSession04;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region 1 : M (Airline - Employee)
            modelBuilder.Entity<Employee>().HasOne(E => E.airline)
              .WithMany(A => A.employees).HasForeignKey(E => E.AirlineId);
            #endregion
            #region  1 : M (Airline - Aircraft)
            modelBuilder.Entity<AirCraft>().HasOne(AT => AT.airline).
            WithMany(AI => AI.airCrafts).HasForeignKey(AT => AT.AirlineId);
            #endregion
            #region  1 : M (Airline - Transaction)
            modelBuilder.Entity<Transaction>().HasOne(T => T.airline).
            WithMany(A => A.transactions).HasForeignKey(T => T.AirlineId);
            #endregion
            #region  1 : 1 (Aircraft - Crew)
            modelBuilder.Entity<Crew>().HasOne(C => C.airCraft).
            WithOne(AC => AC.crew).HasForeignKey<Crew>(Crew => Crew.AirCraftId);
            #endregion
            #region M ; M (Aircraft - Route)
            modelBuilder.Entity<AircraftRoute>().HasKey(ar => new { ar.AircraftId, ar.RouteId });

            //modelBuilder.Entity<AircraftRoute>().HasOne(ar => ar.aircraft)
            //.WithMany(ac => ac.aircraftRoutes).HasForeignKey(ar => ar.AircraftId);

            #endregion

        }
        #region Dbsets
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<AirCraft> AirCrafts { get; set; }
        public DbSet<Crew> Crews { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<AircraftRoute> AircraftRoutes { get; set; }
        #endregion
    }
}
