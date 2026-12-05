using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;
using App_Citas_Medicas.Views;

namespace App_Citas_Medicas.ViewModels;

// ViewModel de Login: compara usuario/contraseña contra la tabla Usuarios y abre sesión si coincide.
public partial class LoginFormViewModel : ObservableObject
{
    private readonly UsuariosServices _usuariosServices;
    private readonly SesionService _sesionService;

    // Login de prueba que ya traía el proyecto, con rol Administrador para probar todas las pantallas.
    private const string UsuarioPrueba = "yo";
    private const string ContrasenaPrueba = "1234";

    [ObservableProperty] private string usuario = string.Empty;

    [ObservableProperty] private string contrasena = string.Empty;

    public LoginFormViewModel(UsuariosServices usuariosServices, SesionService sesionService)
    {
        _usuariosServices = usuariosServices;
        _sesionService = sesionService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        string entradaUsuario = Usuario.Trim();
        string entradaContrasena = Contrasena;

        if (string.IsNullOrWhiteSpace(entradaUsuario) || string.IsNullOrWhiteSpace(entradaContrasena))
        {
            await MostrarAlertaAsync("Aviso", "Ingresa tu correo o usuario y contraseña.");
            return;
        }

        bool loginValido = false;

        if (entradaUsuario == UsuarioPrueba && entradaContrasena == ContrasenaPrueba)
        {
            loginValido = true;
            // No corresponde a ningún usuario real, por eso no tendrá citas propias.
            _sesionService.IniciarSesion(0, "Usuario de prueba", RolesUsuario.Administrador);
        }
        else
        {
            // Se puede entrar con correo o con nombre, sin importar mayúsculas.
            var usuarios = await _usuariosServices.GetUsuariosAsync();
            foreach (UsuariosLista item in usuarios)
            {
                bool coincideCorreo = string.Equals(item.CorreoElectronico?.Trim(), entradaUsuario, StringComparison.OrdinalIgnoreCase);
                bool coincideNombre = string.Equals(item.Nombre?.Trim(), entradaUsuario, StringComparison.OrdinalIgnoreCase);

                if ((coincideCorreo || coincideNombre) && item.Contrasena == entradaContrasena)
                {
                    loginValido = true;
                    // Acá se le pasa el rol real al SesionService para toda la app.
                    _sesionService.IniciarSesion(item.Id, item.Nombre, item.Rol);
                    break;
                }
            }
        }
        if (loginValido)
        {
            Usuario = string.Empty;
            Contrasena = string.Empty;

            if (Shell.Current is not null)
            {
                await Shell.Current.GoToAsync("//MenuPage");
            }
            else if (Application.Current?.MainPage?.Navigation is { } nav)
            {
                // Plan B por si no hay Shell activo; le pasamos el SesionService a mano.
                await nav.PushAsync(new Menu(_sesionService));
            }
        }
        else
        {
            await MostrarAlertaAsync("Error", "Usuario o contraseña incorrectos");
        }
    }
    // Se llama al aparecer el login, para no dejar escrito el usuario/contraseña de quien ya salió.
    public void ReiniciarFormulario()
    {
        Usuario = string.Empty;
        Contrasena = string.Empty;
    }

    [RelayCommand]
    private async Task IrRegistroAsync()
    {
        if (Shell.Current is not null)
        {
            await Shell.Current.GoToAsync(nameof(Registro));
        }
        else if (Application.Current?.MainPage?.Navigation is { } nav)
        {
            // Mismo plan B: armamos el ViewModel a mano porque aquí no hay inyección de dependencias.
            await nav.PushAsync(new Registro(new UsuariosFormViewModel(_usuariosServices, _sesionService)));
        }
    }
    private static async Task MostrarAlertaAsync(string titulo, string mensaje)
    {
        if (Shell.Current?.CurrentPage is { } shellPage)
        {
            await shellPage.DisplayAlert(titulo, mensaje, "OK");
        }
        else if (Shell.Current is not null)
        {
            await Shell.Current.DisplayAlert(titulo, mensaje, "OK");
        }
        else if (Application.Current?.MainPage is { } mainPage)
        {
            await mainPage.DisplayAlert(titulo, mensaje, "OK");
        }
    }
}