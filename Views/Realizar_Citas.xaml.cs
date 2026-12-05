using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;

namespace App_Citas_Medicas.Views;

public partial class Realizar_Citas : ContentPage
{
    private readonly CitasFormViewModel _viewModel;

    public Realizar_Citas(CitasFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    // Si se llegó desde un doctor específico, el filtro de doctorId ya viene puesto por [QueryProperty].
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await DatabaseService.InicializarAsync();
        _viewModel.ReiniciarFormulario();
        await _viewModel.CargarDatosAsync();
    }
}