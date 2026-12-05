using App_Citas_Medicas.ViewModels;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.Views;

public partial class Especialidades : ContentPage
{
    private readonly EspecialidadesFormViewModel _viewModel;

    // Antes se creaba el ViewModel a mano con "new"; ahora llega por inyección porque necesita SesionService.
    public Especialidades(EspecialidadesFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await DatabaseService.InicializarAsync();
        _viewModel.ReiniciarFormulario();
        await _viewModel.CargarDatosAsync();
    }
}