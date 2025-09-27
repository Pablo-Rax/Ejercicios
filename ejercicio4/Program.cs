using System;

class Program
{
    static void Main()
    {
        bool continuar = true;
        
        while (continuar)
        {
            Console.Clear();
            MostrarMenu();
            
            Console.Write("Seleccione un ejercicio (1-4) o 5 para salir: ");
            string opcion = Console.ReadLine();
            
            switch (opcion)
            {
                case "1":
                    EjercicioProducto();
                    break;
                case "2":
                    EjercicioAreaRectangulo();
                    break;
                case "3":
                    EjercicioParImpar();
                    break;
                case "4":
                    EjercicioProductoCompleto();
                    break;
                case "5":
                    continuar = false;
                    Console.WriteLine("¡Hasta pronto! 👋");
                    break;
                default:
                    Console.WriteLine("❌ Opción no válida. Intente nuevamente.");
                    break;
            }
            
            if (continuar && opcion != "5")
            {
                Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey();
            }
        }
    }
    
    static void MostrarMenu()
    {
        Console.WriteLine("🎯 EJERCICIOS CON MÉTODOS 🎯");
        Console.WriteLine("=============================");
        Console.WriteLine("1. Producto de dos números");
        Console.WriteLine("2. Área de un rectángulo");
        Console.WriteLine("3. Verificar par/impar");
        Console.WriteLine("4. Valor total de producto");
        Console.WriteLine("5. Salir");
        Console.WriteLine("=============================");
    }
    
    // ==================== EJERCICIO 1 ====================
    // Método que recibe dos valores y devuelve su producto
    static double CalcularProducto(double a, double b)
    {
        return a * b;
    }
    
    static void EjercicioProducto()
    {
        Console.WriteLine("\n=== PRODUCTO DE DOS NÚMEROS ===");
        
        double num1 = ObtenerNumeroDecimal("Ingrese el primer número: ");
        double num2 = ObtenerNumeroDecimal("Ingrese el segundo número: ");
        
        double producto = CalcularProducto(num1, num2);
        
        Console.WriteLine($"\n✅ El producto de {num1} × {num2} = {producto}");
    }
    
    // ==================== EJERCICIO 2 ====================
    // Método que calcula el área de un rectángulo
    static double CalcularAreaRectangulo(double ancho, double alto)
    {
        return ancho * alto;
    }
    
    static void EjercicioAreaRectangulo()
    {
        Console.WriteLine("\n=== ÁREA DE UN RECTÁNGULO ===");
        
        double ancho = ObtenerNumeroDecimalPositivo("Ingrese el ancho del rectángulo: ");
        double alto = ObtenerNumeroDecimalPositivo("Ingrese el alto del rectángulo: ");
        
        double area = CalcularAreaRectangulo(ancho, alto);
        
        Console.WriteLine($"\n📐 Área del rectángulo: {ancho} × {alto} = {area} unidades cuadradas");
        
        // Mostrar representación visual
        Console.WriteLine("\nRepresentación visual:");
        DibujarRectangulo((int)ancho, (int)alto);
    }
    
    // Método auxiliar para dibujar un rectángulo (versión simple)
    static void DibujarRectangulo(int ancho, int alto)
    {
        if (ancho > 0 && alto > 0 && ancho <= 20 && alto <= 10) // Límites para mejor visualización
        {
            for (int i = 0; i < alto; i++)
            {
                for (int j = 0; j < ancho; j++)
                {
                    Console.Write("█");
                }
                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine("(Representación no disponible para estas dimensiones)");
        }
    }
    
    // ==================== EJERCICIO 3 ====================
    // Método que verifica si un número es par o impar
    static string VerificarParImpar(int numero)
    {
        if (numero % 2 == 0)
        {
            return "PAR";
        }
        else
        {
            return "IMPAR";
        }
    }
    
    static void EjercicioParImpar()
    {
        Console.WriteLine("\n=== VERIFICAR PAR/IMPAR ===");
        
        int numero = ObtenerNumeroEntero("Ingrese un número entero: ");
        
        string resultado = VerificarParImpar(numero);
        
        Console.WriteLine($"\n🔢 El número {numero} es: {resultado}");
        
        // Información adicional
        Console.WriteLine($"\nℹ️  Números {resultado.ToLower()}es cercanos:");
        int inicio = Math.Max(0, numero - 5);
        for (int i = inicio; i <= numero + 5; i++)
        {
            if (VerificarParImpar(i) == resultado)
            {
                Console.Write($"{i} ");
            }
        }
        Console.WriteLine();
    }
    
    // ==================== EJERCICIO 4 ====================
    // Clase para representar un producto
    class Producto
    {
        public string Descripcion;
        public double Precio;
        public int Cantidad;
        
        // Método que calcula el valor total
        public double CalcularValorTotal()
        {
            return Precio * Cantidad;
        }
        
        // Método para mostrar información del producto
        public void MostrarInformacion()
        {
            double total = CalcularValorTotal();
            Console.WriteLine("\n📦 INFORMACIÓN DEL PRODUCTO");
            Console.WriteLine("┌────────────────────────────────────┐");
            Console.WriteLine($"│ 📝 Descripción: {Descripcion,-20} │");
            Console.WriteLine($"│ 💰 Precio unitario: ${Precio,-15:F2} │");
            Console.WriteLine($"│ 📊 Cantidad: {Cantidad,-22} │");
            Console.WriteLine($"│ 🎯 Valor total: ${total,-16:F2} │");
            Console.WriteLine("└────────────────────────────────────┘");
        }
    }
    
    static void EjercicioProductoCompleto()
    {
        Console.WriteLine("\n=== VALOR TOTAL DE PRODUCTO ===");
        
        Producto producto = new Producto();
        
        // Solicitar datos del producto
        Console.Write("Ingrese la descripción del producto: ");
        producto.Descripcion = Console.ReadLine();
        
        producto.Precio = ObtenerNumeroDecimalPositivo("Ingrese el precio unitario: $");
        producto.Cantidad = ObtenerNumeroEnteroPositivo("Ingrese la cantidad: ");
        
        // Mostrar resultados
        producto.MostrarInformacion();
        
        // Información adicional
        Console.WriteLine("\n💡 Información adicional:");
        Console.WriteLine($"Precio con IVA (16%): ${producto.CalcularValorTotal() * 1.16:F2}");
        Console.WriteLine($"Precio con descuento (10%): ${producto.CalcularValorTotal() * 0.9:F2}");
    }
    
    // ==================== MÉTODOS AUXILIARES ====================
    static double ObtenerNumeroDecimal(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (double.TryParse(Console.ReadLine(), out double numero))
            {
                return numero;
            }
            Console.WriteLine("❌ Error: Ingrese un número válido.");
        }
    }
    
    static double ObtenerNumeroDecimalPositivo(string mensaje)
    {
        while (true)
        {
            double numero = ObtenerNumeroDecimal(mensaje);
            if (numero >= 0)
            {
                return numero;
            }
            Console.WriteLine("❌ Error: El número debe ser positivo.");
        }
    }
    
    static int ObtenerNumeroEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int numero))
            {
                return numero;
            }
            Console.WriteLine("❌ Error: Ingrese un número entero válido.");
        }
    }
    
    static int ObtenerNumeroEnteroPositivo(string mensaje)
    {
        while (true)
        {
            int numero = ObtenerNumeroEntero(mensaje);
            if (numero >= 0)
            {
                return numero;
            }
            Console.WriteLine("❌ Error: El número debe ser positivo.");
        }
    }
}