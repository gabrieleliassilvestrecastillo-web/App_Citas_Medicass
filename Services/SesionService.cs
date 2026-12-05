using App_Citas_Medicas.Data;

namespace App_Citas_Medicas.Services;

// Guarda quién inició sesión y su rol; es Singleton, así que dura mientras la app esté abierta.
public class SesionService
{
    public int UsuarioActualId { get; private set; }
    public string? UsuarioActualNombre { get; private set; }
    public string RolActual { get; private set; } = string.Empty;

    public bool HaySesionActiva => UsuarioActualId > 0;
    public bool EsAdministrador => string.Equals(RolActual, RolesUsuario.Administrador, StringComparison.OrdinalIgnoreCase);

    public void IniciarSesion(int usuarioId, string? nombre, string? rol)
    {
        UsuarioActualId = usuarioId;
        UsuarioActualNombre = nombre;
        RolActual = rol ?? RolesUsuario.Usuario;
    }

    public void CerrarSesion()
    {
        UsuarioActualId = 0;
        UsuarioActualNombre = null;
        RolActual = string.Empty;
    }
}
