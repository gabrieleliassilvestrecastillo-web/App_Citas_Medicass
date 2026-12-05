using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;
using App_Citas_Medicas.Views;

namespace App_Citas_Medicas.ViewModels;

[QueryProperty(nameof(EspecialidadFiltro), "especialidad")]
public partial class DoctoresFormViewModel : ObservableObject
{
    private static readonly Regex SoloLetras = new(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");

    private string _especialidadFiltro = string.Empty;
    public string EspecialidadFiltro
    {
        get => _especialidadFiltro;
        set
        {
            _especialidadFiltro = Uri.UnescapeDataString(value ?? string.Empty).Trim();
            _ = CargarDatosAsync();
        }
    }

    [ObservableProperty] private ObservableCollection<DoctoresGroup> doctoresGroupList = new();
    [ObservableProperty] private int idDoctor;
    [ObservableProperty] private string nombreDoctor = string.Empty;
    [ObservableProperty] private string especialidadDoctor = string.Empty;
    [ObservableProperty] private string diasConsultasDoctor = string.Empty;
    [ObservableProperty] private string imagenSeleccionada = string.Empty;
    [ObservableProperty] private string horarioDoctor = string.Empty;

    // Los doctores solo usan el logo de la app como imagen; se deja como lista para reusar el mismo control visual.
    public List<string> ImagenesDisponibles { get; } = new() { "logo.png" };

    [ObservableProperty] private string nombreDoctorError = string.Empty;
    [ObservableProperty] private string especialidadDoctorError = string.Empty;
    [ObservableProperty] private string diasConsultasDoctorError = string.Empty;
    [ObservableProperty] private string imagenError = string.Empty;
    [ObservableProperty] private string horarioDoctorError = string.Empty;

    [ObservableProperty] private bool formularioVisible;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MostrarBotonEliminar))]
    [NotifyPropertyChangedFor(nameof(NoEnModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoFormulario))]
    private bool enModoEdicion;

    public bool MostrarBotonEliminar => !EnModoEdicion;
    public bool NoEnModoEdicion => !EnModoEdicion;
    public string TextoModoEdicion => EnModoEdicion ? "Modo crear" : "Modo edición";
    public string TextoFormulario => EnModoEdicion ? "Modificar Doctor" : "Agregar Doctor";

    private readonly DoctoresServices _doctoresServices;
    private readonly SesionService _sesionService;

    // Solo un administrador puede crear, modificar o eliminar doctores.
    public bool PuedeAdministrar => _sesionService.EsAdministrador;

    public DoctoresFormViewModel(DoctoresServices doctoresServices, SesionService sesionService)
    {
        _doctoresServices = doctoresServices;
        _sesionService = sesionService;
    }

    private async Task<bool> VerificarPermisoAsync()
    {
        if (PuedeAdministrar) return true;

        if (Shell.Current?.CurrentPage is { } page)
        {
            await page.DisplayAlert("Sin permiso", "Solo un administrador puede crear, modificar o eliminar doctores.", "OK");
        }
        return false;
    }

    [RelayCommand]
    public async Task CargarDatosAsync()
    {
        var listaDoctores = await _doctoresServices.GetDoctoresAsync();
        var filtrados = new List<DoctoresLista>();

        if (!string.IsNullOrWhiteSpace(EspecialidadFiltro))
        {
            foreach (DoctoresLista item in listaDoctores)
            {
                if (string.Equals(item.Especialidad?.Trim(), EspecialidadFiltro, StringComparison.OrdinalIgnoreCase))
                {
                    filtrados.Add(item);
                }
            }
        }
        else
        {
            foreach (DoctoresLista item in listaDoctores)
            {
                filtrados.Add(item);
            }
        }

        DoctoresGroupList = new ObservableCollection<DoctoresGroup>
        {
            new DoctoresGroup("Doctores", filtrados)
        };
    }

    [RelayCommand]
    private async Task AlternarModoEdicion()
    {
        if (!await VerificarPermisoAsync()) return;

        EnModoEdicion = !EnModoEdicion;
        if (!EnModoEdicion)
        {
            IdDoctor = 0;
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

    // Si el admin está en "Modo edición" prellena el formulario; si no, va directo a "Realizar Citas".
    [RelayCommand]
    private async Task SeleccionarDoctor(DoctoresLista? doctor)
    {
        if (doctor == null) return;

        if (PuedeAdministrar && EnModoEdicion)
        {
            IdDoctor = doctor.Id;
            NombreDoctor = doctor.Nombre;
            EspecialidadDoctor = doctor.Especialidad;
            DiasConsultasDoctor = doctor.DiasConsultas;
            HorarioDoctor = doctor.Horario;
            ImagenSeleccionada = doctor.RutaImagen;

            NombreDoctorError = string.Empty;
            EspecialidadDoctorError = string.Empty;
            DiasConsultasDoctorError = string.Empty;
            ImagenError = string.Empty;
            HorarioDoctorError = string.Empty;

            FormularioVisible = true;
            return;
        }

        await Shell.Current.GoToAsync($"//Realizar_CitasPage?doctorId={doctor.Id}");
    }

    [RelayCommand]
    private async Task AgregarDoctoe()
    {
        if (!await VerificarPermisoAsync()) return;
        if (!Validar()) return;

        var doctor = new DoctoresLista
        {
            Nombre = NombreDoctor.Trim(),
            Especialidad = EspecialidadDoctor.Trim(),
            DiasConsultas = DiasConsultasDoctor.Trim(),
            RutaImagen = ImagenSeleccionada!.Trim(),
            Horario = HorarioDoctor.Trim()
        };

        await _doctoresServices.AddDoctorAsync(doctor);
        await CargarDatosAsync();

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", $"Doctor agregado con ID {doctor.Id}", "Aceptar");
        }

        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();
    }

    [RelayCommand]
    private async Task Actualizar()
    {
        if (!await VerificarPermisoAsync()) return;
        if (!Validar()) return;

        var doctorActualizado = new DoctoresLista
        {
            Id = IdDoctor,
            Nombre = NombreDoctor.Trim(),
            Especialidad = EspecialidadDoctor.Trim(),
            DiasConsultas = DiasConsultasDoctor.Trim(),
            Horario = HorarioDoctor.Trim(),
            RutaImagen = ImagenSeleccionada!.Trim()
        };

        await _doctoresServices.UpdateDoctorAsync(doctorActualizado);
        await CargarDatosAsync();

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Doctor actualizado correctamente.", "Aceptar");
        }

        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();
    }

    private bool Validar()
    {
        ValidarNombreDoctor();
        ValidarEspecialidadDoctor();
        ValidarDiasConsultasDoctor();
        ValidarImagenSeleccionada();
        ValidarHorarioDoctor();

        var errores = new[]
        {
            NombreDoctorError,
            EspecialidadDoctorError,
            DiasConsultasDoctorError,
            ImagenError,
            HorarioDoctorError
        };

        foreach (string error in errores)
        {
            if (!string.IsNullOrEmpty(error))
            {
                return false;
            }
        }

        return true;
    }

    private void ValidarNombreDoctor()
    {
        if (string.IsNullOrWhiteSpace(NombreDoctor))
        {
            NombreDoctorError = "El nombre del doctor es obligatorio.";
        }
        else if (!SoloLetras.IsMatch(NombreDoctor))
        {
            NombreDoctorError = "El nombre del doctor solo puede contener letras y espacios.";
        }
        else
        {
            NombreDoctorError = string.Empty;
        }
    }

    private void ValidarEspecialidadDoctor()
    {
        if (string.IsNullOrWhiteSpace(EspecialidadDoctor))
        {
            EspecialidadDoctorError = "La especialidad del doctor es obligatoria.";
        }
        else if (!SoloLetras.IsMatch(EspecialidadDoctor))
        {
            EspecialidadDoctorError = "La especialidad del doctor solo puede contener letras y espacios.";
        }
        else
        {
            EspecialidadDoctorError = string.Empty;
        }
    }

    private void ValidarDiasConsultasDoctor()
    {
        if (string.IsNullOrWhiteSpace(DiasConsultasDoctor))
        {
            DiasConsultasDoctorError = "Los días de consulta del doctor son obligatorios.";
        }
        else
        {
            DiasConsultasDoctorError = string.Empty;
        }
    }

    private void ValidarImagenSeleccionada()
    {
        if (string.IsNullOrWhiteSpace(ImagenSeleccionada))
        {
            ImagenError = "La imagen del doctor es obligatoria.";
        }
        else
        {
            ImagenError = string.Empty;
        }
    }

    private void ValidarHorarioDoctor()
    {
        if (string.IsNullOrWhiteSpace(HorarioDoctor))
        {
            HorarioDoctorError = "El horario del doctor es obligatorio.";
        }
        else
        {
            HorarioDoctorError = string.Empty;
        }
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
        IdDoctor = 0;
        NombreDoctor = string.Empty;
        EspecialidadDoctor = string.Empty;
        DiasConsultasDoctor = string.Empty;
        ImagenSeleccionada = string.Empty;
        HorarioDoctor = string.Empty;

        NombreDoctorError = string.Empty;
        EspecialidadDoctorError = string.Empty;
        DiasConsultasDoctorError = string.Empty;
        ImagenError = string.Empty;
        HorarioDoctorError = string.Empty;
    }

    [RelayCommand]
    private async Task RealizarCitas(DoctoresLista? doctor)
    {
        if (doctor is null)
        {
            await Shell.Current.GoToAsync("//Realizar_CitasPage");
            return;
        }

        await Shell.Current.GoToAsync($"//Realizar_CitasPage?doctorId={doctor.Id}");
    }

    [RelayCommand]
    private async Task Eliminar()
    {
        if (!await VerificarPermisoAsync()) return;

        if (IdDoctor <= 0)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("Aviso", "Ingresa un ID de doctor válido a eliminar.", "Aceptar");
            }
            return;
        }

        int idBuscado = IdDoctor;
        var doctoresActuales = await _doctoresServices.GetDoctoresAsync();
        DoctoresLista? doctor = null;

        foreach (DoctoresLista item in doctoresActuales)
        {
            if (item.Id == idBuscado)
            {
                doctor = item;
                break;
            }
        }

        if (doctor == null)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("No encontrado", $"No existe un doctor con el ID {idBuscado}.", "Aceptar");
            }
            return;
        }

        if (Shell.Current.CurrentPage != null)
        {
            bool confirmar = await Shell.Current.CurrentPage.DisplayAlert(
                "Confirmar eliminación",
                $"¿Seguro que deseas eliminar a {doctor.Nombre} (ID: {doctor.Id})?",
                "Eliminar",
                "Cancelar");

            if (!confirmar) return;
        }

        await _doctoresServices.RemoveDoctorAsync(doctor);
        await CargarDatosAsync();
        IdDoctor = 0;

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Doctor eliminado", "Aceptar");
        }
    }

    [RelayCommand]
    private async Task EliminarTarjeta(DoctoresLista? doctor)
    {
        if (!await VerificarPermisoAsync()) return;
        if (doctor == null) return;

        if (Shell.Current.CurrentPage != null)
        {
            bool confirmar = await Shell.Current.CurrentPage.DisplayAlert(
                "Confirmar eliminación",
                $"¿Seguro que deseas eliminar a {doctor.Nombre} (ID: {doctor.Id})?",
                "Eliminar",
                "Cancelar");

            if (!confirmar) return;
        }

        await _doctoresServices.RemoveDoctorAsync(doctor);
        await CargarDatosAsync();

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Doctor eliminado", "Aceptar");
        }
    }
}