using System;

class Program
{
    static void Main(string[] args)
    {
        // Ejercicio 1: División con manejo de excepción para división por cero
        try
        {
            Console.WriteLine("=== División de números ===");
            Console.Write("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            if (num2 == 0)
            {
                throw new DivideByZeroException("No se puede dividir por cero.");
            }

            double resultado = num1 / num2;
            Console.WriteLine($"El resultado de {num1} / {num2} = {resultado}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Por favor, ingrese un valor numérico válido.");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inesperado: {ex.Message}");
        }

        // Ejercicio 2: Validación de precio numérico y positivo
        try
        {
            Console.WriteLine("\n=== Validación de precio ===");
            Console.Write("Ingrese el precio del producto: ");
            string input = Console.ReadLine();

            // Intentar convertir el input a número
            if (!double.TryParse(input, out double precio))
            {
                throw new FormatException("El precio debe ser un valor numérico.");
            }

            // Validar que el precio sea positivo
            if (precio <= 0)
            {
                throw new ArgumentException("El precio debe ser un valor positivo mayor a cero.");
            }

            Console.WriteLine($"El precio ingresado es válido: ${precio}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inesperado: {ex.Message}");
        }
    }
}