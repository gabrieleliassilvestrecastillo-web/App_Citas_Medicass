using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App_Citas_Medicas.Views;
namespace App_Citas_Medicas.Services
{
    public class EspecialidadesServices
    {
        private static int _siguienteId = 3;
        public static List<Especialidad> especialidades = new List<Especialidad>
        {
            new Especialidad
            {
                Nombre = "Cardiología",
                ColorFondo = "#ff5765",
                Imagen = "corazon.jpg"
            },
            new Especialidad
            {
                Nombre = "Pediatría",
                ColorFondo = "Blue",
                Imagen = "pediatria.jpg"
            }
        };
        public List<Especialidad> GetEspecialidades()
        {
            return especialidades;
        }
        public void AgregarEspecialidad(Especialidad especialidad)
        {
            especialidades.Add(especialidad);
        }
        public void EliminarEspecialidad(Especialidad especialidad)
        {
            especialidades.Remove(especialidad);
        }
        public void ActualizarEspecialidad(Especialidad especialidad, Especialidad nuevaEspecialidad)
        {
            int index = especialidades.IndexOf(especialidad);
            if (index != -1)
            {
                especialidades[index] = nuevaEspecialidad;
            }
        }

    }
}
