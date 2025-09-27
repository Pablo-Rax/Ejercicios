using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // ==================== CLASE PRODUCTO ====================
    class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        
        public Producto(string nombre, double precio)
        {
            Nombre = nombre;
            Precio = precio;
        }
        
        public void MostrarInfo()
        {
            Console.WriteLine($"  📦 {Nombre} - Q{Precio:F2}");
        }
    }
    
    // ==================== CLASE ESTUDIANTE ====================
    class Estudiante
    {
        public string Nombre { get; set; }
        public int Nota { get; set; }
        
        public Estudiante(string nombre, int nota)
        {
            Nombre = nombre;
            Nota = nota;
        }
        
        public bool EstaAprobado()
        {
            return Nota >= 61;
        }
        
        public void MostrarInfo()
        {
            string estado = EstaAprobado() ? "✅ APROBADO" : "❌ REPROBADO";
            Console.WriteLine($"  👨‍🎓 {Nombre} - Nota: {Nota} - {estado}");
        }
    }
    
    static void Main()
    {
        bool continuar = true;
        
        while (continuar)
        {
            Console.Clear();
            MostrarMenu();
            
            Console.Write("Seleccione un ejercicio (1-3) o 4 para salir: ");
            string opcion = Console.ReadLine();
            
            switch (opcion)
            {
                case "1":
                    EjercicioListaProductos();
                    break;
                case "2":
                    EjercicioProductosCaros();
                    break;
                case "3":
                    EjercicioEstudiantes();
                    break;
                case "4":
                    continuar = false;
                    Console.WriteLine("¡Hasta pronto! 👋");
                    break;
                default:
                    Console.WriteLine("❌ Opción no válida. Intente nuevamente.");
                    break;
            }
            
            if (continuar && opcion != "4")
            {
                Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey();
            }
        }
    }
    
    static void MostrarMenu()
    {
        Console.WriteLine("🎯 EJERCICIOS CON LISTAS 🎯");
        Console.WriteLine("============================");
        Console.WriteLine("1. Buscar producto en lista");
        Console.WriteLine("2. Productos que cuestan más de Q100");
        Console.WriteLine("3. Estudiantes aprobados y promedio");
        Console.WriteLine("4. Salir");
        Console.WriteLine("============================");
    }
    
    // ==================== EJERCICIO 1: Buscar producto con .Find() ====================
    static void EjercicioListaProductos()
    {
        Console.WriteLine("\n=== BUSCAR PRODUCTO EN LISTA ===");
        
        // Crear lista de productos
        List<string> productos = new List<string>
        {
            "Laptop", "Mouse", "Teclado", "Monitor", "Tablet",
            "Smartphone", "Auriculares", "Impresora", "Router", "Webcam"
        };
        
        // Mostrar productos disponibles
        Console.WriteLine("\n🛒 PRODUCTOS DISPONIBLES:");
        for (int i = 0; i < productos.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {productos[i]}");
        }
        
        // Solicitar producto a buscar
        Console.Write("\n🔍 Ingrese el nombre del producto a buscar: ");
        string productoBuscado = Console.ReadLine();
        
        // Buscar con .Find() - versión case insensitive
        string productoEncontrado = productos.Find(p => 
            p.Equals(productoBuscado, StringComparison.OrdinalIgnoreCase));
        
        // Mostrar resultado
        if (productoEncontrado != null)
        {
            Console.WriteLine($"\n✅ ¡Producto encontrado! '{productoEncontrado}' está disponible.");
            
            // Mostrar posición en la lista
            int indice = productos.FindIndex(p => 
                p.Equals(productoBuscado, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"📋 Posición en la lista: {indice + 1} de {productos.Count}");
        }
        else
        {
            Console.WriteLine($"\n❌ Producto '{productoBuscado}' no encontrado.");
            
            // Sugerir productos similares
            var productosSimilares = productos.Where(p => 
                p.ToLower().Contains(productoBuscado.ToLower())).ToList();
            
            if (productosSimilares.Any())
            {
                Console.WriteLine("💡 Productos similares disponibles:");
                foreach (var producto in productosSimilares)
                {
                    Console.WriteLine($"   - {producto}");
                }
            }
        }
    }
    
    // ==================== EJERCICIO 2: Productos que cuestan más de Q100 ====================
    static void EjercicioProductosCaros()
    {
        Console.WriteLine("\n=== PRODUCTOS QUE CUESTAN MÁS DE Q100 ===");
        
        // Crear lista de objetos Producto
        List<Producto> productos = new List<Producto>
        {
            new Producto("Laptop Gamer", 4500.00),
            new Producto("Mouse Inalámbrico", 85.50),
            new Producto("Teclado Mecánico", 350.00),
            new Producto("Monitor 24\"", 1200.00),
            new Producto("Tablet", 550.00),
            new Producto("Smartphone", 2800.00),
            new Producto("Auriculares Bluetooth", 75.00),
            new Producto("Impresora Laser", 1800.00),
            new Producto("Router WiFi", 95.00),
            new Producto("Webcam 4K", 450.00)
        };
        
        // Mostrar todos los productos
        Console.WriteLine("\n🛍️  LISTA COMPLETA DE PRODUCTOS:");
        foreach (var producto in productos)
        {
            producto.MostrarInfo();
        }
        
        // Filtrar productos que cuestan más de Q100 usando .FindAll()
        List<Producto> productosCaros = productos.FindAll(p => p.Precio > 100);
        
        Console.WriteLine($"\n💎 PRODUCTOS QUE CUESTAN MÁS DE Q100.00 ({productosCaros.Count} productos):");
        
        if (productosCaros.Any())
        {
            // Ordenar por precio descendente
            productosCaros = productosCaros.OrderByDescending(p => p.Precio).ToList();
            
            foreach (var producto in productosCaros)
            {
                producto.MostrarInfo();
            }
            
            // Estadísticas
            double precioPromedio = productosCaros.Average(p => p.Precio);
            double precioMaximo = productosCaros.Max(p => p.Precio);
            double precioMinimo = productosCaros.Min(p => p.Precio);
            
            Console.WriteLine($"\n📊 ESTADÍSTICAS DE PRODUCTOS CAROS:");
            Console.WriteLine($"   Precio promedio: Q{precioPromedio:F2}");
            Console.WriteLine($"   Precio más alto: Q{precioMaximo:F2}");
            Console.WriteLine($"   Precio más bajo: Q{precioMinimo:F2}");
        }
        else
        {
            Console.WriteLine("   No hay productos que cuesten más de Q100.00");
        }
    }
    
    // ==================== EJERCICIO 3: Estudiantes aprobados y promedio ====================
    static void EjercicioEstudiantes()
    {
        Console.WriteLine("\n=== ESTUDIANTES APROBADOS Y PROMEDIO ===");
        
        // Crear lista de estudiantes
        List<Estudiante> estudiantes = new List<Estudiante>
        {
            new Estudiante("Ana García", 85),
            new Estudiante("Luis Martínez", 45),
            new Estudiante("María López", 92),
            new Estudiante("Carlos Rodríguez", 61),
            new Estudiante("Sofía Hernández", 78),
            new Estudiante("Diego Pérez", 55),
            new Estudiante("Elena Castro", 88),
            new Estudiante("Javier Díaz", 59),
            new Estudiante("Laura Morales", 95),
            new Estudiante("Miguel Ruiz", 72)
        };
        
        // Mostrar todos los estudiantes
        Console.WriteLine("\n👥 LISTA COMPLETA DE ESTUDIANTES:");
        foreach (var estudiante in estudiantes)
        {
            estudiante.MostrarInfo();
        }
        
        // Filtrar estudiantes aprobados (nota ≥ 61)
        List<Estudiante> estudiantesAprobados = estudiantes.FindAll(e => e.EstaAprobado());
        
        Console.WriteLine($"\n🎓 ESTUDIANTES APROBADOS ({estudiantesAprobados.Count} de {estudiantes.Count}):");
        
        if (estudiantesAprobados.Any())
        {
            // Ordenar por nota descendente
            estudiantesAprobados = estudiantesAprobados.OrderByDescending(e => e.Nota).ToList();
            
            foreach (var estudiante in estudiantesAprobados)
            {
                estudiante.MostrarInfo();
            }
        }
        else
        {
            Console.WriteLine("   No hay estudiantes aprobados");
        }
        
        // Calcular promedio general
        double promedioGeneral = estudiantes.Average(e => e.Nota);
        int notaMaxima = estudiantes.Max(e => e.Nota);
        int notaMinima = estudiantes.Min(e => e.Nota);
        
        Console.WriteLine($"\n📊 ESTADÍSTICAS GENERALES:");
        Console.WriteLine($"   Promedio general: {promedioGeneral:F1}");
        Console.WriteLine($"   Nota más alta: {notaMaxima}");
        Console.WriteLine($"   Nota más baja: {notaMinima}");
        Console.WriteLine($"   Total de estudiantes: {estudiantes.Count}");
        Console.WriteLine($"   Aprobados: {estudiantesAprobados.Count}");
        Console.WriteLine($"   Reprobados: {estudiantes.Count - estudiantesAprobados.Count}");
        
        // Porcentajes
        double porcentajeAprobados = (double)estudiantesAprobados.Count / estudiantes.Count * 100;
        Console.WriteLine($"   Porcentaje de aprobados: {porcentajeAprobados:F1}%");
    }
}