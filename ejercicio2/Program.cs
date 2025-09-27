using System;

class MenuCalculadora
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            MostrarMenu();
            
            Console.Write("Seleccione una opción (1-5): ");
            string opcion = Console.ReadLine();
            
            if (opcion == "5")
            {
                Console.WriteLine("¡Hasta pronto!");
                break;
            }
            
            Console.WriteLine($"\nOpción seleccionada: {opcion}");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
    
    static void MostrarMenu()
    {
        Console.WriteLine("=== MENÚ CALCULADORA ===");
        Console.WriteLine("1. Suma");
        Console.WriteLine("2. Resta");
        Console.WriteLine("3. Multiplicación");
        Console.WriteLine("4. División");
        Console.WriteLine("5. Salir");
        Console.WriteLine("========================");
    }
}