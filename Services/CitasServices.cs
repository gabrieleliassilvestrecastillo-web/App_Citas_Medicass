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
        public static List<CitasLista> citas = new List<CitasLista>();
        public  List<CitasLista> GetCitas()
        {
            return citas;
        }
        public void AddCita(CitasLista cita)
        {
            citas.Add(cita);
        }
    }
}
