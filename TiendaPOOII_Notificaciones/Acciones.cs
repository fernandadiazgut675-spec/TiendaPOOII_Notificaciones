using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaPOOII_Notificaciones
{
    internal class Acciones
    {
        private List<Producctoelectronico> productos;
        public Acciones()
        {
            productos = new List<Producctoelectronico>();
        }
        public bool Agregar(Producctoelectronico producto)
        {
            productos.Add(producto);
            return true;
        }
        public List<Producctoelectronico> Mostrar()
        {
            return productos;
        }
     


    }
}
