using ENTITY;
using DAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class UsuarioRepositorio : ICrud<Usuario>
    {
        string ruta = "Usuarios.txt";


        public string Guardar(Usuario usuario)
        {
            try
            {
                //1
                StreamWriter sw = new StreamWriter(ruta, true);
                //2
                sw.WriteLine($"{usuario.Id};{usuario.Nombre};{usuario.mesesAntiguedad};{usuario.mensualidad}");
                // cerrar
                sw.Close();
                return $" Se guardó el solicitante {usuario.Nombre}";
            }
            catch (Exception ex)
            {
                return "Error al guardar ..." + "\n" + ex.Message;
            }
        }


        public List<Usuario> ObtenerTodas()
        {
            List<Usuario> listaRazas = new List<Usuario>();
            try
            {
                StreamReader lector = new StreamReader(ruta);
                while (!lector.EndOfStream)
                {
                    var linea = lector.ReadLine();
                    listaRazas.Add(MapearUsuario(linea));
                }
                lector.Close();
                return listaRazas;
            }
            catch (Exception)
            {
                return null;
            }
        }


        private Usuario MapearUsuario(string linea)
        {


            Usuario usuario = new Usuario();

            var aux = linea.Split(';');

            usuario.Id = int.Parse(aux[0]);

            usuario.Nombre = aux[1];

            usuario.mesesAntiguedad = int.Parse(aux[2]);

            usuario.mensualidad = float.Parse(aux[3]);


            return usuario;

        }
    }
}
