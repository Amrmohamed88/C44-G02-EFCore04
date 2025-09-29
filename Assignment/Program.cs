using Assignment.DbContextAirline;
using Assignment.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // using AirlineDBContext dBContext = new AirlineDBContext();
            // var trans01 = dBContext.Set<Airline>().Include(A => A.airCrafts)
            //     .ThenInclude(ac => ac.aircraftRoutes).ThenInclude(ar => ar.route)
            //     .FirstOrDefault(A => A.Name == "EgyptAir");

            // if (trans01 is not null)
            // {
            //     Console.WriteLine($"Airline: {trans01.Name}");
            // }

            //foreach (var aircraft in trans01.airCrafts)
            // {
            //     Console.WriteLine($"\t {aircraft.Name}");
            //     foreach (var aircraftRoute in aircraft.aircraftRoutes)
            //     {
            //         Console.WriteLine($"\t{aircraftRoute.route}");
            //     }
            // }
            #endregion
            #region Q02
            //using AirlineDBContext dBContext = new AirlineDBContext();

            //var airline = dBContext.Set<Airline>().FirstOrDefault(a => a.Name == "EgyptAir");

            //if (airline is not null)
            //{
            //    dBContext.Entry(airline).Collection(a => a.employees).Load();
            //    Console.WriteLine(airline.Name);
            //}



            #endregion
            #region Q03
            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var tran = dBContext.Set<Airline>().FirstOrDefault(A => A.Name == "EgyptAir");

            //dBContext.Entry(tran).Collection(A => A.transactions).Query()
            //    .Where(T => T.Amount > 10000).Load();

            //foreach (var transaction in tran.transactions)
            //{
            //    Console.WriteLine(transaction);
            //};

            #endregion
            #region Q04
            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var Query = dBContext.Set<Route>().Include(r => r.aircraftRoutes)
            //    .ThenInclude(ar => ar.aircraft).ToList();
            //foreach (var aircraft in Query)
            //{
            //    Console.WriteLine(aircraft.Id);
            //    Console.WriteLine(aircraft.Orgin);
            //    Console.WriteLine(aircraft.aircraftRoutes);
            //    Console.WriteLine(aircraft.Classification);
            //}
            #endregion
            #region Q05
            //using AirlineDBContext dBContext = new AirlineDBContext();

            //var query = dBContext.Set<AirCraft>().Include(ac => ac.airline);
            //foreach (var aircraft in query)
            //{
            //    Console.WriteLine($"Aircraft Name: {aircraft.Name}, Airline Name: {aircraft.airline.Name}");
            //}

            #endregion
            #region Q06  List all employees with their airline name. 

            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var employeename = dBContext.Set<Employee>().Join(
            //    dBContext.Set<Airline>(), e => e.AirlineId,
            //    a => a.Id, (e, a) => new
            //    {
            //        Employeename = e.Name,
            //        airlinename = a.Name
            //    });

            //foreach (var emp in employeename)
            //{
            //    Console.WriteLine($"{emp.Employeename}  --- {emp.airlinename}");
            //}


            #endregion
            #region Q07  Show all routes with the aircraft model assigned and the airline name that owns the aircraft. 

            //using AirlineDBContext dBContext = new AirlineDBContext();

            //var routes = from r in dBContext.Set<Route>()
            //             join ar in dBContext.Set<AircraftRoute>() 
            //             on r.Id equals ar.RouteId 
            //             join ac in dBContext.Set<AirCraft>()
            //             on ar.AircraftId equals ac.Id
            //             join al in dBContext.Set<Airline>()    
            //             on ac.AirlineId equals al.Id
            //             select new
            //             {
            //                 RouteId = r.Id,
            //                 Origin = r.Orgin,
            //                 Destination = r.Destination,
            //                 AirlineName = ac.airline.Name
            //             };

            //foreach (var route in routes)
            //{
            //    Console.WriteLine(route);
            //}



            #endregion
            #region Q08
            //using AirlineDBContext dBContext = new AirlineDBContext();

            //var list = dBContext.Set<Airline>().GroupJoin(dBContext.Set<Employee>(),
            //    a => a.Id, ar => ar.AirlineId, (a, ac) => new
            //    {
            //     Airline = a , 
            //     aircraftmodels = ac.Select(e => e.Name)
            //    });

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item.Airline.Id);
            //    Console.WriteLine(item.aircraftmodels);
            //}


            #endregion
            #region Q09
            //using AirlineDBContext dBContext = new AirlineDBContext();

            //var trans = dBContext.Set<Transaction>().Join(dBContext.Set<Airline>(), t => t.AirlineId,
            //    a => a.Id, (t, a) => new
            //    {
            //        TransactionId = t.Id,
            //        Amount = t.Amount,
            //        Description = t.Description,
            //        AirlineName = a.Name
            //    }).Where(t => t.Amount > 20000).ToList();


            //foreach (var i in trans)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion
            #region Q10

            #endregion
        }
    }
}
