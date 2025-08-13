    using Microsoft.EntityFrameworkCore;
    using SmartParking.API.Models;

    namespace SmartParking.API.Data
    {
        public class ParkingContext : DbContext
        {
            public ParkingContext(DbContextOptions<ParkingContext> options) : base(options) { }

            public DbSet<User> Users { get; set; } = null!;
            public DbSet<ParkingStructure> ParkingStructures { get; set; } = null!;
            public DbSet<ParkingSpot> ParkingSpots { get; set; } = null!;
            public DbSet<Booking> Bookings { get; set; } = null!;
            public DbSet<Payment> Payments { get; set; } = null!;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<User>(entity =>
                {
                    entity.HasIndex(u => u.Email).IsUnique();
                    entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                    entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
                    entity.Property(u => u.Role).IsRequired().HasMaxLength(20);
                });

                modelBuilder.Entity<ParkingStructure>(entity =>
                {
                    entity.Property(ps => ps.Name).IsRequired().HasMaxLength(150);
                    entity.Property(ps => ps.TypeOfVehicle).IsRequired().HasMaxLength(20);
                    entity.Property(ps => ps.Location).HasMaxLength(250);

                    entity.HasOne(ps => ps.Owner)
                          .WithMany(u => u.ParkingStructures)
                          .HasForeignKey(ps => ps.OwnerId)
                          .OnDelete(DeleteBehavior.Cascade);
                });

                modelBuilder.Entity<ParkingSpot>(entity =>
                {
                    entity.Property(ps => ps.Name).IsRequired().HasMaxLength(50);
                    entity.Property(ps => ps.PricePerHour).HasColumnType("decimal(8, 2)").IsRequired();
                    entity.Property(ps => ps.IsAvailable).HasDefaultValue(true);
                    entity.Property(ps => ps.Status).IsRequired().HasMaxLength(20);

                    entity.HasOne(ps => ps.ParkingStructure)
                          .WithMany(pst => pst.Spots)
                          .HasForeignKey(ps => ps.ParkingStructureId)
                          .OnDelete(DeleteBehavior.Cascade);
                });

                modelBuilder.Entity<Booking>(entity =>
                {
                    entity.Property(b => b.VehicleNumber).IsRequired().HasMaxLength(30);
                    entity.Property(b => b.Status).IsRequired().HasMaxLength(20);
                    entity.Property(b => b.Amount).HasColumnType("decimal(8, 2)").IsRequired();

                    entity.HasOne(b => b.ParkingSpot)
                          .WithMany(ps => ps.Bookings)
                          .HasForeignKey(b => b.ParkingSpotId)
                          .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(b => b.User)
                          .WithMany(u => u.Bookings)
                          .HasForeignKey(b => b.UserId)
                          .OnDelete(DeleteBehavior.Restrict);
                });

                modelBuilder.Entity<Payment>(entity =>
                {
                    entity.Property(p => p.PaymentProvider).HasMaxLength(50);
                    entity.Property(p => p.ProviderPaymentId).HasMaxLength(100);
                    entity.Property(p => p.Status).HasMaxLength(20);

                    entity.HasOne(p => p.Booking)
                          .WithMany()
                          .HasForeignKey(p => p.BookingId)
                          .OnDelete(DeleteBehavior.Cascade);
                });
            }
        }
    }
