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
        public static List<Especialidad> especialidades = new List<Especialidad>();
        public List<Especialidad> GetEspecialidades()
        {
            return especialidades;
        }
        public void AgregarEspecialidad(Especialidad especialidad)
        {
            especialidades.Add(especialidad);
        }
        
    }
}
