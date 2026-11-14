using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App_Citas_Medicas.Data;

namespace App_Citas_Medicas.Services
{
    public class UsuariosServices
    {
        public static List<UsuariosLista> usuarios = new List<UsuariosLista>();
        public List<UsuariosLista> GetUsuarios()
        {
            return usuarios;
        }
        public void AddUsuario(UsuariosLista usuario)
        {
            usuarios.Add(usuario);
        }
    }
}
