using SQLite;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Views;

namespace App_Citas_Medicas.Services;

// Clase estática a propósito: guarda UNA sola conexión a SQLite para toda la app.
public class DatabaseService
{
    private static SQLiteAsyncConnection? _connection;
    private static bool _inicializado;

    public static SQLiteAsyncConnection Connection => _connection
        ?? throw new InvalidOperationException("Llama a DatabaseService.InicializarAsync antes de usar la base de datos.");

    public static async Task InicializarAsync()
    {
        // Si ya se inicializó antes (otra pantalla ya la llamó), no hacemos nada más.
        if (_inicializado && _connection is not null)
            return;

        var ruta = Path.Combine(FileSystem.AppDataDirectory, "citas_medicas.db3");
        _connection = new SQLiteAsyncConnection(ruta);

        await _connection.CreateTableAsync<UsuariosLista>();
        await _connection.CreateTableAsync<CitasLista>();
        await _connection.CreateTableAsync<Especialidad>();
        await _connection.CreateTableAsync<DoctoresLista>();

        await SembrarDatosBaseAsync(_connection);

        _inicializado = true;
    }

    // Datos de ejemplo con los que arranca la app; solo corre si las tablas están vacías.
    private static async Task SembrarDatosBaseAsync(SQLiteAsyncConnection db)
    {
        if (await db.Table<UsuariosLista>().CountAsync() == 0)
        {
            await db.InsertAllAsync(new[]
            {
                // Administrador inicial, desde el cual se crean los demás administradores.
                new UsuariosLista
                {
                    Nombre = "admin",
                    Apellido = "Principal",
                    Cedula = "000-0000000-0",
                    CorreoElectronico = "admin@citasmedicas.com",
                    Telefono = "8090000000",
                    Contrasena = "admin",
                    Rol = RolesUsuario.Administrador
                },
                new UsuariosLista
                {
                    Nombre = "Carlos",
                    Apellido = "Perez",
                    Cedula = "026-9323821-8",
                    CorreoElectronico = "carlosPerez@gmail.com",
                    Telefono = "8095550142",
                    Contrasena = "asjkfhj",
                    Rol = RolesUsuario.Usuario
                },
                new UsuariosLista
                {
                    Nombre = "María",
                    Apellido = "De la Roza",
                    Cedula = "028-2715824-0",
                    CorreoElectronico = "mariaDelaRoza213@gmail.com",
                    Telefono = "8297281486",
                    Contrasena = "asdjkhf",
                    Rol = RolesUsuario.Usuario
                }
            });
        }

        // Los doctores se siembran antes que las citas para asociar cada cita a un DoctorId real.
        if (await db.Table<DoctoresLista>().CountAsync() == 0)
        {
            var doctores = new[]
            {
                new DoctoresLista
                {
                    Nombre = "Juan Pérez",
                    RutaImagen = "logo.png",
                    Especialidad = "Cardiología",
                    DiasConsultas = "Lunes, Miércoles, Viernes",
                    Horario = "09:00 AM - 12:00 PM"
                },
                new DoctoresLista
                {
                    Nombre = "Ana Gómez",
                    RutaImagen = "logo.png",
                    Especialidad = "Dermatología",
                    DiasConsultas = "Martes, Jueves",
                    Horario = "01:00 PM - 04:00 PM"
                }
            };

            await db.InsertAllAsync(doctores);

            if (await db.Table<CitasLista>().CountAsync() == 0)
            {
                await db.InsertAllAsync(new[]
                {
                    new CitasLista
                    {
                        Dia = "Lunes",
                        Hora = "09:00 AM : 12:00 PM",
                        Estado = "Activa",
                        DoctorId = doctores[0].Id
                    },
                    new CitasLista
                    {
                        Dia = "Miércoles",
                        Hora = "11:30 AM : 4:00 PM",
                        Estado = "Activa",
                        DoctorId = doctores[1].Id
                    }
                });
            }
        }

        if (await db.Table<Especialidad>().CountAsync() == 0)
        {
            await db.InsertAllAsync(new[]
            {
                new Especialidad
                {
                    Nombre = "Cardiología",
                    ColorFondo = "#ff5765",
                    RutaImagen = "corazon.jpg"
                },
                new Especialidad
                {
                    Nombre = "Pediatría",
                    ColorFondo = "Blue",
                    RutaImagen = "pediatria.jpg"
                }
            });
        }
    }
}