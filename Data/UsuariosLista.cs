using SQLite;

namespace App_Citas_Medicas.Data
{
    // Tabla de usuarios: normales y administradores viven aquí, distinguidos por Rol.
    [Table("Usuarios")]
    public class UsuariosLista
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        // [Unique] = SQLite no deja que se repita la cédula entre dos usuarios.
        [Unique]
        public string Cedula { get; set; }
        public string Telefono { get; set; }
        public string CorreoElectronico { get; set; }

        // Nota: se guarda en texto plano; para un proyecto de clase pasa, en producción habría que cifrarla.
        public string Contrasena { get; set; }

        // "Usuario" (normal) o "Administrador" (solo lo crea otro administrador).
        public string Rol { get; set; } = RolesUsuario.Usuario;
    }

    public static class RolesUsuario
    {
        public const string Usuario = "Usuario";
        public const string Administrador = "Administrador";
    }
}
