using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuickBookPro.Models;

namespace QuickBookPro.Context
{
    public class QuickBookDbContext : IdentityDbContext<AppUser>
    {
        public QuickBookDbContext(DbContextOptions<QuickBookDbContext> options) : base(options)
        {
        }

        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var seedDate = new DateTime(2026, 4, 9, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasQueryFilter(b => !b.IsDeleted);
            });

            modelBuilder.Entity<Booking>().HasData(
                new Booking
                {
                    Id = 1,
                    CustomerName = "Ziad Rafat",
                    Phone = "01012345678",
                    ServiceName = "Code Review Session",
                    AppointmentDate = seedDate.AddDays(1),
                    CreatedAt = seedDate,
                    Price = 150
                },
                new Booking
                {
                    Id = 2,
                    CustomerName = "Amira Mohammed",
                    Phone = "01098765432",
                    ServiceName = "Technical Consultation",
                    AppointmentDate = seedDate.AddDays(2),
                    CreatedAt = seedDate,
                    Price = 300
                },
                new Booking
                {
                    Id = 3,
                    CustomerName = "Saher Abdou",
                    Phone = "01156789012",
                    ServiceName = "UI/UX Design Session",
                    AppointmentDate = seedDate.AddDays(3),
                    CreatedAt = seedDate,
                    Price = 200
                },
                new Booking
                {
                    Id = 4,
                    CustomerName = "Mostafa Rasheedy",
                    Phone = "01234567890",
                    ServiceName = "Database Optimization",
                    AppointmentDate = seedDate.AddDays(4),
                    CreatedAt = seedDate,
                    Price = 100
                },
                new Booking
                {
                    Id = 5,
                    CustomerName = "Aya Abdelkhalk",
                    Phone = "01187654321",
                    ServiceName = "API Integration",
                    AppointmentDate = seedDate.AddDays(5),
                    CreatedAt = seedDate,
                    Price = 250
                }
            );
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = null;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}