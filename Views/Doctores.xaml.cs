using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;

namespace App_Citas_Medicas.Views;

public partial class Doctores : ContentPage
{
	public Doctores()
	{
		InitializeComponent();
		BindingContext = new DoctoresFormViewModel(new DoctroresServices());
    }
}