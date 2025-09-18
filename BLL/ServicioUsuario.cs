using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ServicioUsuario : ICrud<Usuario>
    {
        List<Usuario> usuarios;
        UsuarioRepositorio usuarioRepositorio;
        public ServicioUsuario()
        {
            usuarioRepositorio = new UsuarioRepositorio();
            usuarios = usuarioRepositorio.ObtenerTodas();
        }


        public string Guardar(Usuario usuario)
        {

            var mensaje = usuarioRepositorio.Guardar(usuario);
            usuarios = usuarioRepositorio.ObtenerTodas();
            return mensaje;
        }


        public List<Usuario> ObtenerTodas()
        {
            return usuarios;
        }

    }
}
