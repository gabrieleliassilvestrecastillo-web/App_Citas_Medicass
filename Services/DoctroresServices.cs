using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App_Citas_Medicas.Data;

namespace App_Citas_Medicas.Services
{
    public class DoctroresServices
    {
        private static int _siguienteId = 3;
        public static List<DoctoresLista> doctores = new List<DoctoresLista>
        {
            new DoctoresLista
            {
                Id = 1,
                Nombre = "Juan Pérez",
                Imagen = "login.jpg",
                Especialidad = "Cardiología",
                DiasConsultas = "Lunes, Miércoles, Viernes",
                Horario = "09:00 AM - 12:00 PM"
            },
            new DoctoresLista
            {
                Id = 2,
                Nombre = "Ana Gómez",
                Imagen = "login.jpg",
                Especialidad = "Dermatología",
                DiasConsultas = "Martes, Jueves",
                Horario = "01:00 PM - 04:00 PM"
            }

        };
        public List<DoctoresLista> GetDoctores()
        {
            return doctores;
        }
        public void AddDoctor(DoctoresLista doctor)
        {
            doctor.Id = _siguienteId++;
            doctores.Add(doctor);
        }
        public void RemoveDoctor(DoctoresLista doctor)
        {
            doctores.Remove(doctor);
        }
        public bool UpdateDoctor(DoctoresLista doctorActualizado)
        {
            if (doctorActualizado == null)
                return false;

            var existente = doctores.FirstOrDefault(d => d.Id == doctorActualizado.Id);
            if (existente == null)
                return false;

            existente.Nombre = doctorActualizado.Nombre;
            existente.Imagen = doctorActualizado.Imagen;
            existente.Especialidad = doctorActualizado.Especialidad;
            existente.DiasConsultas = doctorActualizado.DiasConsultas;
            existente.Horario = doctorActualizado.Horario;

            return true;
        }
    }
}
