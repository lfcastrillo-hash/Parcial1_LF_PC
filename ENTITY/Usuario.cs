using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENTITY
{
    public class Usuario
    {
        public Usuario()
        {

        }

        public Usuario(int id, string nombre, int mesesAntiguedad, float mensualidad)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.mesesAntiguedad = mesesAntiguedad;
            this.mensualidad = mensualidad;
        }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int mesesAntiguedad { get; set; }
        public float mensualidad { get; set; }
        
    }
}
