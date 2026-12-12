using AmericanAirlines.FleetManagement.u20221b756.Fleet.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.FlightOperations.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Domain.Model;
using AmericanAirlines.FleetManagement.u20221b756.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AmericanAirlines.FleetManagement.u20221b756.Infrastructure.Persistence;

/// <summary>Relational persistence boundary shared by the Fleet and Flight Operations contexts.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public sealed class FleetManagementDbContext(DbContextOptions<FleetManagementDbContext> options)
    : DbContext(options)
{
    /// <summary>Gets the aircraft aggregates.</summary>
    public DbSet<Aircraft> Aircrafts => Set<Aircraft>();

    /// <summary>Gets the flight aggregates.</summary>
    public DbSet<Flight> Flights => Set<Flight>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aircraft>(entity =>
        {
            entity.HasKey(aircraft => aircraft.Id);
            entity.Property(aircraft => aircraft.Id).ValueGeneratedOnAdd();
            entity.Property(aircraft => aircraft.TailNumber).HasMaxLength(16).IsRequired();
            entity.HasIndex(aircraft => aircraft.TailNumber).IsUnique();
            entity.Property(aircraft => aircraft.Model).HasMaxLength(120).IsRequired();
            entity.Ignore(aircraft => aircraft.OperationalStatus);
            entity.OwnsOne(aircraft => aircraft.MaintenancePeriod, period =>
            {
                var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
                    value => value.ToDateTime(TimeOnly.MinValue),
                    value => DateOnly.FromDateTime(value));
                period.Property(value => value.StartDate)
                    .HasConversion(dateOnlyConverter)
                    .HasColumnType("date");
                period.Property(value => value.EndDate)
                    .HasConversion(dateOnlyConverter)
                    .HasColumnType("date");
            });
            entity.Navigation(aircraft => aircraft.MaintenancePeriod).IsRequired();
        });

        modelBuilder.Entity<Flight>(entity =>
        {
            entity.HasKey(flight => flight.Id);
            entity.Property(flight => flight.Id).ValueGeneratedOnAdd();
            entity.Property(flight => flight.AircraftId).IsRequired();
            entity.Property(flight => flight.FlightNumber).HasMaxLength(32).IsRequired();
            entity.HasIndex(flight => flight.FlightNumber).IsUnique();
            entity.Property(flight => flight.PassengerCount).IsRequired();
            entity.Property(flight => flight.FlightStatus)
                .HasConversion<string>()
                .HasMaxLength(16)
                .IsRequired();
            entity.Property(flight => flight.DepartureTime).IsRequired();
        });

        PhysicalNamingStrategy.Apply(modelBuilder);
    }

    /// <summary>Sets aggregate audit timestamps before EF Core persists changes.</summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The number of state entries written to the database.</returns>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditTimestamps(ChangeTracker.Entries<AggregateRoot>(), DateTime.UtcNow);
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Seeds the five aircraft required by the assignment without duplicating existing IDs.</summary>
    /// <param name="context">The database context receiving the seed records.</param>
    /// <param name="cancellationToken">The initialization cancellation token.</param>
    public static async Task SeedAsync(
        FleetManagementDbContext context,
        CancellationToken cancellationToken)
    {
        var existingIds = await context.Aircrafts
            .Select(aircraft => aircraft.Id)
            .ToHashSetAsync(cancellationToken);
        var seedAircraft = new[]
        {
            new Aircraft(1, "N901AA", "Boeing 787-9 Dreamliner",
                new MaintenancePeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31))),
            new Aircraft(2, "N902AA", "Airbus A321neo",
                new MaintenancePeriod(new DateOnly(2026, 2, 15), new DateOnly(2029, 6, 30))),
            new Aircraft(3, "N903AA", "Boeing 777-300ER",
                new MaintenancePeriod(new DateOnly(2026, 3, 1), new DateOnly(2028, 10, 15))),
            new Aircraft(4, "N904AA", "Boeing 737 MAX 8",
                new MaintenancePeriod(new DateOnly(2026, 5, 10), new DateOnly(2030, 5, 10))),
            new Aircraft(5, "N905AA", "Airbus A319-100",
                new MaintenancePeriod(new DateOnly(2026, 7, 1), new DateOnly(2031, 7, 1)))
        };

        foreach (var aircraft in seedAircraft.Where(aircraft => !existingIds.Contains(aircraft.Id)))
        {
            context.Aircrafts.Add(aircraft);
        }

        if (seedAircraft.Any(aircraft => !existingIds.Contains(aircraft.Id)))
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static void UpdateAuditTimestamps(
        IEnumerable<EntityEntry<AggregateRoot>> entries,
        DateTime utcNow)
    {
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.MarkCreated(utcNow);
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.MarkUpdated(utcNow);
                entry.Property(aggregate => aggregate.CreatedAt).IsModified = false;
            }
        }
    }
}
