using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.ViewModels;

// Pantalla exclusiva para administradores: resumen rápido de usuarios, citas y demanda por doctor.
public partial class EstadisticasViewModel : ObservableObject
{
    private readonly UsuariosServices _usuariosServices;
    private readonly CitasServices _citasServices;
    private readonly DoctoresServices _doctoresServices;
    private readonly SesionService _sesionService;

    [ObservableProperty] private int totalUsuarios;
    [ObservableProperty] private int totalCitasAgendadas;
    [ObservableProperty] private int totalDoctores;
    [ObservableProperty] private string doctorConMasCitas = "N/A";
    [ObservableProperty] private string especialidadMasSolicitada = "N/A";

    public bool PuedeAdministrar => _sesionService.EsAdministrador;

    public EstadisticasViewModel(
        UsuariosServices usuariosServices,
        CitasServices citasServices,
        DoctoresServices doctoresServices,
        SesionService sesionService)
    {
        _usuariosServices = usuariosServices;
        _citasServices = citasServices;
        _doctoresServices = doctoresServices;
        _sesionService = sesionService;
    }

    [RelayCommand]
    public async Task CargarEstadisticasAsync()
    {
        if (!PuedeAdministrar)
            return;

        var usuarios = await _usuariosServices.GetUsuariosAsync();
        var doctores = await _doctoresServices.GetDoctoresAsync();
        var citasAgendadas = await _citasServices.GetTodasCitasAgendadasAsync();

        TotalUsuarios = usuarios.Count(u => u.Rol == RolesUsuario.Usuario);
        TotalDoctores = doctores.Count;
        TotalCitasAgendadas = citasAgendadas.Count;

        if (citasAgendadas.Count > 0)
        {
            var grupoPorDoctor = citasAgendadas
                .GroupBy(c => c.DoctorId)
                .OrderByDescending(g => g.Count())
                .First();

            var doctorTop = doctores.FirstOrDefault(d => d.Id == grupoPorDoctor.Key);
            DoctorConMasCitas = doctorTop is not null
                ? $"{doctorTop.Nombre} ({grupoPorDoctor.Count()} cita(s))"
                : "N/A";

            var grupoPorEspecialidad = citasAgendadas
                .Select(c => doctores.FirstOrDefault(d => d.Id == c.DoctorId)?.Especialidad)
                .Where(e => !string.IsNullOrWhiteSpace(e))
                .GroupBy(e => e)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            EspecialidadMasSolicitada = grupoPorEspecialidad is not null
                ? $"{grupoPorEspecialidad.Key} ({grupoPorEspecialidad.Count()} cita(s))"
                : "N/A";
        }
        else
        {
            DoctorConMasCitas = "Todavía no hay citas agendadas.";
            EspecialidadMasSolicitada = "Todavía no hay citas agendadas.";
        }
    }
}
