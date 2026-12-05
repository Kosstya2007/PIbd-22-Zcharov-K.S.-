using System.ComponentModel.DataAnnotations.Schema;

namespace Pibd_22_Zacharov.K.S_OTP;

[Table("flight_day_of_week")]
public class FlightDayOfWeek
{
    [Column("flight_id")]
    [ForeignKey(nameof(Flight))]
    public int FlightId { get; private set; }

    [Column("week_day_id")]
    [ForeignKey(nameof(WeekDay))]
    public int WeekDayId { get; private set; }

    public Flight? Flight { get; private set; }

    public WeekDay? WeekDay { get; private set; }

    private FlightDayOfWeek(int flightId, int weekDayId)
    {
        FlightId = flightId;
        WeekDayId = weekDayId;
    }

    public static FlightDayOfWeek Create(int flightId, int weekDayId)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(flightId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weekDayId);

        return new FlightDayOfWeek(flightId, weekDayId);
    }
}
