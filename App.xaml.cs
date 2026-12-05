using App_Citas_Medicas.Views;

namespace App_Citas_Medicas
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Pantallas a las que se navega con GoToAsync; si falta registrar una, la navegación revienta.
            Routing.RegisterRoute(nameof(Registro), typeof(Registro));
            Routing.RegisterRoute(nameof(Mis_Citas), typeof(Mis_Citas));
            Routing.RegisterRoute(nameof(CrearAdministrador), typeof(CrearAdministrador));
            Routing.RegisterRoute(nameof(Estadisticas), typeof(Estadisticas));
        }

        // Punto de entrada de la app: la ventana arranca mostrando el AppShell.
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}