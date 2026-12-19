namespace Pibd_22_Zacharov.K.S_OTP;

public interface IFlightOperationRepository
{
    IEnumerable<FlightOperation> GetAll();

    FlightOperation? GetById(int id);

    void Create(FlightOperation flightOperation);
}
