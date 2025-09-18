using BLL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1_LF_PC
{
    public class Principal
    {
    
        ServicioUsuario servicio;

        public Principal()
        {
            servicio = new ServicioUsuario();
        }
        public void MenuPrincipal()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.SetCursorPosition(20, 9); Console.Write("1. Gestion Usuarios ...");
                Console.SetCursorPosition(20, 12); Console.Write("0. Salir");
                Console.SetCursorPosition(20, 6); Console.Write("M E N U   P R I N C I P A L");

                Console.SetCursorPosition(20, 15); Console.Write("Seleccione una opción: ");

                Console.SetCursorPosition(44, 15); opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        new VistaUsuario().MenuUsuario();
                        break;

                    default:
                        break;
                }

            } while (opcion != 0);
        }



    }
    }

