using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.ViewModels;
public partial class UsuariosFormViewModel : ObservableObject
{
    private static readonly Regex SoloLetras = new(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");

    [ObservableProperty] private ObservableCollection<UsuariosLista> usuariosGroupList = new();
    [ObservableProperty] private int idUsuario;
    [ObservableProperty] private string nombre;
    [ObservableProperty] private string apellido;
    [ObservableProperty] private string cedula;
    [ObservableProperty] private string correo;
    [ObservableProperty] private string telefono;
    [ObservableProperty] private string contrasena;

    [ObservableProperty] private string nombreError = string.Empty;
    [ObservableProperty] private string apellidoError = string.Empty;
    [ObservableProperty] private string cedulaError = string.Empty;
    [ObservableProperty] private string correoError = string.Empty;
    [ObservableProperty] private string telefonoError = string.Empty;
    [ObservableProperty] private string contrasenaError = string.Empty;

    [ObservableProperty]
    private bool formularioVisible;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NoEnModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoFormulario))]
    private bool enModoEdicion;

    public bool NoEnModoEdicion => !EnModoEdicion;
    public string TextoModoEdicion => EnModoEdicion ? "Modo crear" : "Modo edición";
    public string TextoFormulario => EnModoEdicion ? "Modificar Usuario" : "Agregar Usuario";

    private readonly UsuariosServices _usuariosServices;

    public UsuariosFormViewModel(UsuariosServices usuariosServices)
    {
        _usuariosServices = usuariosServices;
        CargarDatos();
    }

    private void CargarDatos()
    {
        var listaUsuarios = _usuariosServices.GetUsuarios();
        UsuariosGroupList = new ObservableCollection<UsuariosLista>(listaUsuarios);
    }

    [RelayCommand]
    private void AlternarModoEdicion()
    {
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
    private void SeleccionarUsuario(UsuariosLista usuario)
    {
        if (usuario == null) return;

        IdUsuario = usuario.Id;
        Nombre = usuario.Nombre;
        Apellido = usuario.Apellido;
        Correo = usuario.CorreoElectronico;
        Cedula = usuario.Cedula;
        Telefono = usuario.Telefono;
        Contrasena = usuario.Contrasena;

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
            Contrasena = Contrasena.Trim()
        };
        _usuariosServices.AddUsuario(usuario);
        CargarDatos();

        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();
        await Shell.Current.DisplayAlert("Éxito", "Usuario agregado", "OK");
    }

    [RelayCommand]
    private async Task Actualizar()
    {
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
            Contrasena = Contrasena.Trim()
        };

        bool actualizado = _usuariosServices.ActualizarUsuario(usuarioActualizado);
        if (!actualizado)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("No encontrado", $"No existe un usuario con el ID {IdUsuario}.", "OK");
            }
            return;
        }

        CargarDatos();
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
        int idObjetivo = 0;
        if (usuario != null)
        {
            idObjetivo = usuario.Id;
        }
        else
        {
            idObjetivo = IdUsuario;
        }

        if (idObjetivo <= 0)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("Aviso", "Ingresa o selecciona un ID de usuario válido a eliminar.", "OK");
            }
            return;
        }

        UsuariosLista existente = usuario;
        if (existente == null)
        {
            foreach (UsuariosLista item in _usuariosServices.GetUsuarios())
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

        _usuariosServices.RemoveUsuario(existente);
        CargarDatos();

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
        }
        else
        {
            CorreoError = string.Empty;
        }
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
        }
        else
        {
            CedulaError = string.Empty;
        }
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
    }
}