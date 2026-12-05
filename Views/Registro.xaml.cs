using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;

namespace App_Citas_Medicas.Views;

// Esta pantalla es a la vez el registro público y la administración de usuarios (ver PuedeAdministrar).
public partial class Registro : ContentPage
{
    private readonly UsuariosFormViewModel _viewModel;

    public Registro(UsuariosFormViewModel viewModel)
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