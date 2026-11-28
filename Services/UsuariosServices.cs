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
        public static List<UsuariosLista> usuarios = new List<UsuariosLista>
        {
    new UsuariosLista
    {
        Id = 1,
        Nombre = "Carlos",
        Apellido = "Perez",
        Cedula = "026-9323821-8",
        CorreoElectronico = "carlosPerez@correo.com",
        Telefono = "8095550142",
        Contrasena = "asjkfhj"
    },
    new UsuariosLista
    {
        Id = 2,
        Nombre = "María",
        Apellido = "De la Roza",
        Cedula = "028-2715824-0",
        CorreoElectronico = "mariaDelaRoza213@correo.com",
        Telefono = "8297281486",
        Contrasena = "asdjkhf"
    }
        };

        public List<UsuariosLista> GetUsuarios()
        {
            return usuarios;
        }
        private static int _siguienteId = 3;

        public void AddUsuario(UsuariosLista usuario)
        {
            usuario.Id = _siguienteId++;
            usuarios.Add(usuario);
        }
        public void RemoveUsuario(UsuariosLista usuario)
        {
            usuarios.Remove(usuario);
        }
        public bool ActualizarUsuario(UsuariosLista usuarioActualizado)
        {
            var usuarioExistente = usuarios.FirstOrDefault(u => u.Id == usuarioActualizado.Id);
            if (usuarioExistente == null)
            {
                return false;
            }

            usuarioExistente.Nombre = usuarioActualizado.Nombre;
            usuarioExistente.Apellido = usuarioActualizado.Apellido;
            usuarioExistente.Cedula = usuarioActualizado.Cedula;
            usuarioExistente.Telefono = usuarioActualizado.Telefono;
            usuarioExistente.CorreoElectronico = usuarioActualizado.CorreoElectronico;
            usuarioExistente.Contrasena = usuarioActualizado.Contrasena;
            return true;
        }
    }
}
