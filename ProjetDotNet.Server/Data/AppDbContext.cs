using Microsoft.EntityFrameworkCore;
using ProjetDotNet.Server.Models;

namespace ProjetDotNet.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ReservationSeat> ReservationSeats { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // ============================
            // SEED DES EVENEMENTS
            // ============================
            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    Id = 1,
                    Name = "Nuit des Champions",
                    Description = "Gala de boxe professionnelle",
                    Date = DateTime.UtcNow.AddDays(10),
                    VenueName = "Brussels Fight Arena"
                },
                new Event
                {
                    Id = 2,
                    Name = "Helb Boxing Night",
                    Description = "Gala universitaire",
                    Date = DateTime.UtcNow.AddDays(20),
                    VenueName = "HELB Sports Hall"
                }
            );



            // ============================
            // SEED DES SEATS POUR EVENT 1
            // ============================
            var seats = new List<Seat>();
            int id = 1;

            for (int row = 1; row <= 5; row++)
            {
                for (int number = 1; number <= 10; number++)
                {
                    seats.Add(new Seat
                    {
                        Id = id++,
                        EventId = 1,
                        Row = row,
                        Number = number,
                        Status = SeatStatus.Libre, // IMPORTANT
                        Price = 50,
                        Zone = "N"
                    });
                }
            }

            modelBuilder.Entity<Seat>().HasData(seats);



            // ============================
            // Relation ReservationSeat → Reservation
            // ============================
            modelBuilder.Entity<ReservationSeat>()
                .HasOne(rs => rs.Reservation)
                .WithMany(r => r.Seats)
                .HasForeignKey(rs => rs.ReservationId);



            // ============================
            // Relation ReservationSeat → Seat
            // ============================
            modelBuilder.Entity<ReservationSeat>()
                .HasOne(rs => rs.Seat)
                .WithMany() // un Seat n'a pas la liste des reservations
                .HasForeignKey(rs => rs.SeatId);



            // ============================
            // Relation Reservation → Event
            // ⚠️ Désactive DELETE CASCADE pour éviter l'erreur SQL
            // ============================
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Event)
                .WithMany() // ou .WithMany(e => e.Reservations) si tu as la collection dans Event
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.NoAction); // 🚀 Fix du problème "multiple cascade paths"
        }
    }
}
