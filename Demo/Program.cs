using Demo.DbContext;
using Demo.Models;
using Demo.ModelsInherntance;
using Microsoft.EntityFrameworkCore;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //dbcontext.Set<Department>().AddRange( new Department { DeotName = "IT" },
            //new Department {  DeotName = "HR" });
            //dbcontext.SaveChanges();


            //dbcontext.Set<Employee>().AddRange
            //    (new Employee { EmpId = 10, EmpName = "Ahmed", Salary = 10000, Email = "amr@gmail.com", Age = 30, Password = "Passw@rd", PhoneNumber = "01123293888" },
            //     new Employee { EmpId = 20, EmpName = "Ali", Salary = 20000, Email = "ali@gmail.com", Age = 35, Password = "Passw@rd", PhoneNumber = "01123293888" });     
            //     dbcontext.SaveChanges();
            #region Loading Realted Data

            //using CompanyDbcontext dbcontext = new CompanyDbcontext();

            //var emp01 = dbcontext.Set<Employee>().FirstOrDefault(e => e.EmpId == 10);
            //if (emp01 is not null)
            //{
            //    Console.WriteLine($"Emp Name : {emp01.EmpName}, DeptId : {emp01.DepartmentId} , DeptName : {emp01.MangedDepartment?.DeotName}");
            //}
            //var EmployeeDept = dbcontext.Set<Department>().FirstOrDefault(d => d.DeptID == emp01.DepartmentId);
            //Console.WriteLine($"Emp Name : {emp01.EmpName}, DeptId : {emp01.DepartmentId} , DeptName : {EmployeeDept?.DeotName}");

            //var emp01 = dbcontext.Set<Employee>().Select(e => new 
            //{ 
            // e.EmpId, 
            // e.EmpName,
            // e.DepartmentId,
            // e.MangedDepartment.DeotName
            //}).FirstOrDefault(e => e.EmpId == 10);

            //if (emp01 is not null)
            //{
            //   Console.WriteLine($"Emp Name : {emp01.EmpName}, DeptId : {emp01.DepartmentId} , DeptName : {emp01.DeotName}");

            //}
            #endregion
            #region Eager Loading   // Include  ThenInclude

            #region EXample01
            //using CompanyDbcontext dbcontext = new CompanyDbcontext();

            //var emp01 = dbcontext.Set<Employee>()
            //    .Include(e => e.MangedDepartment)
            //    .FirstOrDefault(e => e.EmpId == 10);

            //if (emp01 is not null)
            //{
            //    Console.WriteLine($"Emp Name : {emp01.EmpName}, DeptId : {emp01.DepartmentId} , DeptName : {emp01.MangedDepartment?.DeotName}");
            //} 
            #endregion
            #region Example02

            //using CompanyDbcontext dbcontext = new CompanyDbcontext();

            //var Employeemangeeddept = dbcontext.Set<Employee>().
            //    Include(e => e.MangedDepartment).FirstOrDefault(e => e.EmpId == 10);

            //if (Employeemangeeddept is not null)
            //{
            //    Console.WriteLine($"EmpId = {Employeemangeeddept.EmpId}");
            //    Console.WriteLine($"Empname = {Employeemangeeddept.EmpName}");
            //    Console.WriteLine($"Deptname = {Employeemangeeddept.MangedDepartment?.DeotName}");
            //    Console.WriteLine($"Deptid = {Employeemangeeddept.MangedDepartment?.DeptID}");
            //    Console.WriteLine($"manged = {Employeemangeeddept.DepartmentId}");
            //}
            #endregion

            #endregion
            #region Explicit Loading 
            #region Example01
            //using CompanyDbcontext dbcontext = new CompanyDbcontext();

            //var emp01 = dbcontext.Set<Employee>().FirstOrDefault(E => E.EmpId == 10);
            //if (emp01 is not null)
            //{
            //    Console.WriteLine($"EmpId = {emp01.EmpId}");
            //    Console.WriteLine($"Empname = {emp01.EmpName}");
            //    Console.WriteLine($"Deptname = {emp01.MangedDepartment?.DeotName}");
            //}

            //dbcontext.Entry(emp01).Reference(e => e.MangedDepartment).Load();

            //Console.WriteLine($"Deptname = {emp01.MangedDepartment?.DeotName}");  
            #endregion
            #region Example02
            //using CompanyDbcontext dbcontext = new CompanyDbcontext();

            //var dept01 = dbcontext.Set<Department>().FirstOrDefault(d => d.DeptID == 20);

            //if (dept01 is not null)
            //{
            //    Console.WriteLine($"DeptId = {dept01.DeptID}");
            //    Console.WriteLine($"Deptname = {dept01.DeotName}");

            //}

            //dbcontext.Entry(dept01).Collection(d => d.Manager).Load();


            #endregion
            #endregion
                #region Lazy Loading

            #region Exmaple01
            //var emp01 = new CompanyDbcontext().Set<Employee>().FirstOrDefault(e => e.EmpId == 10);
            //if (emp01 is not null)
            //{
            //    Console.WriteLine($"Emp Name : {emp01.EmpName}, DeptId : {emp01.DepartmentId} , DeptName : {emp01.MangedDepartment?.DeotName}");
            //} 
            #endregion
            #region Example02
            //var dept01 = new CompanyDbcontext().Set<Department>().FirstOrDefault(d => d.DeptID == 20);
            //if (dept01 is not null)
            //{
            //    Console.WriteLine($"DeptId = {dept01.DeptID}");
            //    Console.WriteLine($"Deptname = {dept01.DeotName}");
            //    Console.WriteLine($"Manager Name = {dept01.Manager?.EmpName}");
            //}
            #endregion


            #endregion
            #region inner-Join
            #region Example 01
            //using CompanyDbcontext dbcontext = new CompanyDbcontext();
            //var DepartmentwithEmployees = dbcontext.Set<Department>().Join(dbcontext.Set<Employee>()
            //        , D => D.DeptID, E => E.DepartmentId, (D, E) => new
            //        {
            //            D.DeptID,
            //            D.DeotName,
            //            E.EmpName,
            //            E.EmpId
            //        });

            //var Dept = from D in dbcontext.Set<Department>()
            //           join E in dbcontext.Set<Employee>()
            //           on D.DeptID equals E.DepartmentId
            //           select new
            //           {
            //               D.DeptID,
            //               D.DeotName,
            //               E.EmpName,
            //               E.EmpId
            //           };
            //foreach (var item in DepartmentwithEmployees)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Example 02

            //using CompanyDbcontext dbcontext = new CompanyDbcontext();

            //var employemanger = dbcontext.Set<Department>().Join(dbcontext.Set<Employee>(),
            //        D => D.DeptMangerId , E => E.EmpId ,(D , E) => new
            //        {
            //           mangerid = E.EmpId,
            //              Deptname = D.DeotName,
            //                Empname = E.EmpName,
            //                Deptid = D.DeptID
            //        });

            //var d = from D in dbcontext.Set<Department>()
            //        join E in dbcontext.Set<Employee>()
            //        on D.DeptMangerId equals E.EmpId 
            //        select new
            //        {
            //            mangerid = E.EmpId,
            //            Deptname = D.DeotName,
            //            Empname = E.EmpName,
            //            Deptid = D.DeptID
            //        };
            //foreach (var item in employemanger)
            //    {
            //    Console.WriteLine(item);
            //}

            #endregion
            #endregion
            #region Group-join
            #region EX 01
            //using CompanyDbcontext dbcontext = new CompanyDbcontext();
            //var Department = dbcontext.Set<Department>().GroupJoin(dbcontext.Set<Employee>(),
            //    D => D.DeptID, E => E.DepartmentId, (D, Employee) => new
            //    {
            //        Department = D,
            //        Employee
            //    });

            //Department = from D in dbcontext.Set<Department>()
            //             join E in dbcontext.Set<Employee>()
            //             on D.DeptID equals E.DepartmentId into Groups
            //             select new 
            //             {
            //              Department = D,
            //              Employee = Groups
            //             };

            //foreach (var item in Department)
            //{
            //    Console.WriteLine($"DeptId = {item.Department.DeptID} , DeptName = {item.Department.DeotName}");
            //    foreach (var emp in item.Employee)
            //    {
            //        Console.WriteLine($"\t EmpId = {emp.EmpId} , EmpName = {emp.EmpName}");
            //    }
            //} 
            #endregion
            #region Ex 02
            //using CompanyDbcontext dbcontext = new CompanyDbcontext();
            //var Department = dbcontext.Set<Department>().GroupJoin(dbcontext.Set<Employee>(),
            //    D => D.DeptID, E => E.DepartmentId, (D, Employee) => new
            //    {
            //        Department = D,
            //        Employee
            //    }).Where(d => d.Employee.Count() > 2); // شرط ان القسم يكون ليه اكتر من موظفين

            //Department = from D in dbcontext.Set<Department>()
            //             join E in dbcontext.Set<Employee>()
            //             on D.DeptID equals E.DepartmentId into Groups
            //             where Groups.Count() > 2 // شرط ان القسم يكون ليه اكتر من موظفين
            //             select new
            //             {
            //                 Department = D,
            //                 Employee = Groups
            //             };

            //foreach (var item in Department)
            //{
            //    Console.WriteLine($"DeptId = {item.Department.DeptID} , DeptName = {item.Department.DeotName}");
            //    foreach (var emp in item.Employee)
            //    {
            //        Console.WriteLine($"\t EmpId = {emp.EmpId} , EmpName = {emp.EmpName}");
            //    }
            //}
            #endregion
            #endregion
            #region Left Outer Join
            #region Example 01

            //using CompanyDbcontext dbcontext = new CompanyDbcontext();
            //var Dept = dbcontext.Set<Department>().GroupJoin(dbcontext.Set<Employee>(),
            //    D => D.DeptID, E => E.DepartmentId, (D, Employee) => new
            //    {
            //        Department = D,
            //        Employee
            //    }).SelectMany(x => x.Employee.DefaultIfEmpty(), (R, E) => new
            //    {
            //        DepartmentId = R.Department.DeptID,
            //        DeptName = R.Department.DeotName,
            //        EmpName = E != null ? E.EmpName : "No Employee",
            //        EmpId = E != null ? E.EmpId : 0
            //    });


            //   LINQ Query syntax    //

            //Dept = from d in dbcontext.Set<Department>()
            //       join e in dbcontext.Set<Employee>()
            //       on d.DeptID equals e.DepartmentId into Employee
            //       select new
            //       {
            //           Department = d,
            //           Employee
            //       } into Groups
            //       from e in Groups.Employee.DefaultIfEmpty()
            //       select new
            //       {
            //           DepartmentId = Groups.Department.DeptID,
            //           DeptName = Groups.Department.DeotName,
            //           EmpName = e != null ? e.EmpName : "No Employee",
            //           EmpId = e != null ? e.EmpId : 0
            //       };


            //foreach (var d in Dept) 
            //Console.WriteLine(d); 
            #endregion
            #region Example 02 

            //using CompanyDbcontext dbcontext = new CompanyDbcontext();
            //var result = dbcontext.Set<Employee>().GroupJoin(dbcontext.Set<Department>(),
            //    e => e.DepartmentId, e => e.DeptID, (e, Department) => new
            //    {
            //        Employee = e,
            //        Department
            //    }).SelectMany(x => x.Department.DefaultIfEmpty(), (r, d) => new
            //    {
            //        DepartmentId = d != null ? d.DeptID : 0 ,
            //        Empid = r.Employee.EmpId
            //    });

            //foreach (var item in result)
            //{
            //    Console.WriteLine( item);
            //}



            #endregion
            #endregion
            #region Cross Join

            //using CompanyDbcontext dbcontext = new CompanyDbcontext();

            //var result = dbcontext.Set<Employee>().SelectMany(E => dbcontext.Set<Department>().Select (D => new
            //{
            //    E.EmpName,
            //    D.DeotName
            //}));

            //result = from E in dbcontext.Set<Employee>()
            //         from D in dbcontext.Set<Department>()
            //            select new
            //            {
            //                E.EmpName,
            //                D.DeotName
            //            };

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region TPCT INhertance

            //using DBContextInhertance dBContext = new DBContextInhertance();
            //var FullTime = new FullTimeEmployee()
            //    {
            //     Name = "Amr", Salary = 4000, Age = 30, HireDate = DateTime.Now 
            //    };
            //var partTime = new FullTimeEmployee()
            //    {
            //     Name = "Ali", Salary = 7000, Age = 30, HireDate = DateTime.Now 
            //    };
            //dBContext.Add(FullTime);
            //dBContext.Add(partTime);
            //dBContext.SaveChanges();

            #endregion

        }




    }
}
