using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaPOOII_Notificaciones
{
    internal class Correo
    {
        public Correo() { }
        public void Enviar(string mensaje)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("📧 Enviando correo de notificación...");
            Console.WriteLine($"Mensaje: {mensaje}");
            Console.WriteLine("✅ Correo enviado con éxito.");
            Console.WriteLine("====================================\n");
        }

        // Método que devuelve un mensaje base
        public string GetMensaje()
        {
            return "Se ha agregado correctamente un nuevo producto a la tienda.";
        }
    }
}
