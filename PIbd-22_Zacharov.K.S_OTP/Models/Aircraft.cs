using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pibd_22_Zacharov.K.S_OTP;

[Table("aircrafts")]
public class Aircraft
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Required]
    [MaxLength(50)]
    [Column("model")]
    public string Model { get; private set; }

    [Column("capacity")]
    public int Capacity { get; private set; }

    [Column("equipment")]
    public AircraftEquipment Equipment { get; private set; }

    private Aircraft(int id, string model, int capacity, AircraftEquipment equipment)
    {
        Id = id;
        Model = model;
        Capacity = capacity;
        Equipment = equipment;
    }

    public static Aircraft Create(int id, string model, int capacity, AircraftEquipment equipment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);

        return new Aircraft(id, model.Trim(), capacity, equipment);
    }
}
