using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metro_Ticket_Booking_System
{
    public class Ticket
    {
        public int Id { get; set; }
        public string PassengerName { get; set; }
        public decimal Price { get; set; }
        public DateTime TravelDate { get; set; }
        // Foreign Key
        public int TrainId { get; set; }
      
        public int StationId { get; set; }
        // Navigation Property
        public Train Trains { get; set; }

        public Station Stations { get; set; }
       
    }
}
