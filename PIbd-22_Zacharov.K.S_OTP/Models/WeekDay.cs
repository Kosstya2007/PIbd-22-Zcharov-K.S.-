using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pibd_22_Zacharov.K.S_OTP;

[Table("week_days")]
public class WeekDay
{
    private const int SundayId = 7;

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("id")]
    public int Id { get; private set; }

    [Required]
    [MaxLength(20)]
    [Column("name")]
    public string Name { get; private set; }

    private WeekDay(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public static WeekDay Create(int id, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new WeekDay(id, name.Trim());
    }

    public static int GetIdForDate(DateOnly date)
    {
        return date.DayOfWeek == DayOfWeek.Sunday ? SundayId : (int)date.DayOfWeek;
    }
}
