using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.ViewModels;

// Ojo con el nombre: el archivo se llama "MisCitasFormViewModel.cs" pero la clase es "MisCitasViewModel".
public partial class MisCitasViewModel : ObservableObject
{
    private readonly CitasServices _citasServices;
    private readonly SesionService _sesionService;
    private readonly UsuariosServices _usuariosServices;
    private readonly DoctoresServices _doctoresServices;

    [ObservableProperty]
    private ObservableCollection<CitasLista> misCitasList = new();

    // true si es Administrador: en ese caso ve las citas de TODOS los usuarios y puede eliminarlas.
    public bool PuedeAdministrar => _sesionService.EsAdministrador;

    public MisCitasViewModel(
        CitasServices citasServices,
        SesionService sesionService,
        UsuariosServices usuariosServices,
        DoctoresServices doctoresServices)
    {
        _citasServices = citasServices;
        _sesionService = sesionService;
        _usuariosServices = usuariosServices;
        _doctoresServices = doctoresServices;
    }

    [RelayCommand]
    public async Task CargarMisCitasAsync()
    {
        // Si por alguna razón no hay sesión activa, mostramos la lista vacía en vez de reventar.
        if (!_sesionService.HaySesionActiva)
        {
            MisCitasList = new ObservableCollection<CitasLista>();
            return;
        }

        // Camino del administrador: trae TODAS las citas y les "pega" el nombre del dueño y del doctor.
        if (_sesionService.EsAdministrador)
        {
            var todasAgendadas = await _citasServices.GetTodasCitasAgendadasAsync();

            var usuarios = await _usuariosServices.GetUsuariosAsync();
            var doctores = await _doctoresServices.GetDoctoresAsync();

            foreach (CitasLista cita in todasAgendadas)
            {
                var usuarioDueno = usuarios.FirstOrDefault(u => u.Id == cita.UsuarioId);
                cita.UsuarioNombre = usuarioDueno is not null
                    ? $"{usuarioDueno.Nombre} {usuarioDueno.Apellido}"
                    : $"Usuario #{cita.UsuarioId}";

                var doctor = doctores.FirstOrDefault(d => d.Id == cita.DoctorId);
                cita.DoctorNombre = doctor?.Nombre ?? "Sin doctor asignado";
            }

            MisCitasList = new ObservableCollection<CitasLista>(todasAgendadas);
            return;
        }

        // Camino del usuario normal: solo sus propias citas agendadas.
        var agendadas = await _citasServices.GetCitasAgendadasAsync(_sesionService.UsuarioActualId);

        var doctoresDisponibles = await _doctoresServices.GetDoctoresAsync();
        foreach (CitasLista cita in agendadas)
        {
            var doctor = doctoresDisponibles.FirstOrDefault(d => d.Id == cita.DoctorId);
            cita.DoctorNombre = doctor?.Nombre ?? "Sin doctor asignado";
        }

        MisCitasList = new ObservableCollection<CitasLista>(agendadas);
    }

    // No borra la fila, "libera" el horario (ver CancelarCitaComoAdministradorAsync en CitasServices).
    [RelayCommand]
    private async Task EliminarCita(CitasLista cita)
    {
        if (cita is null) return;

        if (!PuedeAdministrar)
        {
            if (Shell.Current?.CurrentPage is { } sinPermiso)
            {
                await sinPermiso.DisplayAlert("Sin permiso", "Solo un administrador puede eliminar citas de otros usuarios.", "OK");
            }
            return;
        }

        bool confirmar = await Shell.Current.CurrentPage.DisplayAlert(
            "Confirmar",
            $"¿Eliminar la cita de {cita.UsuarioNombre} el {cita.Dia} ({cita.Hora})?",
            "Sí", "No");

        if (!confirmar) return;

        await _citasServices.CancelarCitaComoAdministradorAsync(cita.Id);
        await CargarMisCitasAsync();
    }

    // Arma un resumen de la cita y abre el menú nativo para compartirlo (WhatsApp, correo, etc.).
    [RelayCommand]
    private async Task CompartirCita(CitasLista cita)
    {
        if (cita is null) return;

        string doctor = string.IsNullOrWhiteSpace(cita.DoctorNombre) ? "Por confirmar" : cita.DoctorNombre;
        string texto =
            $"Cita médica\n" +
            $"Fecha: {cita.FechaProxima}\n" +
            $"Hora: {cita.Hora}\n" +
            $"Doctor: {doctor}\n" +
            $"Estado: {cita.Estado}";

        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Title = "Compartir cita médica",
            Text = texto
        });
    }
}