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
        LimpiarCampos();
        await Shell.Current.DisplayAlert("Éxito", "Usuario agregado", "OK");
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