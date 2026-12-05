using SQLite;
using App_Citas_Medicas.Data;

namespace App_Citas_Medicas.Services;

public class CitasServices
{
    private static async Task<SQLiteAsyncConnection> ObtenerConexionAsync()
    {
        await DatabaseService.InicializarAsync();
        return DatabaseService.Connection;
    }

    public async Task<List<CitasLista>> GetCitasAsync()
    {
        var db = await ObtenerConexionAsync();
        return await db.Table<CitasLista>().ToListAsync();
    }

    public async Task<CitasLista?> GetCitaPorIdAsync(int id)
    {
        if (id <= 0)
            return null;

        var db = await ObtenerConexionAsync();
        return await db.Table<CitasLista>()
                       .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<int> AddCitaAsync(CitasLista cita)
    {
        ArgumentNullException.ThrowIfNull(cita);

        var db = await ObtenerConexionAsync();
        return await db.InsertAsync(cita);
    }

    public async Task<int> RemoveCitaAsync(CitasLista cita)
    {
        ArgumentNullException.ThrowIfNull(cita);

        var db = await ObtenerConexionAsync();
        return await db.DeleteAsync(cita);
    }

    public async Task<bool> ActualizarCitaAsync(CitasLista citaActualizada)
    {
        if (citaActualizada is null || citaActualizada.Id <= 0)
            return false;

        var db = await ObtenerConexionAsync();
        int filasAfectadas = await db.UpdateAsync(citaActualizada);
        return filasAfectadas > 0;
    }
    // Devuelve solo las citas que están agendadas Y que pertenecen al usuario indicado.
    public async Task<List<CitasLista>> GetCitasAgendadasAsync(int usuarioId)
    {
        var db = await ObtenerConexionAsync();
        var todas = await db.Table<CitasLista>().ToListAsync();
        var agendadas = new List<CitasLista>();

        foreach (CitasLista cita in todas)
        {
            bool estaAgendada = string.Equals(cita.Estado?.Trim(), "Agendada", StringComparison.OrdinalIgnoreCase);
            bool esDelUsuario = cita.UsuarioId == usuarioId;

            if (estaAgendada && esDelUsuario)
            {
                agendadas.Add(cita);
            }
        }

        return agendadas;
    }

    // Para el administrador: todas las citas agendadas, de cualquier usuario.
    public async Task<List<CitasLista>> GetTodasCitasAgendadasAsync()
    {
        var db = await ObtenerConexionAsync();
        var todas = await db.Table<CitasLista>().ToListAsync();
        return todas
            .Where(c => string.Equals(c.Estado?.Trim(), "Agendada", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // El admin borra la cita liberando el horario, en vez de eliminar la fila 
    public async Task<bool> CancelarCitaComoAdministradorAsync(int citaId)
    {
        var cita = await GetCitaPorIdAsync(citaId);
        if (cita is null)
            return false;

        cita.Estado = "Activa";
        cita.UsuarioId = 0;
        return await ActualizarCitaAsync(cita);
    }
}