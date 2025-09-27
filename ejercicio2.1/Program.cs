using System;

class EjerciciosCombinados
{
    static void Main()
    {
        bool continuar = true;
        
        while (continuar)
        {
            Console.Clear();
            MostrarMenuPrincipal();
            
            Console.Write("Seleccione un ejercicio (1-3) o 4 para salir: ");
            string opcion = Console.ReadLine();
            
            switch (opcion)
            {
                case "1":
                    EjercicioVotacion();
                    break;
                case "2":
                    EjercicioDiasSemana();
                    break;
                case "3":
                    EjercicioTablaMultiplicar();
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
    
    static void MostrarMenuPrincipal()
    {
        Console.WriteLine("🎯 EJERCICIOS COMBINADOS 🎯");
        Console.WriteLine("============================");
        Console.WriteLine("1. Verificar edad para votar");
        Console.WriteLine("2. Clasificar días de la semana");
        Console.WriteLine("3. Tabla de multiplicar del 7");
        Console.WriteLine("4. Salir");
        Console.WriteLine("============================");
    }
    
    // EJERCICIO 1: Verificar si puede votar
    static void EjercicioVotacion()
    {
        Console.WriteLine("\n=== VERIFICADOR DE EDAD PARA VOTAR ===");
        
        int edad = ObtenerNumero("Ingrese su edad: ");
        
        if (edad >= 18)
        {
            Console.WriteLine("✅ ¡Felicidades! Usted YA PUEDE VOTAR.");
        }
        else
        {
            int añosFaltantes = 18 - edad;
            Console.WriteLine($"❌ Aún NO PUEDE VOTAR. Le faltan {añosFaltantes} años.");
        }
    }
    
    // EJERCICIO 2: Verificar día de la semana
    static void EjercicioDiasSemana()
    {
        Console.WriteLine("\n=== CLASIFICADOR DE DÍAS DE LA SEMANA ===");
        
        Console.WriteLine("1. Lunes");
        Console.WriteLine("2. Martes");
        Console.WriteLine("3. Miércoles");
        Console.WriteLine("4. Jueves");
        Console.WriteLine("5. Viernes");
        Console.WriteLine("6. Sábado");
        Console.WriteLine("7. Domingo");
        
        int dia = ObtenerNumero("Ingrese el número del día (1-7): ", 1, 7);
        
        string nombreDia = "";
        string clasificacion = "";
        
        switch (dia)
        {
            case 1: 
                nombreDia = "Lunes";
                clasificacion = "INICIO DE SEMANA";
                break;
            case 2: 
                nombreDia = "Martes";
                clasificacion = "MEDIADOS DE SEMANA";
                break;
            case 3: 
                nombreDia = "Miércoles";
                clasificacion = "MEDIADOS DE SEMANA";
                break;
            case 4: 
                nombreDia = "Jueves";
                clasificacion = "MEDIADOS DE SEMANA";
                break;
            case 5: 
                nombreDia = "Viernes";
                clasificacion = "FIN DE SEMANA";
                break;
            case 6: 
                nombreDia = "Sábado";
                clasificacion = "FIN DE SEMANA";
                break;
            case 7: 
                nombreDia = "Domingo";
                clasificacion = "FIN DE SEMANA";
                break;
        }
        
        Console.WriteLine($"\n📅 Día seleccionado: {nombreDia}");
        Console.WriteLine($"🏷️  Clasificación: {clasificacion}");
        
        // Mostrar emoticon según clasificación
        string emoticon = clasificacion switch
        {
            "INICIO DE SEMANA" => "🌅",
            "MEDIADOS DE SEMANA" => "📊",
            "FIN DE SEMANA" => "🎉",
            _ => "❓"
        };
        
        Console.WriteLine($"{emoticon} ¡Que tenga un buen {nombreDia}!");
    }
    
    // EJERCICIO 3: Tabla de multiplicar del 7
    static void EjercicioTablaMultiplicar()
    {
        Console.WriteLine("\n=== TABLA DE MULTIPLICAR DEL 7 ===");
        Console.WriteLine("=================================");
        
        for (int i = 1; i <= 10; i++)
        {
            int resultado = 7 * i;
            Console.WriteLine($"7 × {i,2} = {resultado,2}");
        }
        
        Console.WriteLine("=================================");
        
        // Versión alternativa con while
        Console.WriteLine("\n--- Versión alternativa ---");
        int j = 1;
        while (j <= 10)
        {
            Console.WriteLine($"7 × {j} = {7 * j}");
            j++;
        }
    }
    
    // Métodos auxiliares para validación
    static int ObtenerNumero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int numero) && numero >= 0)
            {
                return numero;
            }
            Console.WriteLine("❌ Error: Ingrese un número válido.");
        }
    }
    
    static int ObtenerNumero(string mensaje, int min, int max)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int numero) && numero >= min && numero <= max)
            {
                return numero;
            }
            Console.WriteLine($"❌ Error: Ingrese un número entre {min} y {max}.");
        }
    }
}