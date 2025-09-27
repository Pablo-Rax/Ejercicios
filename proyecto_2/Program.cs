using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionAlmacen
{
    // Modelo para los artículos del almacén
    class Articulo //Representacion de cadad articulo
    {
        public int Codigo { get; set; }       // Identificador único
        public string Descripcion { get; set; } // Nombre o descripción
        public string Seccion { get; set; }     // Sección o categoría
        public decimal Costo { get; set; }      // Costo unitario
        public int Stock { get; set; }          // Cantidad disponible
    }

    class Programa
    {
        // Colección de artículos
        static List<Articulo> almacen = new List<Articulo>();
        // Contador de códigos
        static int siguienteCodigo = 1;

        static void Main(string[] args)  //CCorazaon del programa
        {
            while (true)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                if (opcion == "6") break; // Salir del bucle

                switch (opcion)
                {
                    case "1": AgregarArticulo(); break;
                    case "2": BuscarArticulos(); break;
                    case "3": EditarArticulo(); break;
                    case "4": BorrarArticulo(); break;
                    case "5": ReporteEstadistico(); break;
                    default: Console.WriteLine("Opción no válida."); break;
                }
            }
        }

        static void MostrarMenu() //Imprime el programa en la comsola
        {
            Console.WriteLine("\n=== GESTIÓN DE ALMACÉN ===");
            Console.WriteLine("1. Agregar artículo");
            Console.WriteLine("2. Buscar artículos");
            Console.WriteLine("3. Editar costos y stock");
            Console.WriteLine("4. Borrar artículo");
            Console.WriteLine("5. Ver reporte estadístico");
            Console.WriteLine("6. Salir");
            Console.Write("Elija una opción: ");
        }

        static void AgregarArticulo()  //Permite agregar un nuevo producto a la lista
        {
            Articulo a = new Articulo();
            a.Codigo = siguienteCodigo++;

            Console.Write("Descripción: ");
            a.Descripcion = Console.ReadLine();
            Console.Write("Sección: ");
            a.Seccion = Console.ReadLine();
            Console.Write("Costo: ");
            a.Costo = decimal.Parse(Console.ReadLine());
            Console.Write("Stock: ");
            a.Stock = int.Parse(Console.ReadLine());

            almacen.Add(a);
            Console.WriteLine("Artículo agregado correctamente.");
        }

        static void BuscarArticulos() //Permite buscar un producto
        {
            Console.WriteLine("Buscar por: 1) Descripción  2) Sección");
            string criterio = Console.ReadLine();
            Console.Write("Ingrese término: ");
            string texto = Console.ReadLine().ToLower();

            IEnumerable<Articulo> lista;

            if (criterio == "1")
                lista = almacen.Where(x => x.Descripcion.ToLower().Contains(texto));
            else
                lista = almacen.Where(x => x.Seccion.ToLower().Contains(texto));

            Console.WriteLine("\nResultados:");
            foreach (var a in lista)
            {
                Console.WriteLine($"Cod:{a.Codigo} - {a.Descripcion} | Sec:{a.Seccion} | Costo:{a.Costo} | Stock:{a.Stock}");
            }
        }

        static void EditarArticulo() //Permite modificar un producto
        {
            Console.Write("Ingrese código del artículo a editar: ");
            int cod = int.Parse(Console.ReadLine());

            var a = almacen.FirstOrDefault(x => x.Codigo == cod);
            if (a != null)
            {
                Console.Write("Nuevo costo: ");
                a.Costo = decimal.Parse(Console.ReadLine());
                Console.Write("Nuevo stock: ");
                a.Stock = int.Parse(Console.ReadLine());
                Console.WriteLine("Artículo actualizado.");
            }
            else Console.WriteLine("Artículo no encontrado.");
        }

        static void BorrarArticulo() //Permite eliminar un producto
        {
            Console.Write("Ingrese código del artículo a borrar: ");
            int cod = int.Parse(Console.ReadLine());

            var a = almacen.FirstOrDefault(x => x.Codigo == cod);
            if (a != null)
            {
                almacen.Remove(a);
                Console.WriteLine("Artículo eliminado.");
            }
            else Console.WriteLine("Artículo no encontrado.");
        }

        static void ReporteEstadistico()
        {
            if (almacen.Count == 0)
            {
                Console.WriteLine("No hay artículos en el almacén.");
                return;
            }

            decimal valorTotal = almacen.Sum(x => x.Costo * x.Stock);
            decimal costoPromedio = almacen.Average(x => x.Costo);
            int cantidadTotal = almacen.Sum(x => x.Stock);

            Console.WriteLine("\n--- Reporte Estadístico ---");
            Console.WriteLine($"Cantidad total de artículos: {cantidadTotal}");
            Console.WriteLine($"Costo promedio: {costoPromedio:C}");
            Console.WriteLine($"Valor total en almacén: {valorTotal:C}");
        }
    }
}