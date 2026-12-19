namespace Pibd_22_Zacharov.K.S_OTP;

public interface IWeekDayRepository
{
    IEnumerable<WeekDay> GetAll();

    WeekDay? GetById(int id);
}
