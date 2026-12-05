using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.ViewModels;

// ViewModel de "Registro": registro público + administración de usuarios (ver PuedeAdministrar).
public partial class UsuariosFormViewModel : ObservableObject
{
    private static readonly Regex SoloLetras = new(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");

    [ObservableProperty] private ObservableCollection<UsuariosLista> usuariosGroupList = new();
    [ObservableProperty] private int idUsuario;
    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string apellido = string.Empty;
    [ObservableProperty] private string cedula = string.Empty;
    [ObservableProperty] private string correo = string.Empty;
    [ObservableProperty] private string telefono = string.Empty;
    [ObservableProperty] private string contrasena = string.Empty;

    // Guarda el rol del usuario en edición para no perderlo al Actualizar.
    private string _rolUsuarioSeleccionado = RolesUsuario.Usuario;

    [ObservableProperty] private string nombreError = string.Empty;
    [ObservableProperty] private string apellidoError = string.Empty;
    [ObservableProperty] private string cedulaError = string.Empty;
    [ObservableProperty] private string correoError = string.Empty;
    [ObservableProperty] private string telefonoError = string.Empty;
    [ObservableProperty] private string contrasenaError = string.Empty;

    [ObservableProperty] private bool formularioVisible;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NoEnModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoFormulario))]
    private bool enModoEdicion;

    public bool NoEnModoEdicion => !EnModoEdicion;
    public string TextoModoEdicion => EnModoEdicion ? "Modo crear" : "Modo edición";
    public string TextoFormulario => EnModoEdicion ? "Modificar Usuario" : "Agregar Usuario";

    private readonly UsuariosServices _usuariosServices;
    private readonly SesionService _sesionService;

    // true solo si quien tiene la sesión abierta es Administrador.
    public bool PuedeAdministrar => _sesionService.EsAdministrador;

    public UsuariosFormViewModel(UsuariosServices usuariosServices, SesionService sesionService)
    {
        _usuariosServices = usuariosServices;
        _sesionService = sesionService;
    }

    [RelayCommand]
    public async Task CargarDatosAsync()
    {
        var listaUsuarios = await _usuariosServices.GetUsuariosAsync();
        UsuariosGroupList = new ObservableCollection<UsuariosLista>(listaUsuarios);
    }

    [RelayCommand]
    private async Task AlternarModoEdicion()
    {
        if (!PuedeAdministrar)
        {
            if (Shell.Current?.CurrentPage is { } page)
            {
                await page.DisplayAlert("Sin permiso", "Solo un administrador puede editar o eliminar usuarios.", "OK");
            }
            return;
        }

        EnModoEdicion = !EnModoEdicion;
        if (!EnModoEdicion)
        {
            IdUsuario = 0;
            LimpiarCampos();
        }
    }

    [RelayCommand]
    private void AlternarFormulario()
    {
        FormularioVisible = !FormularioVisible;
        EnModoEdicion = false;
        LimpiarCampos();
    }

    [RelayCommand]
    private async Task SeleccionarUsuario(UsuariosLista usuario)
    {
        if (usuario == null) return;

        if (!PuedeAdministrar)
        {
            if (Shell.Current?.CurrentPage is { } page)
            {
                await page.DisplayAlert("Sin permiso", "Solo un administrador puede editar o eliminar usuarios.", "OK");
            }
            return;
        }

        IdUsuario = usuario.Id;
        Nombre = usuario.Nombre;
        Apellido = usuario.Apellido;
        Correo = usuario.CorreoElectronico;
        Cedula = usuario.Cedula;
        Telefono = usuario.Telefono;
        Contrasena = usuario.Contrasena;
        _rolUsuarioSeleccionado = usuario.Rol;

        NombreError = string.Empty;
        ApellidoError = string.Empty;
        CorreoError = string.Empty;
        CedulaError = string.Empty;
        TelefonoError = string.Empty;
        ContrasenaError = string.Empty;

        EnModoEdicion = true;
        FormularioVisible = true;
    }

    [RelayCommand]
    private async Task AgregarUsuario()
    {
        if (!Validar()) return;

        var usuario = new UsuariosLista
        {
            Nombre = Nombre.Trim(),
            Apellido = Apellido.Trim(),
            CorreoElectronico = Correo.Trim(),
            Cedula = Cedula.Trim(),
            Telefono = Telefono.Trim(),
            Contrasena = Contrasena.Trim(),
            // Este registro solo crea cuentas normales; las de Administrador se crean aparte.
            Rol = RolesUsuario.Usuario
        };

        await _usuariosServices.AddUsuarioAsync(usuario);
        await CargarDatosAsync();

        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();
        await Shell.Current.DisplayAlert("Éxito", "Usuario agregado", "OK");
    }

    [RelayCommand]
    private async Task Actualizar()
    {
        if (!PuedeAdministrar)
        {
            if (Shell.Current?.CurrentPage is { } sinPermiso)
            {
                await sinPermiso.DisplayAlert("Sin permiso", "Solo un administrador puede editar usuarios.", "OK");
            }
            return;
        }

        if (IdUsuario <= 0)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("Aviso", "Selecciona o ingresa un ID de usuario válido.", "OK");
            }
            return;
        }

        if (!Validar()) return;

        var usuarioActualizado = new UsuariosLista
        {
            Id = IdUsuario,
            Nombre = Nombre.Trim(),
            Apellido = Apellido.Trim(),
            CorreoElectronico = Correo.Trim(),
            Cedula = Cedula.Trim(),
            Telefono = Telefono.Trim(),
            Contrasena = Contrasena.Trim(),
            // Se conserva el rol que ya tenía; esta pantalla no lo cambia.
            Rol = _rolUsuarioSeleccionado
        };

        bool actualizado = await _usuariosServices.UpdateUsuarioAsync(usuarioActualizado);
        if (!actualizado)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("No encontrado", $"No existe un usuario con el ID {IdUsuario}.", "OK");
            }
            return;
        }

        await CargarDatosAsync();
        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.DisplayAlert("Éxito", "Usuario actualizado correctamente.", "OK");
        }
    }

    [RelayCommand]
    private async Task EliminarUsuario(UsuariosLista usuario)
    {
        if (!PuedeAdministrar)
        {
            if (Shell.Current?.CurrentPage is { } sinPermiso)
            {
                await sinPermiso.DisplayAlert("Sin permiso", "Solo un administrador puede eliminar usuarios.", "OK");
            }
            return;
        }

        int idObjetivo = usuario != null ? usuario.Id : IdUsuario;

        if (idObjetivo <= 0)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("Aviso", "Ingresa o selecciona un ID de usuario válido a eliminar.", "OK");
            }
            return;
        }

        UsuariosLista? existente = usuario;
        if (existente == null)
        {
            var usuariosActuales = await _usuariosServices.GetUsuariosAsync();
            foreach (UsuariosLista item in usuariosActuales)
            {
                if (item.Id == idObjetivo)
                {
                    existente = item;
                    break;
                }
            }
        }

        if (existente == null)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("No encontrado", $"No existe un usuario con el ID {idObjetivo}.", "OK");
            }
            return;
        }

        if (Shell.Current.CurrentPage != null)
        {
            bool confirmar = await Shell.Current.CurrentPage.DisplayAlert(
                "Confirmar eliminación",
                $"¿Seguro que deseas eliminar a {existente.Nombre} {existente.Apellido} (ID: {existente.Id})?",
                "Eliminar",
                "Cancelar");

            if (!confirmar) return;
        }

        await _usuariosServices.RemoveUsuarioAsync(existente);
        await CargarDatosAsync();

        if (IdUsuario == existente.Id)
        {
            IdUsuario = 0;
            LimpiarCampos();
        }

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.DisplayAlert("Éxito", "Usuario eliminado", "OK");
        }
    }

    private bool Validar()
    {
        ValidarNombre();
        ValidarApellido();
        ValidarTelefono();
        ValidarCorreo();
        ValidarCedula();
        ValidarContrasena();
        return new[] { NombreError, ApellidoError, TelefonoError,
            CorreoError, CedulaError, ContrasenaError }.
            All(string.IsNullOrEmpty);
    }

    private void ValidarNombre()
    {
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            NombreError = "El nombre es obligatorio.";
        }
        else if (!SoloLetras.IsMatch(Nombre))
        {
            NombreError = "El nombre solo puede contener letras.";
        }
        else
        {
            NombreError = string.Empty;
        }
    }

    private void ValidarApellido()
    {
        if (string.IsNullOrWhiteSpace(Apellido))
        {
            ApellidoError = "El apellido es obligatorio.";
        }
        else if (!SoloLetras.IsMatch(Apellido))
        {
            ApellidoError = "El apellido solo puede contener letras.";
        }
        else
        {
            ApellidoError = string.Empty;
        }
    }

    private void ValidarCorreo()
    {
        if (string.IsNullOrWhiteSpace(Correo))
        {
            CorreoError = "El correo es obligatorio.";
            return;
        }
        if (!Correo.Contains("@"))
        {
            CorreoError = "El correo debe contener @.";
            return;
        }
        foreach (UsuariosLista item in UsuariosGroupList)
        {
            if (item.Id != IdUsuario && item.CorreoElectronico?.Trim() == Correo.Trim())
            {
                CorreoError = "Este correo ya existe en la base de datos actual.";
                return;
            }
        }

        CorreoError = string.Empty;
    }

    private void ValidarTelefono()
    {
        if (string.IsNullOrWhiteSpace(Telefono))
        {
            TelefonoError = "El teléfono es obligatorio.";
        }
        else
        {
            TelefonoError = string.Empty;
        }
    }

    private void ValidarCedula()
    {
        if (string.IsNullOrWhiteSpace(Cedula))
        {
            CedulaError = "La cédula es obligatoria.";
            return;
        }

        foreach (UsuariosLista item in UsuariosGroupList)
        {
            if (item.Id != IdUsuario && item.Cedula?.Trim() == Cedula.Trim())
            {
                CedulaError = "Esta ya existe, porfavor ingrese otra.";
                return;
            }
        }

        CedulaError = string.Empty;
    }

    private void ValidarContrasena()
    {
        if (string.IsNullOrWhiteSpace(Contrasena))
        {
            ContrasenaError = "La contraseña es obligatoria.";
        }
        else
        {
            ContrasenaError = string.Empty;
        }
    }

    // Se llama al entrar a la pantalla y al cerrar sesión, para no dejar restos de una edición anterior.
    public void ReiniciarFormulario()
    {
        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();
    }

    private void LimpiarCampos()
    {
        IdUsuario = 0;
        Nombre = string.Empty;
        Apellido = string.Empty;
        Correo = string.Empty;
        Telefono = string.Empty;
        Contrasena = string.Empty;
        Cedula = string.Empty;

        NombreError = string.Empty;
        ApellidoError = string.Empty;
        CorreoError = string.Empty;
        TelefonoError = string.Empty;
        ContrasenaError = string.Empty;
        CedulaError = string.Empty;
        _rolUsuarioSeleccionado = RolesUsuario.Usuario;
    }
}