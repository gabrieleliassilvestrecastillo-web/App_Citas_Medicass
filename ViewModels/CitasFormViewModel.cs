using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.ViewModels;

// ViewModel de "Realizar Citas": administrar horarios (solo admin) + agendar uno (cualquiera, ver AgendarCita).
[QueryProperty(nameof(DoctorIdFiltroTexto), "doctorId")]
public partial class CitasFormViewModel : ObservableObject
{
    private int _doctorIdFiltro;

    // Trae el Id del doctor por la URL cuando se llega desde "Doctores"; mientras esté activo, se autoasigna.
    public string DoctorIdFiltroTexto
    {
        set
        {
            if (int.TryParse(Uri.UnescapeDataString(value ?? string.Empty), out int id) && id > 0)
            {
                _doctorIdFiltro = id;
                PickerDoctorHabilitado = false;
            }
            else
            {
                _doctorIdFiltro = 0;
                PickerDoctorHabilitado = true;
            }

            _ = CargarDatosAsync();
        }
    }

    [ObservableProperty] private bool pickerDoctorHabilitado = true;

    [ObservableProperty] private ObservableCollection<CitasGroup> citasGroupList = new();
    [ObservableProperty] private int idCita;
    [ObservableProperty] private string dia;
    [ObservableProperty] private string hora;
    [ObservableProperty] private string estado;

    [ObservableProperty] private ObservableCollection<DoctoresLista> doctoresDisponibles = new();
    [ObservableProperty] private DoctoresLista? doctorSeleccionado;

    [ObservableProperty] private string diaError = string.Empty;
    [ObservableProperty] private string horaError = string.Empty;
    [ObservableProperty] private string estadoError = string.Empty;
    [ObservableProperty] private string doctorError = string.Empty;

