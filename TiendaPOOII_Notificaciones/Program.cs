using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaPOOII_Notificaciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();

            acciones.AgregarProducto();

            Console.WriteLine("Presione cualquier tecla para salir...");
            Console.ReadKey();
           
            Correo correo = new Correo();
            Consola consola = new Consola();
            Log log = new Log();

            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("===== 🛒 MENÚ - TIENDA POO II =====");
                Console.WriteLine("1  Agregar producto");
                Console.WriteLine("2  Mostrar productos");
                Console.WriteLine("3  Salir");
                Console.WriteLine("4  Notificación - Correo");
                Console.WriteLine("5  Notificación - Consola");
                Console.WriteLine("6  Notificación - Log");
                Console.Write("\nElige una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("❌ Ingresa un número válido.");
                    Console.ReadKey();
                    continue;
                }

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine() ?? string.Empty;

                        decimal precio;
                        Console.Write("Precio: ");
                        while (!decimal.TryParse(Console.ReadLine(), out precio))
                        {
                            Console.Write("Precio inválido. Intenta de nuevo: ");
                        }

                        int stock;
                        Console.Write("Stock: ");
                        while (!int.TryParse(Console.ReadLine(), out stock))
                        {
                            Console.Write("Stock inválido. Intenta de nuevo: ");
                        }

                        Console.Write("Categoría: ");
                        string categoria = Console.ReadLine() ?? string.Empty;

                        int garantia;
                        Console.Write("Garantía (meses): ");
                        while (!int.TryParse(Console.ReadLine(), out garantia))
                        {
                            Console.Write("Valor inválido. Intenta de nuevo: ");
                        }

                        var producto = new Producctoelectronico(nombre, precio, stock, categoria, garantia);
                        bool agregado = acciones.Agregar(producto);
                        Console.WriteLine(agregado ? "✅ Producto agregado." : "❌ No se pudo agregar el producto.");
                        break;

                    case 2:
                        var lista = acciones.Mostrar();
                        if (lista == null || lista.Count == 0)
                        {
                            Console.WriteLine("No hay productos registrados.");
                        }
                        else
                        {
                            Console.WriteLine("Lista de productos:");
                            foreach (var p in lista)
                            {
                                Console.WriteLine($"- {p.Nombre} | Precio: {p.Precio:C} | Stock: {p.Stock} | Categoría: {p.Categoria} | Garantía: {p.GarantiaMeses} meses");
                            }
                        }
                        break;

                    case 3:
                        Console.WriteLine("👋 Saliendo...");
                        break;

                    case 4:
                        Console.Write("Escribe el mensaje a enviar por correo: ");
                        string msgCorreo = Console.ReadLine();
                        correo.Enviar(msgCorreo);
                        break;

                    case 5:
                        Console.Write("Escribe el mensaje a mostrar en consola: ");
                        string msgConsola = Console.ReadLine();
                        consola.MostrarMensaje(msgConsola);
                        break;

                    case 6:
                        Console.Write("Escribe el mensaje a registrar en el log: ");
                        string msgLog = Console.ReadLine();
                        log.Registrar(msgLog);
                        break;

                    default:
                        Console.WriteLine("⚠️ Opción no válida.");
                        break;
                }

                if (opcion != 3)
                {
                    Console.WriteLine("\nPresiona una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 3);
        }
    }
}