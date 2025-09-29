using Demo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Demo.DbContext
{
    public class DbContextDataSeeding
    {
            //public static bool Dataseeding(CompanyDbcontext dbContext)
            //{
            //    try
            //    {
            //        if (dbContext.Set<Employee>().Any()) return false;
            //        var employeedata = File.ReadAllText("Fille\\employees.json");
            //        if (string.IsNullOrWhiteSpace(employeedata)) return false;

            //        var employees = JsonSerializer.Deserialize<List<Employee>>(employeedata, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            //        if (employees is null || employees.Count == 0) return false;

            //        dbContext.Set<Employee>().AddRange(employees);
            //        return dbContext.SaveChanges() > 0;
            //    }
            //    catch
            //    {
            //        return false;
            //    }
            //}
        
    }
}
