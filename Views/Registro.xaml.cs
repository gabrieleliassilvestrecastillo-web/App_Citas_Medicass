using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;
namespace App_Citas_Medicas.Views;

public partial class Registro : ContentPage
{
	public Registro()
	{
		InitializeComponent();
		BindingContext = new UsuariosFormViewModel(new UsuariosServices());
    }
}