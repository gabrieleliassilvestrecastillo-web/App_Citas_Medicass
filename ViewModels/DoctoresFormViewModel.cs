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
    [ObservableProperty] private string nombreDoctor;
    [ObservableProperty] private string especialidadDoctor;
    [ObservableProperty] private string diasConsultasDoctor;
    [ObservableProperty] private string imagenSeleccionada;
    [ObservableProperty] private string horarioDoctor;
    [ObservableProperty] private string nombreDoctorError = string.Empty;
    [ObservableProperty] private string especialidadDoctorError = string.Empty;
    [ObservableProperty] private string diasConsultasDoctorError = string.Empty;
    [ObservableProperty] private string imagenError = string.Empty;
    [ObservableProperty] private string horarioDoctorError = string.Empty;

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
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Doctor agregado", "Aceptar");
        }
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
            DiasConsultasDoctorError, ImagenError, HorarioDoctorError }.
            All(string.IsNullOrEmpty);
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
    private void LimpiarCampos()
    {
        NombreDoctor = string.Empty;
        EspecialidadDoctor = string.Empty;
        DiasConsultasDoctor = string.Empty;
        ImagenSeleccionada = string.Empty;
        HorarioDoctor = string.Empty;

        NombreDoctorError= string.Empty;
        EspecialidadDoctorError= string.Empty;
        DiasConsultasDoctorError= string.Empty;
        ImagenError= string.Empty;
        HorarioDoctorError= string.Empty;
    }
    [RelayCommand]
    private async Task RealizarCitas()
    {
        await Shell.Current.GoToAsync(nameof(Realizar_Citas));
    }
}
