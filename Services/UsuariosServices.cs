using SQLite;
using App_Citas_Medicas.Data;

namespace App_Citas_Medicas.Services;

// Capa que habla directo con la base de datos para todo lo de usuarios (CRUD de la tabla Usuarios).
public class UsuariosServices
{
    // Se asegura de que la BD ya esté creada antes de cualquier consulta.
    private static async Task<SQLiteAsyncConnection> ObtenerConexionAsync()
    {
        await DatabaseService.InicializarAsync();
        return DatabaseService.Connection;
    }

    public async Task<List<UsuariosLista>> GetUsuariosAsync()
    {
        var db = await ObtenerConexionAsync();
        return await db.Table<UsuariosLista>().ToListAsync();
    }

    // Busca por correo sin importar mayúsculas/minúsculas ni espacios de más.
    public async Task<UsuariosLista?> GetUsuarioPorCorreoAsync(string correo)
    {
        if (string.IsNullOrWhiteSpace(correo))
            return null;

        var correoLimpio = correo.Trim().ToLowerInvariant();
        var db = await ObtenerConexionAsync();

        var usuarios = await db.Table<UsuariosLista>().ToListAsync();
        return usuarios.FirstOrDefault(u =>
            !string.IsNullOrWhiteSpace(u.CorreoElectronico) &&
            u.CorreoElectronico.Trim().ToLowerInvariant() == correoLimpio);
    }

    public async Task<int> AddUsuarioAsync(UsuariosLista usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        var db = await ObtenerConexionAsync();
        return await db.InsertAsync(usuario);
    }

    // Devuelve true solo si de verdad actualizó algo (si el Id no existía, no hace nada).
    public async Task<bool> UpdateUsuarioAsync(UsuariosLista usuarioActualizado)
    {
        if (usuarioActualizado is null || usuarioActualizado.Id <= 0)
            return false;

        var db = await ObtenerConexionAsync();
        int filasAfectadas = await db.UpdateAsync(usuarioActualizado);
        return filasAfectadas > 0;
    }

    public async Task<int> RemoveUsuarioAsync(UsuariosLista usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        var db = await ObtenerConexionAsync();
        return await db.DeleteAsync(usuario);
    }
}