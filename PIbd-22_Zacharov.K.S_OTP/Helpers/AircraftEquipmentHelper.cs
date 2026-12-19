namespace Pibd_22_Zacharov.K.S_OTP;

public static class AircraftEquipmentHelper
{
    public static IReadOnlyList<AircraftEquipment> SingleItems { get; } = new[]
    {
        AircraftEquipment.WiFi,
        AircraftEquipment.PowerOutlets,
        AircraftEquipment.PersonalScreens,
        AircraftEquipment.HotMeals
    };

    public static string GetDisplayName(AircraftEquipment item)
    {
        return item switch
        {
            AircraftEquipment.WiFi => "Wi-Fi",
            AircraftEquipment.PowerOutlets => "Розетки",
            AircraftEquipment.PersonalScreens => "Персональные экраны",
            AircraftEquipment.HotMeals => "Горячее питание",
            _ => string.Empty
        };
    }

    public static string ToDisplayString(AircraftEquipment equipment)
    {
        if (equipment == AircraftEquipment.None)
        {
            return "—";
        }

        var names = SingleItems
            .Where(item => equipment.HasFlag(item))
            .Select(GetDisplayName);

        return string.Join(", ", names);
    }
}
