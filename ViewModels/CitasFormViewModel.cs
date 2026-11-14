using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using App_Citas_Medicas.Data;
using App_Citas_Medicas.Services;


namespace App_Citas_Medicas.ViewModels;

public partial class CitasFormViewModel : ObservableObject
{
    [ObservableProperty] private ObservableCollection<CitasGroup> citasGroupList = new();
    [ObservableProperty] private string dia;
    [ObservableProperty] private string hora;
    [ObservableProperty] private string estado;

    [ObservableProperty] private string diaError = string.Empty;
    [ObservableProperty] private string horaError = string.Empty;
    [ObservableProperty] private string estadoError = string.Empty;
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
        LimpiarCampos();
        await Shell.Current.DisplayAlert("Éxito", "Cita agregada", "OK");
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
        Dia = string.Empty;
        Hora = string.Empty;
        Estado = string.Empty;

        DiaError = string.Empty;
        HoraError = string.Empty;
        EstadoError = string.Empty;
    }
}