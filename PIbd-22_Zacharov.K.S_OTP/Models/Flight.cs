using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pibd_22_Zacharov.K.S_OTP;

[Table("flights")]
public class Flight
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Required]
    [MaxLength(10)]
    [Column("number")]
    public string Number { get; private set; }

    [Required]
    [MaxLength(255)]
    [Column("destination")]
    public string Destination { get; private set; }

    [Column("departure_time")]
    public TimeOnly DepartureTime { get; private set; }

    [Column("arrival_time")]
    public TimeOnly ArrivalTime { get; private set; }

    public ICollection<FlightDayOfWeek> OperatingDays { get; private set; } = new List<FlightDayOfWeek>();

    private Flight(int id, string number, string destination, TimeOnly departureTime, TimeOnly arrivalTime)
    {
        Id = id;
        Number = number;
        Destination = destination;
        DepartureTime = departureTime;
        ArrivalTime = arrivalTime;
    }

    public static Flight Create(
        int id,
        string number,
        string destination,
        TimeOnly departureTime,
        TimeOnly arrivalTime,
        IEnumerable<FlightDayOfWeek> operatingDays)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        ArgumentNullException.ThrowIfNull(operatingDays);

        return new Flight(id, number.Trim(), destination.Trim(), departureTime, arrivalTime)
        {
            OperatingDays = operatingDays.ToList()
        };
    }

    public bool IsOperatedOn(int weekDayId)
    {
        return OperatingDays.Any(day => day.WeekDayId == weekDayId);
    }
}
