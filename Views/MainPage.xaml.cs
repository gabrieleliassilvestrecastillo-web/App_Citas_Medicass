using App_Citas_Medicas.ViewModels;

namespace App_Citas_Medicas.Views;

// Esta es en realidad la pantalla de Login (el nombre "MainPage" se quedó del template de MAUI).
public partial class MainPage : ContentPage
{
    private readonly LoginFormViewModel _viewModel;

    // El ViewModel llega por inyección de dependencias, no lo creamos con "new".
    public MainPage(LoginFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    // Limpia usuario/contraseña cada vez que se vuelve aquí (ej. tras Cerrar Sesión).
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.ReiniciarFormulario();
    }
}