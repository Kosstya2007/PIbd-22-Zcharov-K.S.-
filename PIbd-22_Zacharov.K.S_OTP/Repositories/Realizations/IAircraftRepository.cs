

namespace Pibd_22_Zacharov.K.S_OTP;

public interface IAircraftRepository
{
    IEnumerable<Aircraft> GetAll();

    Aircraft? GetById(int id);

    void Create(Aircraft aircraft);

    void Update(Aircraft aircraft);

    void Delete(int id);
}
