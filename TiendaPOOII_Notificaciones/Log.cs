using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaPOOII_Notificaciones
{
    internal class Log
    {
        public Log() { }
        private string rutaArchivo = "registro_log.txt";
        public void Registrar(string mensaje)
        {

            Console.WriteLine($"📝 Registro de log: {mensaje}");
            // Mostrar en consola
            Console.WriteLine($"📝 Registro de log: {mensaje}");

            // Guardar también en archivo de texto
            try
            {
                using (StreamWriter sw = new StreamWriter(rutaArchivo, true))
                {
                    sw.WriteLine($"{DateTime.Now}: {mensaje}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Error al guardar en log: {ex.Message}");
            }

        }
    }
}
