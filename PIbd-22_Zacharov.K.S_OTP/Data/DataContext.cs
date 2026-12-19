using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Pibd_22_Zacharov.K.S_OTP;

public class DataContext : DbContext
{
    private const string ConnectionStringName = "DefaultConnection";

    private static readonly string[] WeekDayNames =
    {
        "Понедельник",
        "Вторник",
        "Среда",
        "Четверг",
        "Пятница",
        "Суббота",
        "Воскресенье"
    };

    private readonly IConfiguration _configuration;
    private readonly ILoggerFactory _loggerFactory;

    public DataContext(IConfiguration configuration, ILoggerFactory loggerFactory)
    {
        _configuration = configuration;
        _loggerFactory = loggerFactory;
    }

    public DbSet<Aircraft> Aircrafts => Set<Aircraft>();

    public DbSet<Flight> Flights => Set<Flight>();

    public DbSet<WeekDay> WeekDays => Set<WeekDay>();

    public DbSet<FlightDayOfWeek> FlightDayOfWeeks => Set<FlightDayOfWeek>();

    public DbSet<FlightOperation> FlightOperations => Set<FlightOperation>();

    public DbSet<DailySales> DailySalesRecords => Set<DailySales>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseNpgsql(_configuration.GetConnectionString(ConnectionStringName))
            .UseLoggerFactory(_loggerFactory)
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureFlightDayOfWeek(modelBuilder);
        ConfigureFlightOperation(modelBuilder);
        ConfigureDailySales(modelBuilder);
        ConfigureUniqueIndexes(modelBuilder);
        SeedWeekDays(modelBuilder);
    }

    private static void ConfigureFlightDayOfWeek(ModelBuilder modelBuilder)
    {
        var flightDayOfWeek = modelBuilder.Entity<FlightDayOfWeek>();

        flightDayOfWeek.HasKey(day => new { day.FlightId, day.WeekDayId });

        flightDayOfWeek
            .HasOne(day => day.Flight)
            .WithMany(flight => flight.OperatingDays)
            .HasForeignKey(day => day.FlightId)
            .OnDelete(DeleteBehavior.Cascade);

        flightDayOfWeek
            .HasOne(day => day.WeekDay)
            .WithMany()
            .HasForeignKey(day => day.WeekDayId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureFlightOperation(ModelBuilder modelBuilder)
    {
        var flightOperation = modelBuilder.Entity<FlightOperation>();

        flightOperation
            .HasOne(operation => operation.Flight)
            .WithMany()
            .HasForeignKey(operation => operation.FlightId)
            .OnDelete(DeleteBehavior.Restrict);

        flightOperation
            .HasOne(operation => operation.Aircraft)
            .WithMany()
            .HasForeignKey(operation => operation.AircraftId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureDailySales(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DailySales>()
            .HasOne(sales => sales.FlightOperation)
            .WithMany()
            .HasForeignKey(sales => sales.FlightOperationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureUniqueIndexes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Flight>()
            .HasIndex(flight => flight.Number)
            .IsUnique();

        modelBuilder.Entity<Aircraft>()
            .HasIndex(aircraft => aircraft.Model)
            .IsUnique();

        modelBuilder.Entity<FlightOperation>()
            .HasIndex(operation => new { operation.FlightId, operation.Date })
            .IsUnique();

        modelBuilder.Entity<DailySales>()
            .HasIndex(sales => new { sales.FlightOperationId, sales.Date })
            .IsUnique();
    }

    private static void SeedWeekDays(ModelBuilder modelBuilder)
    {
        var weekDays = WeekDayNames
            .Select((name, index) => WeekDay.Create(index + 1, name))
            .ToList();

        modelBuilder.Entity<WeekDay>().HasData(weekDays);
    }
}
