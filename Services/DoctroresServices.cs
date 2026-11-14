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
        public static List<DoctoresLista> doctores = new List<DoctoresLista>();
        public List<DoctoresLista> GetDoctores()
        {
            return doctores;
        }
        public void AddDoctor(DoctoresLista doctor)
        {
            doctores.Add(doctor);
        }
    }
}
