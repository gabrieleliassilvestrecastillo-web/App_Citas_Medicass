using System.Globalization;

namespace App_Citas_Medicas.Converters;

// Convierte un nombre de color en texto (ej. "LightBlue") al Color real de MAUI, vía reflexión sobre Colors.
public class NombreColorAColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string? nombre = value as string;
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return Colors.Transparent;
        }

        var campo = typeof(Colors).GetField(nombre.Trim());
        if (campo?.GetValue(null) is Color color)
        {
            return color;
        }

        // Si el nombre no existe en Colors, mejor gris que reventar la pantalla.
        return Colors.Gray;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // No se necesita: la selección siempre se compara por el nombre (string).
        throw new NotImplementedException();
    }
}
