using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;

namespace App_Citas_Medicas.Views;

public partial class Estadisticas : ContentPage
{
    private readonly EstadisticasViewModel _viewModel;
    private readonly SesionService _sesionService;

    public Estadisticas(EstadisticasViewModel viewModel, SesionService sesionService)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _sesionService = sesionService;
    }

    // Chequeo de seguridad por si llegaran aquí sin pasar por el Menú.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_sesionService.EsAdministrador)
        {
            await DisplayAlert("Sin permiso", "Solo un administrador puede ver las estadísticas.", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        await DatabaseService.InicializarAsync();
        await _viewModel.CargarEstadisticasAsync();
    }
}
