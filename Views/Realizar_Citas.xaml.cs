using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;
namespace App_Citas_Medicas.Views;

public partial class Realizar_Citas : ContentPage
{
    public Realizar_Citas()
	{
		InitializeComponent();
		BindingContext= new CitasFormViewModel(new CitasServisces());
		
    }
}