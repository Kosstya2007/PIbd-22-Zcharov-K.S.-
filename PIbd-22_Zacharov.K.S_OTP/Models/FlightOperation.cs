using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pibd_22_Zacharov.K.S_OTP;

[Table("flight_operations")]
public class FlightOperation
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Column("date")]
    public DateOnly Date { get; private set; }

    [Column("occupied_seats")]
    public int OccupiedSeats { get; private set; }

    [Column("capacity")]
    public int Capacity { get; private set; }

    [Column("flight_id")]
    [ForeignKey(nameof(Flight))]
    public int FlightId { get; private set; }

    [Column("aircraft_id")]
    [ForeignKey(nameof(Aircraft))]
    public int AircraftId { get; private set; }

    [Column("status")]
    public FlightStatus Status { get; private set; }

    public Flight? Flight { get; private set; }

    public Aircraft? Aircraft { get; private set; }

    private FlightOperation(
        int id,
        DateOnly date,
        int occupiedSeats,
        int capacity,
        int flightId,
        int aircraftId,
        FlightStatus status)
    {
        Id = id;
        Date = date;
        OccupiedSeats = occupiedSeats;
        Capacity = capacity;
        FlightId = flightId;
        AircraftId = aircraftId;
        Status = status;
    }

    public static FlightOperation Create(
        int id,
        DateOnly date,
        int occupiedSeats,
        int capacity,
        int flightId,
        int aircraftId,
        FlightStatus status)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(occupiedSeats);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(occupiedSeats, capacity);

        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status));
        }

        return new FlightOperation(id, date, occupiedSeats, capacity, flightId, aircraftId, status);
    }
}
