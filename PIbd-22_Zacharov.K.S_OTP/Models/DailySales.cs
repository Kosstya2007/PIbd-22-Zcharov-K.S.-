using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pibd_22_Zacharov.K.S_OTP;

[Table("daily_sales")]
public class DailySales
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Column("date")]
    public DateOnly Date { get; private set; }

    [Column("tickets_sold")]
    public int TicketsSold { get; private set; }

    [Column("revenue", TypeName = "numeric(18,2)")]
    public decimal Revenue { get; private set; }

    [Column("flight_operation_id")]
    [ForeignKey(nameof(FlightOperation))]
    public int FlightOperationId { get; private set; }

    public FlightOperation? FlightOperation { get; private set; }

    private DailySales(int id, DateOnly date, int ticketsSold, decimal revenue, int flightOperationId)
    {
        Id = id;
        Date = date;
        TicketsSold = ticketsSold;
        Revenue = revenue;
        FlightOperationId = flightOperationId;
    }

    public static DailySales Create(int id, DateOnly date, int ticketsSold, decimal revenue, int flightOperationId)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ticketsSold);
        ArgumentOutOfRangeException.ThrowIfNegative(revenue);

        return new DailySales(id, date, ticketsSold, revenue, flightOperationId);
    }
}
