namespace App_Citas_Medicas.Services;

// Calcula la próxima fecha real del calendario para un día de semana guardado como texto (ej. "Lunes").
public static class FechaUtil
{
    private static readonly Dictionary<string, DayOfWeek> DiasPorNombre = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Domingo"] = DayOfWeek.Sunday,
        ["Lunes"] = DayOfWeek.Monday,
        ["Martes"] = DayOfWeek.Tuesday,
        ["Miércoles"] = DayOfWeek.Wednesday,
        ["Miercoles"] = DayOfWeek.Wednesday,
        ["Jueves"] = DayOfWeek.Thursday,
        ["Viernes"] = DayOfWeek.Friday,
        ["Sábado"] = DayOfWeek.Saturday,
        ["Sabado"] = DayOfWeek.Saturday,
    };

    // Devuelve la próxima fecha (incluyendo hoy) en que cae ese día, o null si no se reconoce.
    public static DateTime? ProximaFecha(string? diaSemana)
    {
        if (string.IsNullOrWhiteSpace(diaSemana))
            return null;

        if (!DiasPorNombre.TryGetValue(diaSemana.Trim(), out DayOfWeek diaObjetivo))
            return null;

        var hoy = DateTime.Today;
        int diferenciaDias = ((int)diaObjetivo - (int)hoy.DayOfWeek + 7) % 7;
        return hoy.AddDays(diferenciaDias);
    }

    // Texto listo para mostrar, ej. "Lunes 08/12/2026".
    public static string TextoConFecha(string? diaSemana)
    {
        var fecha = ProximaFecha(diaSemana);
        return fecha is null
            ? diaSemana ?? string.Empty
            : $"{diaSemana} {fecha:dd/MM/yyyy}";
    }
}
