using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaPOOII_Notificaciones
{
    internal class Consola
    {
        public Consola() { }
        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine($"🖥️ Mensaje en consola: {mensaje}");
        }

    }
}
