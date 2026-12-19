namespace Pibd_22_Zacharov.K.S_OTP;

public sealed record FlightOperationReportRow(
    DateOnly Date,
    string Operation,
    string FlightNumber,
    string Destination,
    string AircraftModel,
    string Status,
    int? OccupiedSeats,
    int? TicketsSold,
    decimal? Revenue);
