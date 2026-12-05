using SQLite;
using App_Citas_Medicas.Views;

namespace App_Citas_Medicas.Services;

// CRUD de especialidades (Cardiología, Pediatría, etc.) contra SQLite.
public class EspecialidadesServices
{
    private static async Task<SQLiteAsyncConnection> ObtenerConexionAsync()
    {
        await DatabaseService.InicializarAsync();
        return DatabaseService.Connection;
    }

    public async Task<List<Especialidad>> GetEspecialidadesAsync()
    {
        var db = await ObtenerConexionAsync();
        return await db.Table<Especialidad>().ToListAsync();
    }

    public async Task<int> AgregarEspecialidadAsync(Especialidad especialidad)
    {
        ArgumentNullException.ThrowIfNull(especialidad);

        var db = await ObtenerConexionAsync();
        return await db.InsertAsync(especialidad);
    }

    public async Task<int> EliminarEspecialidadAsync(Especialidad especialidad)
    {
        ArgumentNullException.ThrowIfNull(especialidad);

        var db = await ObtenerConexionAsync();
        return await db.DeleteAsync(especialidad);
    }

    public async Task<bool> ActualizarEspecialidadAsync(Especialidad especialidadActualizada)
    {
        if (especialidadActualizada is null || string.IsNullOrWhiteSpace(especialidadActualizada.Nombre))
            return false;

        var db = await ObtenerConexionAsync();
        int filasAfectadas = await db.UpdateAsync(especialidadActualizada);
        return filasAfectadas > 0;
    }
}