using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaPOOII_Notificaciones
{
    internal class Producctoelectronico:Producto
    {
        public Producctoelectronico(string nombre, decimal precio, int stock, string categoria, int garantiaMeses)
            : base(nombre, precio, stock, categoria)
        {
            GarantiaMeses = garantiaMeses;
        }
        public int GarantiaMeses { get; set; }
    }
}
