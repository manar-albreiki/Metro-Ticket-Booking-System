using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metro_Ticket_Booking_System.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet <Station> Stations { get; set; }
        public DbSet <Ticket> Tickets { get; set; }
        public DbSet<Train> Trains { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=MetroDB;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
