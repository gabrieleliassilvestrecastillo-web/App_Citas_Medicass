using App_Citas_Medicas.ViewModels;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.Views;

public partial class Especialidades : ContentPage
{
    public Especialidades()
    {
        InitializeComponent();
        BindingContext = new EspecialidadesFormViewModel(new EspecialidadesServices());
    }
}