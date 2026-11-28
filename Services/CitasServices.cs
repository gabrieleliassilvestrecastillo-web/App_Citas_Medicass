using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App_Citas_Medicas.Data;

namespace App_Citas_Medicas.Services
{
    public class CitasServisces
    {
        private static int _siguienteId = 3;
        public static List<CitasLista> citas = new List<CitasLista>
        {
    new CitasLista
    {
        Id = 1,
        Dia = "Lunes",
        Hora = "09:00 AM : 12:00 PM",
        Estado = "Activa"
    },
    new CitasLista
    {
        Id = 2,
        Dia = "Miércoles",
        Hora = "11:30 AM : 4:00 PM",
        Estado = "Activa"
    }
        };

        public List<CitasLista> GetCitas()
        {
            return citas;
        }

        public void AddCita(CitasLista cita)
        {
            cita.Id = _siguienteId++;
            citas.Add(cita);
        }

        public void RemoveCita(CitasLista cita)
        {
            citas.Remove(cita);
        }

        public bool ActualizarCita(CitasLista citaActualizada)
        {
            if (citaActualizada == null)
                return false;

            var existente = citas.FirstOrDefault(c => c.Id == citaActualizada.Id);
            if (existente == null)
                return false;

            existente.Dia = citaActualizada.Dia;
            existente.Hora = citaActualizada.Hora;
            existente.Estado = citaActualizada.Estado;

            return true;
        }
    }
}