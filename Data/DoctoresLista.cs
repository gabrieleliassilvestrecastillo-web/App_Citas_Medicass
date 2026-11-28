using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_Citas_Medicas.Data
{
    public class DoctoresLista
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public ImageSource Imagen { get; set; }
        public string Especialidad { get; set; }
        public string DiasConsultas { get; set; }
        public string Horario { get; set; }

    }
}
