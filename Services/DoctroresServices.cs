using SQLite;
using App_Citas_Medicas.Data;

// Nota: el archivo tiene un typo en el nombre ("DoctroresServices.cs"), pero la clase está bien escrita.
namespace App_Citas_Medicas.Services;
public class DoctoresServices
{
    private static async Task<SQLiteAsyncConnection> ObtenerConexionAsync()
    {
        await DatabaseService.InicializarAsync();
        return DatabaseService.Connection;
    }
    public async Task<List<DoctoresLista>> GetDoctoresAsync()
    {
        var db = await ObtenerConexionAsync();
        return await db.Table<DoctoresLista>().ToListAsync();
    }

    public async Task<DoctoresLista?> GetDoctorPorIdAsync(int id)
    {
        if (id <= 0)
            return null;

        var db = await ObtenerConexionAsync();
        return await db.Table<DoctoresLista>()
                       .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<int> AddDoctorAsync(DoctoresLista doctor)
    {
        ArgumentNullException.ThrowIfNull(doctor);

        var db = await ObtenerConexionAsync();
        return await db.InsertAsync(doctor);
    }

    public async Task<int> RemoveDoctorAsync(DoctoresLista doctor)
    {
        ArgumentNullException.ThrowIfNull(doctor);

        var db = await ObtenerConexionAsync();
        return await db.DeleteAsync(doctor);
    }

    public async Task<bool> UpdateDoctorAsync(DoctoresLista doctorActualizado)
    {
        if (doctorActualizado is null || doctorActualizado.Id <= 0)
            return false;

        var db = await ObtenerConexionAsync();
        int filasAfectadas = await db.UpdateAsync(doctorActualizado);
        return filasAfectadas > 0;
    }
}