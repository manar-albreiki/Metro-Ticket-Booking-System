using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metro_Ticket_Booking_System
{
    public class Train
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int Capacity { get; set; }

        public List <Ticket> Tickets { get; set; }
       
    }
}
