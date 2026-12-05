using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;

namespace App_Citas_Medicas.Views;

public partial class CrearAdministrador : ContentPage
{
    private readonly CrearAdministradorViewModel _viewModel;
    private readonly SesionService _sesionService;

    public CrearAdministrador(CrearAdministradorViewModel viewModel, SesionService sesionService)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _sesionService = sesionService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Chequeo de seguridad por si llegaran aquí sin pasar por el Menú.
        if (!_sesionService.EsAdministrador)
        {
            await DisplayAlert("Sin permiso", "Solo un administrador puede acceder a esta pantalla.", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        _viewModel.LimpiarCampos();
    }
}
