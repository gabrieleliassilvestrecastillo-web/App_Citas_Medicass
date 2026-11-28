using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;

namespace App_Citas_Medicas.ViewModels;

public partial class CitasFormViewModel : ObservableObject
{
    [ObservableProperty] private ObservableCollection<CitasGroup> citasGroupList = new();
    [ObservableProperty] private int idCita;
    [ObservableProperty] private string dia;
    [ObservableProperty] private string hora;
    [ObservableProperty] private string estado;

    [ObservableProperty] private string diaError = string.Empty;
    [ObservableProperty] private string horaError = string.Empty;
    [ObservableProperty] private string estadoError = string.Empty;

    [ObservableProperty]
    private bool formularioVisible;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NoEnModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoModoEdicion))]
    [NotifyPropertyChangedFor(nameof(TextoFormulario))]
    private bool enModoEdicion;

    public bool NoEnModoEdicion => !EnModoEdicion;
    public string TextoModoEdicion => EnModoEdicion ? "Modo crear" : "Modo edición";
    public string TextoFormulario => EnModoEdicion ? "Modificar Cita" : "Agregar Cita";

    private readonly CitasServisces _citasServices;

    public CitasFormViewModel(CitasServisces citasServices)
    {
        _citasServices = citasServices;
        CargarDatos();
    }

    private void CargarDatos()
    {
        var listaCitas = _citasServices.GetCitas();
        CitasGroupList = new ObservableCollection<CitasGroup>
        {
            new CitasGroup("Citas", listaCitas)
        };
    }

    [RelayCommand]
    private void AlternarModoEdicion()
    {
        EnModoEdicion = !EnModoEdicion;
        if (!EnModoEdicion)
        {
            IdCita = 0;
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
    private void SeleccionarCita(CitasLista? cita)
    {
        if (cita == null) return;

        IdCita = cita.Id;
        Dia = cita.Dia;
        Hora = cita.Hora;
        Estado = cita.Estado;

        DiaError = string.Empty;
        HoraError = string.Empty;
        EstadoError = string.Empty;

        EnModoEdicion = true;
        FormularioVisible = true;
    }

    [RelayCommand]
    private async Task AgregarCita()
    {
        if (!Validar()) return;

        var cita = new CitasLista
        {
            Dia = Dia.Trim(),
            Hora = Hora.Trim(),
            Estado = Estado.Trim()
        };
        _citasServices.AddCita(cita);
        CargarDatos();

        EnModoEdicion = false;
        FormularioVisible = false;
        LimpiarCampos();
        await Shell.Current.DisplayAlert("Éxito", "Cita agregada", "OK");
    }

    [RelayCommand]
    private async Task Actualizar()
    {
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
            Estado = Estado.Trim()
        };

        bool actualizada = _citasServices.ActualizarCita(citaActualizada);
        if (!actualizada)
        {
            if (Shell.Current.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlert("No encontrada", $"No existe una cita con el ID {IdCita}.", "OK");
            }
            return;
        }

        CargarDatos();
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
        int idObjetivo = 0;
        if (cita != null)
        {
            idObjetivo = cita.Id;
        }
        else
        {
            idObjetivo = IdCita;
        }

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
            foreach (CitasLista item in _citasServices.GetCitas())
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

        _citasServices.RemoveCita(existente);
        CargarDatos();

        if (IdCita == existente.Id)
        {
            IdCita = 0;
            LimpiarCampos();
        }

        if (Shell.Current.CurrentPage != null)
        {
            await Shell.Current.CurrentPage.DisplayAlert("Éxito", "Cita eliminada", "OK");
        }
    }

    private void validar()
    {
        DiaError = string.IsNullOrWhiteSpace(Dia) ? "El campo Día es obligatorio" : string.Empty;
        HoraError = string.IsNullOrWhiteSpace(Hora) ? "El campo Hora es obligatorio" : string.Empty;
        EstadoError = string.IsNullOrWhiteSpace(Estado) ? "El campo Estado es obligatorio" : string.Empty;
    }

    private bool Validar()
    {
        validar();
        return new[]
        {
            DiaError, HoraError, EstadoError
        }.All(string.IsNullOrEmpty);
    }

    private void LimpiarCampos()
    {
        IdCita = 0;
        Dia = string.Empty;
        Hora = string.Empty;
        Estado = string.Empty;

        DiaError = string.Empty;
        HoraError = string.Empty;
        EstadoError = string.Empty;
    }
}