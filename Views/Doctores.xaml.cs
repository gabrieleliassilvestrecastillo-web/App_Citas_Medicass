using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;

namespace App_Citas_Medicas.Views;

public partial class Doctores : ContentPage
{
    private readonly DoctoresFormViewModel _viewModel;

    public Doctores(DoctoresFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Al entrar: BD lista, formulario reseteado, y recarga la lista (puede venir filtrada por especialidad).
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await DatabaseService.InicializarAsync();
        _viewModel.ReiniciarFormulario();
        await _viewModel.CargarDatosAsync();
    }

    // Al salir limpiamos el filtro de especialidad, para no arrastrar el de la última visita.
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.EspecialidadFiltro = string.Empty;
    }
}