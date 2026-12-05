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
    [ObservableProperty] private string nombreEspecialidad = string.Empty;
    [ObservableProperty] private string imagenSeleccionada = string.Empty;
    [ObservableProperty] private string colorFondoSeleccionado = string.Empty;

    // Antes vivían como <Picker.Items> en el XAML; se movieron acá para mostrarse como miniaturas/colores reales.
    public List<string> ColoresDisponibles { get; } = new()
    {
        "Red", "LightBlue", "LightGreen", "LightPink", "LightYellow",
        "Lavender", "AliceBlue", "LightCyan", "MistyRose", "LemonChiffon", "LightGray"
    };

    public List<string> ImagenesDisponibles { get; } = new()
    {
        "psicologia.jpg", "neumologia.jpg", "menu.jpg", "especialidad.jpg", "corazon.jpg",
        "general.png", "ginecologia.png", "neurologia.png", "oftalmologia.png",
        "oncologia.png", "pediatria.png"
    };

    [ObservableProperty] private string nombreEspecialidadError = string.Empty;
    [ObservableProperty] private string imagenError = string.Empty;
    [ObservableProperty] private string colorFondoError = string.Empty;

    [ObservableProperty] private bool formularioVisible;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NoEnModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoFormulario))]
    private bool enModoEdicion;

    public bool NoEnModoEdicion => !EnModoEdicion;
    public string TextoModoEdicion => EnModoEdicion ? "Modo crear" : "Modo edición";
    public string TextoFormulario => EnModoEdicion ? "Modificar Especialidad" : "Agregar Especialidad";

    private Especialidad? _especialidadSeleccionada;
    private readonly EspecialidadesServices _especialidadesServices;
    private readonly SesionService _sesionService;

    // Solo un administrador puede crear, modificar o eliminar especialidades.
    public bool PuedeAdministrar => _sesionService.EsAdministrador;

    public EspecialidadesFormViewModel(EspecialidadesServices especialidadesServices, SesionService sesionService)
    {
        _especialidadesServices = especialidadesServices;
        _sesionService = sesionService;
    }

    private async Task<bool> VerificarPermisoAsync()
    {
        if (PuedeAdministrar) return true;

        if (Shell.Current?.CurrentPage is { } page)
        {
            await page.DisplayAlert("Sin permiso", "Solo un administrador puede crear o modificar especialidades.", "OK");
        }
        return false;
    }

    [RelayCommand]
    public async Task CargarDatosAsync()
    {
        var listaEspecialidades = await _especialidadesServices.GetEspecialidadesAsync();
        EspecialidadesGroupList = new ObservableCollection<EspecialidadesGroup>
        {
            new EspecialidadesGroup("Especialidad", listaEspecialidades)
        };
    }

    [RelayCommand]
    private async Task AlternarModoEdicion()
    {
        if (!await VerificarPermisoAsync()) return;

        EnModoEdicion = !EnModoEdicion;
        if (!EnModoEdicion)
        {
            Limpiar();
        }
    }

    [RelayCommand]
    private async Task AlternarFormulario()
    {
        if (!await VerificarPermisoAsync()) return;

        FormularioVisible = !FormularioVisible;
        EnModoEdicion = false;
        Limpiar();
    }

    [RelayCommand]
    private async Task SeleccionarEspecialidad(Especialidad? especialidad)
    {
        if (especialidad == null) return;
        if (!await VerificarPermisoAsync()) return;

        _especialidadSeleccionada = especialidad;
        NombreEspecialidad = especialidad.Nombre;
        ImagenSeleccionada = especialidad.RutaImagen;
        ColorFondoSeleccionado = especialidad.ColorFondo;

        NombreEspecialidadError = string.Empty;
        ImagenError = string.Empty;
        ColorFondoError = string.Empty;

        EnModoEdicion = true;
        FormularioVisible = true;
    }

    [RelayCommand]
    private async Task VerDoctores(Especialidad? especialidad)
    {
        if (especialidad is null || string.IsNullOrWhiteSpace(especialidad.Nombre))
        {
            await Shell.Current.GoToAsync("//DoctoresPage");
            return;
        }

        string ruta = $"//DoctoresPage?especialidad={Uri.EscapeDataString(especialidad.Nombre.Trim())}";
        await Shell.Current.GoToAsync(ruta);
    }

    [RelayCommand]
    private async Task AgregarEspecialidad()
    {
        if (!await VerificarPermisoAsync()) return;
        if (!Validar()) return;

        var especialidad = new Especialidad
        {
            Nombre = NombreEspecialidad.Trim(),
            RutaImagen = ImagenSeleccionada!.Trim(),
            ColorFondo = ColorFondoSeleccionado!.Trim()
        };

        await _especialidadesServices.AgregarEspecialidadAsync(especialidad);
        await CargarDatosAsync();

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Especialidad agregada", "Aceptar");
        }

        EnModoEdicion = false;
        FormularioVisible = false;
        Limpiar();
    }

    [RelayCommand]
    private async Task Actualizar()
    {
        if (!await VerificarPermisoAsync()) return;
        if (_especialidadSeleccionada == null) return;
        if (!Validar()) return;

        var nuevaEspecialidad = new Especialidad
        {
            Nombre = NombreEspecialidad.Trim(),
            RutaImagen = ImagenSeleccionada!.Trim(),
            ColorFondo = ColorFondoSeleccionado!.Trim()
        };

        await _especialidadesServices.ActualizarEspecialidadAsync(nuevaEspecialidad);
        await CargarDatosAsync();

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Especialidad actualizada correctamente.", "Aceptar");
        }

        EnModoEdicion = false;
        FormularioVisible = false;
        Limpiar();
    }

    [RelayCommand]
    private async Task EliminarEspecialidad(Especialidad? especialidad)
    {
        if (!await VerificarPermisoAsync()) return;

        Especialidad? objetivo = especialidad ?? _especialidadSeleccionada;
        if (objetivo == null) return;

        if (Shell.Current.CurrentPage != null)
        {
            bool confirmar = await Shell.Current.CurrentPage.DisplayAlert(
                "Confirmar eliminación",
                $"¿Seguro que deseas eliminar {objetivo.Nombre}?",
                "Eliminar",
                "Cancelar");

            if (!confirmar) return;
        }

        await _especialidadesServices.EliminarEspecialidadAsync(objetivo);
        await CargarDatosAsync();

        if (objetivo == _especialidadSeleccionada)
        {
            _especialidadSeleccionada = null;
            EnModoEdicion = false;
            Limpiar();
        }

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Especialidad eliminada", "Aceptar");
        }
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

    // Se llama al entrar a la pantalla y al cerrar sesión, para no dejar restos de una edición anterior.
    public void ReiniciarFormulario()
    {
        EnModoEdicion = false;
        FormularioVisible = false;
        _especialidadSeleccionada = null;
        Limpiar();
    }

    private void Limpiar()
    {
        _especialidadSeleccionada = null;
        NombreEspecialidad = string.Empty;
        ImagenSeleccionada = string.Empty;
        ColorFondoSeleccionado = string.Empty;

        NombreEspecialidadError = string.Empty;
        ImagenError = string.Empty;
        ColorFondoError = string.Empty;
    }
}