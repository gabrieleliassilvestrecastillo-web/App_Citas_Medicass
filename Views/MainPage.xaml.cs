namespace App_Citas_Medicas.Views;

public partial class MainPage : ContentPage
{
    //Credenciales estaticas para el inicio de sesión
    private const string Usuario ="Gabriel@gmail.com";
    private const string Contrasena ="1234";
    public MainPage()
    {
        InitializeComponent();
    }
    private async void loginBtn(object sender, EventArgs e)
    {  
        if (UsuarioP.Text == Usuario && ContrasenaP.Text == Contrasena)
        {
            await Navigation.PushAsync(new Menu());
        }
        else
        {
            await DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
        }
    }
    private async void IrRegistro(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Registro());
    }

}
