using System;

class CalculadoraBasica
{
    static void Main()
    {
        bool continuar = true;
        
        while (continuar)
        {
            MostrarMenu();
            int opcion = ObtenerOpcion();
            
            if (opcion == 5)
            {
                continuar = false;
                Console.WriteLine("¡Gracias por usar la calculadora!");
                continue;
            }
            
            if (opcion >= 1 && opcion <= 4)
            {
                RealizarOperacion(opcion);
            }
            else
            {
                Console.WriteLine("❌ Opción no válida. Intente nuevamente.");
            }
            
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
    
    static void MostrarMenu()
    {
        Console.WriteLine("=== CALCULADORA BÁSICA ===");
        Console.WriteLine("1. Suma");
        Console.WriteLine("2. Resta");
        Console.WriteLine("3. Multiplicación");
        Console.WriteLine("4. División");
        Console.WriteLine("5. Salir");
        Console.WriteLine("==========================");
    }
    
    static int ObtenerOpcion()
    {
        Console.Write("Seleccione una opción (1-5): ");
        string entrada = Console.ReadLine();
        
        if (int.TryParse(entrada, out int opcion))
        {
            return opcion;
        }
        return 0; // Opción inválida
    }
    
    static void RealizarOperacion(int opcion)
    {
        Console.WriteLine("\n--- Ingrese los números ---");
        double num1 = ObtenerNumero("primero");
        double num2 = ObtenerNumero("segundo");
        
        double resultado = 0;
        string operador = "";
        bool operacionValida = true;
        
        switch (opcion)
        {
            case 1: // Suma
                resultado = num1 + num2;
                operador = "+";
                break;
                
            case 2: // Resta
                resultado = num1 - num2;
                operador = "-";
                break;
                
            case 3: // Multiplicación
                resultado = num1 * num2;
                operador = "×";
                break;
                
            case 4: // División
                if (num2 != 0)
                {
                    resultado = num1 / num2;
                    operador = "÷";
                }
                else
                {
                    Console.WriteLine("❌ Error: No se puede dividir entre cero.");
                    operacionValida = false;
                }
                break;
        }
        
        if (operacionValida)
        {
            Console.WriteLine($"\n🎯 RESULTADO: {num1} {operador} {num2} = {resultado}");
        }
    }
    
    static double ObtenerNumero(string orden)
    {
        while (true)
        {
            Console.Write($"Ingrese el {orden} número: ");
            string entrada = Console.ReadLine();
            
            if (double.TryParse(entrada, out double numero))
            {
                return numero;
            }
            else
            {
                Console.WriteLine("❌ Error: Por favor ingrese un número válido.");
            }
        }
    }
}