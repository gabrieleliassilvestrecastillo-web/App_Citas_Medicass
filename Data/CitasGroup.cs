using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_Citas_Medicas.Data
{
    // Envoltorio para agrupar citas en el CollectionView (IsGrouped="True" en Realizar_Citas.xaml).
    public class CitasGroup : List<CitasLista>
    {
        public string Name { get; set; }

        public CitasGroup(string name, List<CitasLista> citas) : base (citas)
        {
            Name = name;
        }
    }
}
