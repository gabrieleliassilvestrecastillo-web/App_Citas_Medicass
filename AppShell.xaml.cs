using App_Citas_Medicas.Services;

namespace App_Citas_Medicas
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }
        // Se dispara desde "Cerrar Sesión" del flyout; como AppShell no tiene constructor, pedimos el servicio al contenedor DI directo.
        public async void CerrarSesion(object sender, EventArgs e)
        {
            if (Handler?.MauiContext?.Services.GetService(typeof(SesionService)) is SesionService sesionService)
            {
                sesionService.CerrarSesion();
            }

            // Ojo: esto NO cierra la app, solo vuelve al login (así lo pidió Estalin).
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}
