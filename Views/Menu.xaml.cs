using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.Views;

public partial class Menu : ContentPage
{
    private readonly SesionService _sesionService;

    public Menu(SesionService sesionService)
    {
        InitializeComponent();
        _sesionService = sesionService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Solo un administrador ve las opciones de admin y el separador que las agrupa.
        bool esAdministrador = _sesionService.EsAdministrador;
        SeparadorAdmin.IsVisible = esAdministrador;
        EtiquetaAdmin.IsVisible = esAdministrador;
        TarjetaCrearAdmin.IsVisible = esAdministrador;
        TarjetaEstadisticas.IsVisible = esAdministrador;
    }

    private async void VerEspecialidades(object? sender, TappedEventArgs e)
    {
        // Se navega por la ruta del Shell para que la página se resuelva por inyección de dependencias.
        await Shell.Current.GoToAsync("//EspecialidadesPage");
    }

    private async void VerMisCitas(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(Mis_Citas));
    }

    private async void VerCrearAdministrador(object? sender, TappedEventArgs e)
    {
        if (!_sesionService.EsAdministrador)
        {
            await DisplayAlert("Sin permiso", "Solo un administrador puede crear otras cuentas de administrador.", "OK");
            return;
        }

        await Shell.Current.GoToAsync(nameof(CrearAdministrador));
    }

    private async void VerEstadisticas(object? sender, TappedEventArgs e)
    {
        if (!_sesionService.EsAdministrador)
        {
            await DisplayAlert("Sin permiso", "Solo un administrador puede ver las estadísticas.", "OK");
            return;
        }

        await Shell.Current.GoToAsync(nameof(Estadisticas));
    }
}