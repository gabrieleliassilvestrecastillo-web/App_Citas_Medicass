using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;

namespace App_Citas_Medicas.Views;

public partial class Mis_Citas : ContentPage
{
    private readonly MisCitasViewModel _viewModel;

    public Mis_Citas(MisCitasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    // Lo que se ve aquí depende del rol; esa lógica vive en CargarMisCitasAsync, no aquí.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await DatabaseService.InicializarAsync();
        await _viewModel.CargarMisCitasAsync();
    }
}