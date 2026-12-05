using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.ViewModels;

// Pantalla exclusiva para administradores: crea OTRA cuenta de Administrador (a diferencia de "Registro").
public partial class CrearAdministradorViewModel : ObservableObject
{
    private static readonly Regex SoloLetras = new(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");

    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string apellido = string.Empty;
    [ObservableProperty] private string cedula = string.Empty;
    [ObservableProperty] private string correo = string.Empty;
    [ObservableProperty] private string telefono = string.Empty;
    [ObservableProperty] private string contrasena = string.Empty;

    [ObservableProperty] private string nombreError = string.Empty;
    [ObservableProperty] private string apellidoError = string.Empty;
    [ObservableProperty] private string cedulaError = string.Empty;
    [ObservableProperty] private string correoError = string.Empty;
    [ObservableProperty] private string telefonoError = string.Empty;
    [ObservableProperty] private string contrasenaError = string.Empty;

    private readonly UsuariosServices _usuariosServices;
    private readonly SesionService _sesionService;

    public bool PuedeAdministrar => _sesionService.EsAdministrador;

    public CrearAdministradorViewModel(UsuariosServices usuariosServices, SesionService sesionService)
    {
        _usuariosServices = usuariosServices;
        _sesionService = sesionService;
    }

    [RelayCommand]
    private async Task CrearAdministrador()
    {
        if (!PuedeAdministrar)
        {
            if (Shell.Current?.CurrentPage is { } sinPermiso)
            {
                await sinPermiso.DisplayAlert("Sin permiso", "Solo un administrador puede crear otras cuentas de administrador.", "OK");
            }
            return;
        }

        if (!Validar()) return;

        var usuarios = await _usuariosServices.GetUsuariosAsync();
        foreach (UsuariosLista item in usuarios)
        {
            if (string.Equals(item.CorreoElectronico?.Trim(), Correo.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                CorreoError = "Este correo ya existe en la base de datos actual.";
                return;
            }
            if (item.Cedula?.Trim() == Cedula.Trim())
            {
                CedulaError = "Esta cédula ya existe, porfavor ingrese otra.";
                return;
            }
        }

        var administrador = new UsuariosLista
        {
            Nombre = Nombre.Trim(),
            Apellido = Apellido.Trim(),
            CorreoElectronico = Correo.Trim(),
            Cedula = Cedula.Trim(),
            Telefono = Telefono.Trim(),
            Contrasena = Contrasena.Trim(),
            Rol = RolesUsuario.Administrador
        };

        await _usuariosServices.AddUsuarioAsync(administrador);
        LimpiarCampos();

        if (Shell.Current?.CurrentPage is { } page)
        {
            await page.DisplayAlert("Éxito", $"Se creó la cuenta de administrador para {administrador.Nombre}.", "OK");
        }
    }

    private bool Validar()
    {
        NombreError = string.IsNullOrWhiteSpace(Nombre) ? "El nombre es obligatorio."
            : !SoloLetras.IsMatch(Nombre) ? "El nombre solo puede contener letras." : string.Empty;

        ApellidoError = string.IsNullOrWhiteSpace(Apellido) ? "El apellido es obligatorio."
            : !SoloLetras.IsMatch(Apellido) ? "El apellido solo puede contener letras." : string.Empty;

        TelefonoError = string.IsNullOrWhiteSpace(Telefono) ? "El teléfono es obligatorio." : string.Empty;

        CedulaError = string.IsNullOrWhiteSpace(Cedula) ? "La cédula es obligatoria." : string.Empty;

        if (string.IsNullOrWhiteSpace(Correo))
        {
            CorreoError = "El correo es obligatorio.";
        }
        else if (!Correo.Contains('@'))
        {
            CorreoError = "El correo debe contener @.";
        }
        else
        {
            CorreoError = string.Empty;
        }

        ContrasenaError = string.IsNullOrWhiteSpace(Contrasena) ? "La contraseña es obligatoria." : string.Empty;

        return new[] { NombreError, ApellidoError, CedulaError, CorreoError, TelefonoError, ContrasenaError }
            .All(string.IsNullOrEmpty);
    }

    public void LimpiarCampos()
    {
        Nombre = string.Empty;
        Apellido = string.Empty;
        Cedula = string.Empty;
        Correo = string.Empty;
        Telefono = string.Empty;
        Contrasena = string.Empty;

        NombreError = string.Empty;
        ApellidoError = string.Empty;
        CedulaError = string.Empty;
        CorreoError = string.Empty;
        TelefonoError = string.Empty;
        ContrasenaError = string.Empty;
    }
}