    [ObservableProperty] private bool formularioVisible;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NoEnModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoFormulario))]
    private bool enModoEdicion;

    public bool NoEnModoEdicion => !EnModoEdicion;
    public string TextoModoEdicion => EnModoEdicion ? "Modo crear" : "Modo edición";
    public string TextoFormulario => EnModoEdicion ? "Modificar Cita" : "Agregar Cita";

    private readonly CitasServices _citasServices;
    private readonly SesionService _sesionService;
    private readonly DoctoresServices _doctoresServices;

    public CitasFormViewModel(CitasServices citasServices, SesionService sesionService, DoctoresServices doctoresServices)
    {
        _citasServices = citasServices;
        _sesionService = sesionService;
        _doctoresServices = doctoresServices;
    }

    // Solo un administrador puede crear, modificar o eliminar horarios (cualquiera puede agendar).
    public bool PuedeAdministrar => _sesionService.EsAdministrador;

    private async Task<bool> VerificarPermisoAsync()
    {
        if (PuedeAdministrar) return true;

        if (Shell.Current?.CurrentPage is { } page)
        {
            await page.DisplayAlert("Sin permiso", "Solo un administrador puede crear, modificar o eliminar horarios.", "OK");
        }
        return false;
    }

    [RelayCommand]
    public async Task CargarDatosAsync()
    {
        var doctores = await _doctoresServices.GetDoctoresAsync();
        DoctoresDisponibles = new ObservableCollection<DoctoresLista>(doctores);

        var listaCitas = await _citasServices.GetCitasAsync();

        if (_doctorIdFiltro > 0)
        {
            listaCitas = listaCitas.Where(c => c.DoctorId == _doctorIdFiltro).ToList();
            DoctorSeleccionado = doctores.FirstOrDefault(d => d.Id == _doctorIdFiltro);
        }

        foreach (CitasLista cita in listaCitas)
        {
            cita.DoctorNombre = doctores.FirstOrDefault(d => d.Id == cita.DoctorId)?.Nombre ?? "Sin asignar";
        }

        CitasGroupList = new ObservableCollection<CitasGroup>
        {
            new CitasGroup("Citas", listaCitas)
        };
    }

    [RelayCommand]
    private async Task AlternarModoEdicion()
    {
        if (!await VerificarPermisoAsync()) return;

        EnModoEdicion = !EnModoEdicion;
        if (!EnModoEdicion)
        {
            IdCita = 0;
            LimpiarCampos();
        }
    }

    [RelayCommand]
    private async Task AlternarFormulario()
    {
        if (!await VerificarPermisoAsync()) return;

        FormularioVisible = !FormularioVisible;
        EnModoEdicion = false;
        LimpiarCampos();
    }

    [RelayCommand]
    private async Task SeleccionarCita(CitasLista? cita)
    {
        if (cita == null) return;
        if (!await VerificarPermisoAsync()) return;

        IdCita = cita.Id;
        Dia = cita.Dia;
        Hora = cita.Hora;
        Estado = cita.Estado;
        DoctorSeleccionado = DoctoresDisponibles.FirstOrDefault(d => d.Id == cita.DoctorId);

        DiaError = string.Empty;
        HoraError = string.Empty;
        EstadoError = string.Empty;
        DoctorError = string.Empty;

        EnModoEdicion = true;
        FormularioVisible = true;
    }

    [RelayCommand]
    private async Task AgregarCita()
    {
        if (!await VerificarPermisoAsync()) return;
        if (!Validar()) return;

        var cita = new CitasLista
        {
            Dia = Dia.Trim(),
            Hora = Hora.Trim(),
            Estado = Estado.Trim(),
            DoctorId = DoctorSeleccionado!.Id
        };

        await _citasServices.AddCitaAsync(cita);
        await CargarDatosAsync();

        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();
        await Shell.Current.DisplayAlert("Éxito", "Cita agregada", "OK");
    }
 // "Reserva" un horario; a propósito NO se gatea con VerificarPermisoAsync, cualquiera puede agendar.
 [RelayCommand]
    private async Task AgendarCita(CitasLista cita)
    {
        if (cita == null) return;

        if (!_sesionService.HaySesionActiva)
        {
            if (Shell.Current?.CurrentPage is { } sinSesion)
            {
                await sinSesion.DisplayAlert("Aviso", "Debes iniciar sesión con un usuario registrado para agendar una cita.", "OK");
            }
            return;
        }

        // Si el horario YA está agendado por otro usuario, no lo dejamos pisarlo.
        if (string.Equals(cita.Estado?.Trim(), "Agendada", StringComparison.OrdinalIgnoreCase) && cita.UsuarioId != _sesionService.UsuarioActualId)
        {
            if (Shell.Current?.CurrentPage is { } ocupada)
            {
                await ocupada.DisplayAlert("No disponible", "Ese horario ya fue agendado por otro usuario.", "OK");
            }
            return;
        }

        cita.Estado = "Agendada";
        cita.UsuarioId = _sesionService.UsuarioActualId;
        bool actualizado = await _citasServices.ActualizarCitaAsync(cita);

        if (!actualizado)
        {
            await _citasServices.AddCitaAsync(cita);
        }

        await CargarDatosAsync();

        if (Shell.Current?.CurrentPage is { } page)
        {
            await page.DisplayAlert("Cita agendada", $"Cita del {cita.Dia} a las {cita.Hora} agregada a Mis Citas.", "OK");
        }
    }

    [RelayCommand]
    private async Task Actualizar()
    {
        if (!await VerificarPermisoAsync()) return;

        if (IdCita <= 0)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("Aviso", "Selecciona o ingresa un ID de cita válido.", "OK");
            }
            return;
        }

        if (!Validar()) return;

        var citaActualizada = new CitasLista
        {
            Id = IdCita,
            Dia = Dia.Trim(),
            Hora = Hora.Trim(),
            Estado = Estado.Trim(),
            DoctorId = DoctorSeleccionado!.Id
        };

        bool actualizada = await _citasServices.ActualizarCitaAsync(citaActualizada);
        if (!actualizada)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("No encontrada", $"No existe una cita con el ID {IdCita}.", "OK");
            }
            return;
        }

        await CargarDatosAsync();
        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.DisplayAlert("Éxito", "Cita actualizada correctamente.", "OK");
        }
    }

    [RelayCommand]
    private async Task EliminarCita(CitasLista? cita)
    {
        if (!await VerificarPermisoAsync()) return;

        int idObjetivo = cita != null ? cita.Id : IdCita;

        if (idObjetivo <= 0)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("Aviso", "Ingresa o selecciona un ID de cita válido a eliminar.", "OK");
            }
            return;
        }

        CitasLista? existente = cita;
        if (existente == null)
        {
            var citasActuales = await _citasServices.GetCitasAsync();
            foreach (CitasLista item in citasActuales)
            {
                if (item.Id == idObjetivo)
                {
                    existente = item;
                    break;
                }
            }
        }

        if (existente == null)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("No encontrada", $"No existe una cita con el ID {idObjetivo}.", "OK");
            }
            return;
        }

        if (Shell.Current.CurrentPage != null)
        {
            bool confirmar = await Shell.Current.CurrentPage.DisplayAlert(
                "Confirmar eliminación",
                $"¿Seguro que deseas eliminar la cita del {existente.Dia} a las {existente.Hora} (ID: {existente.Id})?",
                "Eliminar",
                "Cancelar");

            if (!confirmar) return;
        }

        await _citasServices.RemoveCitaAsync(existente);
        await CargarDatosAsync();

        if (IdCita == existente.Id)
        {
            IdCita = 0;
            LimpiarCampos();
        }

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.DisplayAlert("Éxito", "Cita eliminada", "OK");
        }
    }

    private void validar()
    {
        DiaError = string.IsNullOrWhiteSpace(Dia) ? "El campo Día es obligatorio" : string.Empty;
        HoraError = string.IsNullOrWhiteSpace(Hora) ? "El campo Hora es obligatorio" : string.Empty;
        EstadoError = string.IsNullOrWhiteSpace(Estado) ? "El campo Estado es obligatorio" : string.Empty;
        DoctorError = DoctorSeleccionado == null ? "Selecciona el doctor que atenderá esta cita." : string.Empty;
    }

    private bool Validar()
    {
        validar();
        return new[]
        {
            DiaError, HoraError, EstadoError, DoctorError
        }.All(string.IsNullOrEmpty);
    }

    // Se llama al entrar a la pantalla y al cerrar sesión, para no dejar restos de una edición anterior.
    public void ReiniciarFormulario()
    {
        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();
    }

    private void LimpiarCampos()
    {
        IdCita = 0;
        Dia = string.Empty;
        Hora = string.Empty;
        Estado = string.Empty;

        // Si viene filtrado por un doctor específico, se mantiene asignado en vez de quedar vacío.
        DoctorSeleccionado = _doctorIdFiltro > 0
            ? DoctoresDisponibles.FirstOrDefault(d => d.Id == _doctorIdFiltro)
            : null;

        DiaError = string.Empty;
        HoraError = string.Empty;
        EstadoError = string.Empty;
        DoctorError = string.Empty;
    }
}