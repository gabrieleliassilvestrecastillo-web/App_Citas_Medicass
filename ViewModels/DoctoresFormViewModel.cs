using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;
using App_Citas_Medicas.Views;

namespace App_Citas_Medicas.ViewModels;

public partial class DoctoresFormViewModel : ObservableObject
{
    private static readonly Regex SoloLetras = new(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");

    [ObservableProperty] private ObservableCollection<DoctoresGroup> doctoresGroupList = new();
    [ObservableProperty] private int idDoctor;
    [ObservableProperty] private string nombreDoctor = string.Empty;
    [ObservableProperty] private string especialidadDoctor = string.Empty;
    [ObservableProperty] private string diasConsultasDoctor = string.Empty;
    [ObservableProperty] private string imagenSeleccionada = string.Empty;
    [ObservableProperty] private string horarioDoctor = string.Empty;

    [ObservableProperty] private string nombreDoctorError = string.Empty;
    [ObservableProperty] private string especialidadDoctorError = string.Empty;
    [ObservableProperty] private string diasConsultasDoctorError = string.Empty;
    [ObservableProperty] private string imagenError = string.Empty;
    [ObservableProperty] private string horarioDoctorError = string.Empty;

    [ObservableProperty]
    private bool formularioVisible;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MostrarBotonEliminar))]
    [NotifyPropertyChangedFor(nameof(NoEnModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoFormulario))]
    private bool enModoEdicion;

    public bool MostrarBotonEliminar => !EnModoEdicion;
    public bool NoEnModoEdicion => !EnModoEdicion;
    public string TextoModoEdicion => EnModoEdicion ? "Modo crear" : "Modo edición";
    public string TextoFormulario => EnModoEdicion ? "Modificar  Cita" : "Agregar Cita";
    private readonly DoctroresServices _doctroresServices;

    public DoctoresFormViewModel(DoctroresServices doctroresServices)
    {
        _doctroresServices = doctroresServices;
        CargarDatos();
    }

    private void CargarDatos()
    {
        var listaDoctores = _doctroresServices.GetDoctores();
        DoctoresGroupList = new ObservableCollection<DoctoresGroup>
        {
            new DoctoresGroup("Doctores", listaDoctores)
        };
    }

    [RelayCommand]
    private void AlternarModoEdicion()
    {
        EnModoEdicion = !EnModoEdicion;
        if (!EnModoEdicion)
        {
            IdDoctor = 0;
            LimpiarCampos();
        }
    }

    [RelayCommand]
    private void AlternarFormulario()
    {
        FormularioVisible = !FormularioVisible;
        EnModoEdicion = false;
        LimpiarCampos();
    }

    [RelayCommand]
    private void SeleccionarDoctor(DoctoresLista? doctor)
    {
        if (doctor == null) return;

        IdDoctor = doctor.Id;
        NombreDoctor = doctor.Nombre;
        EspecialidadDoctor = doctor.Especialidad;
        DiasConsultasDoctor = doctor.DiasConsultas;
        HorarioDoctor = doctor.Horario;

        NombreDoctorError = string.Empty;
        EspecialidadDoctorError = string.Empty;
        DiasConsultasDoctorError = string.Empty;
        ImagenError = string.Empty;
        HorarioDoctorError = string.Empty;

        EnModoEdicion = true;
        FormularioVisible = true;
    }

    [RelayCommand]
    private async Task AgregarDoctoe()
    {
        if (!Validar()) return;

        var doctor = new DoctoresLista
        {
            Nombre = NombreDoctor.Trim(),
            Especialidad = EspecialidadDoctor.Trim(),
            DiasConsultas = DiasConsultasDoctor.Trim(),
            Imagen = ImageSource.FromFile(ImagenSeleccionada!),
            Horario = HorarioDoctor.Trim()
        };

        _doctroresServices.AddDoctor(doctor);
        CargarDatos();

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
        if (!Validar()) return;

        var doctorActualizado = new DoctoresLista
        {
            Id = IdDoctor,
            Nombre = NombreDoctor.Trim(),
            Especialidad = EspecialidadDoctor.Trim(),
            DiasConsultas = DiasConsultasDoctor.Trim(),
            Horario = HorarioDoctor.Trim(),
            Imagen = ImageSource.FromFile(ImagenSeleccionada!)
        };

        _doctroresServices.UpdateDoctor(doctorActualizado);
        CargarDatos();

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

        return new[] { NombreDoctorError, EspecialidadDoctorError,
            DiasConsultasDoctorError, ImagenError, HorarioDoctorError }
            .All(string.IsNullOrEmpty);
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
            DiasConsultasDoctorError = string.Empty;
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
    private async Task RealizarCitas()
    {
        await Shell.Current.GoToAsync(nameof(Realizar_Citas));
    }

    [RelayCommand]
    private async Task Eliminar()
    {
        if (IdDoctor <= 0)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("Aviso", "Ingresa un ID de doctor válido a eliminar.", "Aceptar");
            }
            return;
        }

        int idBuscado = IdDoctor;
        DoctoresLista? doctor = _doctroresServices
            .GetDoctores()
            .FirstOrDefault(d => d.Id == idBuscado);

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

        _doctroresServices.RemoveDoctor(doctor);
        CargarDatos();
        IdDoctor = 0;

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Doctor eliminado", "Aceptar");
        }
    }

    [RelayCommand]
    private async Task EliminarTarjeta(DoctoresLista? doctor)
    {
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

        _doctroresServices.RemoveDoctor(doctor);
        CargarDatos();

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Doctor eliminado", "Aceptar");
        }
    }
}