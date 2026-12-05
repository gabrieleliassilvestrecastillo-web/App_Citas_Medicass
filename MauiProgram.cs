using Microsoft.Extensions.Logging;
using App_Citas_Medicas.Services;
using App_Citas_Medicas.ViewModels;
using App_Citas_Medicas.Views;

namespace App_Citas_Medicas;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Servicios: todos Singleton, porque deben ser los mismos sin importar la pantalla.
        builder.Services.AddSingleton<CitasServices>();
        builder.Services.AddSingleton<DoctoresServices>();
        builder.Services.AddSingleton<EspecialidadesServices>();
        builder.Services.AddSingleton<UsuariosServices>();
        builder.Services.AddSingleton<SesionService>();

        // ViewModels: Transient, para que cada pantalla arranque con uno "limpio".
        builder.Services.AddTransient<CitasFormViewModel>();
        builder.Services.AddTransient<DoctoresFormViewModel>();
        builder.Services.AddTransient<EspecialidadesFormViewModel>();
        builder.Services.AddTransient<UsuariosFormViewModel>();
        builder.Services.AddTransient<LoginFormViewModel>();
        builder.Services.AddTransient<MisCitasViewModel>();
        builder.Services.AddTransient<CrearAdministradorViewModel>();
        builder.Services.AddTransient<EstadisticasViewModel>();

        // Vistas: si una no se registra aquí, el Shell no le puede inyectar su constructor.
        builder.Services.AddTransient<Realizar_Citas>();
        builder.Services.AddTransient<Doctores>();
        builder.Services.AddTransient<Especialidades>();
        builder.Services.AddTransient<Registro>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<Mis_Citas>();
        builder.Services.AddTransient<Menu>();
        builder.Services.AddTransient<CrearAdministrador>();
        builder.Services.AddTransient<Estadisticas>();
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}