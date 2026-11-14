using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;
using App_Citas_Medicas.Views;

namespace App_Citas_Medicas.ViewModels;
public partial class EspecialidadesFormViewModel : ObservableObject
{
    private static readonly Regex SoloLetras = new(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");

    [ObservableProperty] private ObservableCollection<EspecialidadesGroup> especialidadesGroupList = new();
    [ObservableProperty] private string nombreEspecialidad;
    [ObservableProperty] private string imagenSeleccionada;
    [ObservableProperty] private string colorFondoSeleccionado;

    [ObservableProperty] private string nombreEspecialidadError = string.Empty;
    [ObservableProperty] private string imagenError = string.Empty;
    [ObservableProperty] private string colorFondoError = string.Empty;

    private readonly EspecialidadesServices _especialidadesServices;

    public EspecialidadesFormViewModel(EspecialidadesServices especialidadesServices)
    {
        _especialidadesServices = especialidadesServices;
        CargarDatos();
    }
    private void CargarDatos()
    {
        var listaEspecialidades = _especialidadesServices.GetEspecialidades();
        EspecialidadesGroupList = new ObservableCollection<EspecialidadesGroup>
        {
            new EspecialidadesGroup("Especialidad", listaEspecialidades)
        };
    }

    [RelayCommand]
    private async Task VerDoctores()
    {
        await Shell.Current.GoToAsync("Doctores");
    }

    [RelayCommand]

    private async Task AgregarEspecialidad()
    {
        if (!Validar()) return;

       var especialidad = new Especialidad
        {
            Nombre = NombreEspecialidad.Trim(),
            Imagen = ImageSource.FromFile(ImagenSeleccionada!),
            ColorFondo = ColorFondoSeleccionado!
        };
        _especialidadesServices.AgregarEspecialidad(especialidad);

        CargarDatos();

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Especialidad agregada", "Aceptar");
        }
        Limpiar();
    }
    private bool Validar()
    {
        ValidarNombreEspecialidad();
        ValidarimagenSeleccionada();
        ValidarColorFondoSeleccionado();

        return new[]
        {
            NombreEspecialidadError, ImagenError, ColorFondoError
        }.All(string.IsNullOrEmpty);
    }
    private void ValidarNombreEspecialidad()
    {
        if (string.IsNullOrWhiteSpace(NombreEspecialidad) || NombreEspecialidad.Length is < 2 or > 50)
        {
            NombreEspecialidadError = "El nombre de la especialidad es obligatorio y no puede exceder 50 caracteres.";
        }
        else if (!SoloLetras.IsMatch(NombreEspecialidad.Trim()))
        {
            NombreEspecialidadError = "El nombre de la especialidad solo puede contener letras y espacios.";
        }
        else
        {
            NombreEspecialidadError = string.Empty;
        }
    }
    private void ValidarimagenSeleccionada()
    {
        if (string.IsNullOrWhiteSpace(ImagenSeleccionada))
        {
            ImagenError = "Por favor seleccione una imagen.";
        }
        else
        {
            ImagenError = string.Empty;
        }
    }
    private void ValidarColorFondoSeleccionado()
    {
        if (string.IsNullOrWhiteSpace(ColorFondoSeleccionado))
        {
            ColorFondoError = "Seleccione un color de fondo.";
        }
        else
        {
            ColorFondoError = string.Empty;
        }
    }
    private void Limpiar()
    {
        NombreEspecialidad = string.Empty;
        ImagenSeleccionada = null;
        ColorFondoSeleccionado = null;

        NombreEspecialidadError = string.Empty;
        ImagenError = string.Empty;
        ColorFondoError = string.Empty;
    }
    
}