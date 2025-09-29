using Microsoft.EntityFrameworkCore;
using Demo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.DepartmentConfigrution;

namespace Demo.DbContext
{

    public class CompanyDbcontext : Microsoft.EntityFrameworkCore.DbContext
    {
        public CompanyDbcontext() : base()
        {
            
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           optionsBuilder.UseSqlServer("Server=.;Database=Companytestsession04;Trusted_Connection=True;TrustServerCertificate=True");
            optionsBuilder.UseLazyLoadingProxies();
        }
   
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Employee Entity
            modelBuilder.Entity<Employee>().ToTable("EmployessTable");
            modelBuilder.Entity<Employee>().HasKey(E => E.EmpId);
            modelBuilder.Entity<Employee>().Property(E => E.EmpId).UseIdentityColumn(10, 10);
            modelBuilder.Entity<Employee>().Property(E => E.EmpName).HasColumnName("EmployeeName").HasColumnType("varchar").HasMaxLength(50);
            modelBuilder.Entity<Employee>().Property(E => E.Salary).HasPrecision(10, 2);
            modelBuilder.Entity<Employee>().ToTable(E => E.HasCheckConstraint("check emp age range ", "[Age] Between 22 and 40"));
            modelBuilder.Entity<Employee>().Property(E => E.Email).IsRequired();
            modelBuilder.Entity<Employee>().Ignore(E => E.UserName);
            #endregion
            modelBuilder.ApplyConfiguration(new DepartmentConFigrution());
            // modelBuilder.ApplyConfiguration<Employee>(new EmployeeConfiguration());
            //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


            #region  ✅ علاقة 1:1 بين Employee و Department (Manager)
            modelBuilder.Entity<Department>().HasOne(D => D.Manager).WithOne(E => E.MangedDepartment)
                   .HasForeignKey<Department>(D => D.DeptMangerId).OnDelete(DeleteBehavior.Restrict);

            #endregion
            //modelBuilder.Entity<Employee>().HasOne<Department>().WithOne()
            //.HasForeignKey<Department>(D => D.DeptMangerId); // مايسمحش بمسح الـ Department لو فيه Employees مربوطين بيه

            //  modelBuilder.Entity<Address>().ToTable("DepartmentId").HasKey(A=> A.EmpId);
            // modelBuilder.Entity<Employee>().HasOne(E => E.address).WithOne(A => A.employee)
            // .HasForeignKey<Address>(A => A.EmpId);

            //modelBuilder.Entity<Employee>().OwnsOne(E => E.address);

            // modelBuilder.Entity<Stud_Crs>().HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<Employee>().HasData(
    new Employee { EmpId = 10, EmpName = "Ahmed", Salary = 10000, Email = "amr@gmail.com", DepartmentId = 1, Age = 30, Password = "Passw@rd", PhoneNumber = "01123293888" },
    new Employee { EmpId = 20, EmpName = "Ali", Salary = 20000, Email = "ali@gmail.com", DepartmentId = 2, Age = 35, Password = "Passw@rd", PhoneNumber = "01123293888" }
);




        }


        DbSet<Employee> employees { get; set; }
        DbSet<Department> departments { get; set; }

        //DbSet<Student> Students { get; set; }
        //DbSet<Course> Courses { get; set; }
    }
}
        

