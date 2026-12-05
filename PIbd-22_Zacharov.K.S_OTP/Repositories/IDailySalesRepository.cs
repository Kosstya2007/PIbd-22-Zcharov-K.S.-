namespace Pibd_22_Zacharov.K.S_OTP;

public interface IDailySalesRepository
{
    IEnumerable<DailySales> GetAll();

    IEnumerable<DailySales> GetByFlightOperationId(int flightOperationId);

    void Create(DailySales dailySales);
}
