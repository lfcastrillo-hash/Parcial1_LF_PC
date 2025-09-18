using BLL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1_LF_PC
{
    public class VistaUsuario
    {
        ServicioUsuario servicio;
        public VistaUsuario()
        {
            servicio = new ServicioUsuario();
        }
        public void MenuUsuario()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.SetCursorPosition(20, 4); Console.WriteLine("G E S T I O N  U S U A R I O S");
                Console.SetCursorPosition(20, 6); Console.WriteLine("1. Agregar usuarios");
                Console.SetCursorPosition(20, 9); Console.WriteLine("2. Mostrar usuarios");
                Console.SetCursorPosition(20, 12); Console.WriteLine("0. Salir");

                Console.SetCursorPosition(20, 15); Console.WriteLine("Seleccione una opción: ");
                Console.SetCursorPosition(44, 15); opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        CapturarUsuario();
                        break;
                    case 2:
                        ConsultarTodos();
                        break;


                }

            } while (opcion != 0);
        }

        private void ConsultarTodos()
        {
            int salto = 0;
            Console.Clear();
            Console.SetCursorPosition(12, 3); Console.WriteLine("L I S T A D O  D E  U S U A R I O S ");
            Console.SetCursorPosition(15, 5); Console.Write("-------------------------------------------");
            Console.SetCursorPosition(15, 6); Console.WriteLine("ID");
            Console.SetCursorPosition(28, 6); Console.WriteLine("NOMBRE");
            Console.SetCursorPosition(40, 6); Console.WriteLine("MESES ANTIGUEDAD");
            Console.SetCursorPosition(53, 6); Console.WriteLine("MENSUALIDAD");


            foreach (var item in servicio.ObtenerTodas())
            {
                Console.SetCursorPosition(15, 8 + salto); Console.Write(item.Id);
                Console.SetCursorPosition(28, 8 + salto); Console.Write(item.Nombre);
                Console.SetCursorPosition(40, 8 + salto); Console.Write(item.mesesAntiguedad);
                Console.SetCursorPosition(53, 8 + salto); Console.Write(item.mensualidad);
                Console.SetCursorPosition(15, 9 + salto); Console.Write("-------------------------------------------");
                salto += 2;
            }
            Console.ReadKey();
        }

        private void CapturarUsuario()
        {
            Usuario usuario = new Usuario();
            Console.Clear();

            Console.SetCursorPosition(12, 3); Console.WriteLine("I N F O R M A C I O N  D E   R E S E R V A S ");
            Console.SetCursorPosition(12, 6); Console.Write("Identificacion: ");
            usuario.Id = int.Parse(Console.ReadLine());
            Console.SetCursorPosition(12, 8); Console.Write("Nombre Usuario: ");
            usuario.Nombre = (Console.ReadLine());
            Console.SetCursorPosition(12, 10); Console.Write("Meses antiguedad: ");
            usuario.mesesAntiguedad = int.Parse(Console.ReadLine());
            Console.SetCursorPosition(12, 12); Console.Write("Mensualidad: ");
            usuario.mensualidad = float.Parse(Console.ReadLine());

            var mensaje = servicio.Guardar(usuario);
            Console.SetCursorPosition(12, 14);
            Console.WriteLine(mensaje);
            Console.ReadKey();
        }


    }
}

