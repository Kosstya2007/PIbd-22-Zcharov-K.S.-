namespace Pibd_22_Zacharov.K.S_OTP;

public static class FlightStatusHelper
{
    public static string GetDisplayName(FlightStatus status)
    {
        return status switch
        {
            FlightStatus.Scheduled => "Запланирован",
            FlightStatus.Completed => "Выполнен",
            FlightStatus.Cancelled => "Отменен",
            _ => string.Empty
        };
    }
}
