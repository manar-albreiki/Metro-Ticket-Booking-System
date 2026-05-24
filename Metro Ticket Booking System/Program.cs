using Metro_Ticket_Booking_System.Data;
using Microsoft.EntityFrameworkCore;


namespace Metro_Ticket_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext db = new AppDbContext();
            // Add Stations
            //Station station1 = new Station()
            //{
            //    Name = "London Bridge",
            //    Location = "London"
            //};

            //Station station2 = new Station()
            //{
            //    Name = "Manchester Central",
            //    Location = "Manchester"
            //};
            //db.Stations.Add(station1);
            //db.Stations.Add(station2);

            //// Add Trains

            //Train train1 = new Train()
            //{
            //    Number = "UK101",
            //    Capacity = 250
            //};

            //Train train2 = new Train()
            //{
            //    Number = "UK202",
            //    Capacity = 180
            //};
            //db.Trains.Add(train1);
            //db.Trains.Add(train2);

            //db.SaveChanges();
            //// Add Tickets

            //Ticket ticket1 = new Ticket()
            //{
            //    PassengerName = "James",
            //    Price = 25,
            //    TravelDate = DateTime.Now,

            //    TrainId = train1.Id,
            //    StationId = station1.Id
            //};

            //Ticket ticket2 = new Ticket()
            //{
            //    PassengerName = "Emily",
            //    Price = 18,
            //    TravelDate = DateTime.Now,

            //    TrainId = train1.Id,
            //    StationId = station2.Id
            //};

            //Ticket ticket3 = new Ticket()
            //{
            //    PassengerName = "Oliver",
            //    Price = 30,
            //    TravelDate = DateTime.Now,

            //    TrainId = train2.Id,
            //    StationId = station1.Id
            //};

            //Ticket ticket4 = new Ticket()
            //{
            //    PassengerName = "Sophia",
            //    Price = 22,
            //    TravelDate = DateTime.Now,

            //    TrainId = train2.Id,
            //    StationId = station2.Id
            //};

            //Ticket ticket5 = new Ticket()
            //{
            //    PassengerName = "Harry",
            //    Price = 15,
            //    TravelDate = DateTime.Now,

            //    TrainId = train1.Id,
            //    StationId = station1.Id
            //};

            //db.Tickets.Add(ticket1);
            //db.Tickets.Add(ticket2);
            //db.Tickets.Add(ticket3);
            //db.Tickets.Add(ticket4);
            //db.Tickets.Add(ticket5);
            //db.SaveChanges();


            //LINQ Queries
            Console.WriteLine("===All Tickets===");
            var result01 = db.Tickets.Select(x => x.PassengerName);
            foreach (var i in result01) {
                Console.WriteLine(i);
            }
            Console.WriteLine("=== tickets with price greater than 20.===");
            var result02 = db.Tickets.Where(x => x.Price>20);
            foreach (var t in result02)
            {
                Console.WriteLine(
                        $"Passenger: {t.PassengerName} | " +
                        $"Price: {t.Price} | " +
                        $"Travel Date: {t.TravelDate}"
                          );
            }

            Console.WriteLine("===Get the first ticket for a specific passenger.===");
            var result03 = db.Tickets.FirstOrDefault(x => x.PassengerName == "James");
            Console.WriteLine(
                 $"Passenger: {result03.PassengerName} | " +
                 $"Price: {result03.Price} | " +
                 $"Travel Date: {result03.TravelDate}"
                );

            Console.WriteLine("===total tickets===");
            var result04 = db.Tickets.Count();
            Console.WriteLine($"Total Tickets = {result04}");

            Console.WriteLine("===Order tickets by price descending.===");
            var result05 = db.Tickets.OrderByDescending(x => x.Price);
            foreach (var t in result05)
            {
                Console.WriteLine(
                        $"Passenger: {t.PassengerName} | " +
                        $"Price: {t.Price}  " 
                          );
            }
            Console.WriteLine("==Load Related Data==");
            var result = db.Tickets
                        .Include(x => x.Trains).Include(x => x.Stations)
                        .ToList();
            foreach (var t in result)
            {
                Console.WriteLine(
                    $"Passenger: {t.PassengerName} | " +
                    $"Train: {t.Trains.Number} | " +
                    $"Station: {t.Stations.Name} | " +
                    $"Price: {t.Price}"
                );
            }
        }
    }
}
