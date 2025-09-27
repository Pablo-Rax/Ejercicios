using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // ==================== CLASE ESTUDIANTE PARA EJERCICIO 1 ====================
    class EstudianteNota
    {
        public string Nombre { get; set; }
        public int Nota { get; set; }
        
        public EstudianteNota(string nombre, int nota)
        {
            Nombre = nombre;
            Nota = nota;
        }
        
        public bool EstaAprobado()
        {
            return Nota >= 61;
        }
    }
    
    // ==================== CLASE ESTUDIANTE PARA EJERCICIO 2 ====================
    class EstudianteCompleto
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public double Estatura { get; set; } // en metros
        public string Carrera { get; set; }
        
        public EstudianteCompleto(string nombre, int edad, double estatura, string carrera)
        {
            Nombre = nombre;
            Edad = edad;
            Estatura = estatura;
            Carrera = carrera;
        }
        
        public bool EsMayorDeEdad()
        {
            return Edad >= 18;
        }
    }
    
    static void Main()
    {
        bool continuar = true;
        
        while (continuar)
        {
            Console.Clear();
            MostrarMenu();
            
            Console.Write("Seleccione un ejercicio (1-2) o 3 para salir: ");
            string opcion = Console.ReadLine();
            
            switch (opcion)
            {
                case "1":
                    EjercicioEstudiantesAprobadosLINQ();
                    break;
                case "2":
                    EjercicioEstudiantesFiltradosLINQ();
                    break;
                case "3":
                    continuar = false;
                    Console.WriteLine("¡Hasta pronto! 👋");
                    break;
                default:
                    Console.WriteLine("❌ Opción no válida. Intente nuevamente.");
                    break;
            }
            
            if (continuar && opcion != "3")
            {
                Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey();
            }
        }
    }
    
    static void MostrarMenu()
    {
        Console.WriteLine("🎯 EJERCICIOS CON LINQ 🎯");
        Console.WriteLine("==========================");
        Console.WriteLine("1. Estudiantes aprobados (nota ≥ 61)");
        Console.WriteLine("2. Estudiantes mayores de edad y >1.65m");
        Console.WriteLine("3. Salir");
        Console.WriteLine("==========================");
    }
    
    // ==================== EJERCICIO 1: Estudiantes aprobados con LINQ ====================
    static void EjercicioEstudiantesAprobadosLINQ()
    {
        Console.WriteLine("\n=== ESTUDIANTES APROBADOS CON LINQ (NOTA ≥ 61) ===");
        
        // Crear lista de estudiantes
        List<EstudianteNota> estudiantes = new List<EstudianteNota>
        {
            new EstudianteNota("Ana García", 85),
            new EstudianteNota("Luis Martínez", 45),
            new EstudianteNota("María López", 92),
            new EstudianteNota("Carlos Rodríguez", 61),
            new EstudianteNota("Sofía Hernández", 78),
            new EstudianteNota("Diego Pérez", 55),
            new EstudianteNota("Elena Castro", 88),
            new EstudianteNota("Javier Díaz", 59),
            new EstudianteNota("Laura Morales", 95),
            new EstudianteNota("Miguel Ruiz", 72),
            new EstudianteNota("Patricia Vargas", 61),
            new EstudianteNota("Roberto Silva", 38),
            new EstudianteNota("Isabel Mendoza", 89),
            new EstudianteNota("Fernando Castro", 65),
            new EstudianteNota("Gabriela Ríos", 91)
        };
        
        // Mostrar todos los estudiantes
        Console.WriteLine("\n📋 LISTA COMPLETA DE ESTUDIANTES:");
        Console.WriteLine("┌─────────────────────┬──────┬──────────┐");
        Console.WriteLine("│ Nombre              │ Nota │ Estado   │");
        Console.WriteLine("├─────────────────────┼──────┼──────────┤");
        
        foreach (var est in estudiantes)
        {
            string estado = est.EstaAprobado() ? "✅ Aprobado" : "❌ Reprobado";
            Console.WriteLine($"│ {est.Nombre,-19} │ {est.Nota,4} │ {estado,-8} │");
        }
        Console.WriteLine("└─────────────────────┴──────┴──────────┘");
        
        // ========== CONSULTAS LINQ ==========
        
        // 1. Consulta LINQ con sintaxis de consulta (Query Syntax)
        Console.WriteLine("\n🔍 CONSULTA LINQ (SINTAXIS DE CONSULTA):");
        var aprobadosQuery = from estudiante in estudiantes
                            where estudiante.Nota >= 61
                            orderby estudiante.Nota descending
                            select estudiante;
        
        MostrarEstudiantesAprobados(aprobadosQuery.ToList(), "Sintaxis de Consulta");
        
        // 2. Consulta LINQ con sintaxis de método (Method Syntax)
        Console.WriteLine("\n🔍 CONSULTA LINQ (SINTAXIS DE MÉTODO):");
        var aprobadosMethod = estudiantes
            .Where(e => e.Nota >= 61)
            .OrderByDescending(e => e.Nota)
            .ToList();
        
        MostrarEstudiantesAprobados(aprobadosMethod, "Sintaxis de Método");
        
        // 3. Consultas adicionales con LINQ
        Console.WriteLine("\n📊 ESTADÍSTICAS CON LINQ:");
        
        // Promedio de notas
        double promedioGeneral = estudiantes.Average(e => e.Nota);
        double promedioAprobados = aprobadosMethod.Average(e => e.Nota);
        
        // Conteos
        int totalEstudiantes = estudiantes.Count;
        int totalAprobados = aprobadosMethod.Count;
        int totalReprobados = totalEstudiantes - totalAprobados;
        
        // Notas extremas
        int notaMaxima = estudiantes.Max(e => e.Nota);
        int notaMinima = estudiantes.Min(e => e.Nota);
        int notaMaximaAprobados = aprobadosMethod.Max(e => e.Nota);
        int notaMinimaAprobados = aprobadosMethod.Min(e => e.Nota);
        
        Console.WriteLine($"   Promedio general: {promedioGeneral:F1}");
        Console.WriteLine($"   Promedio aprobados: {promedioAprobados:F1}");
        Console.WriteLine($"   Total estudiantes: {totalEstudiantes}");
        Console.WriteLine($"   Aprobados: {totalAprobados} ({totalAprobados * 100.0 / totalEstudiantes:F1}%)");
        Console.WriteLine($"   Reprobados: {totalReprobados} ({totalReprobados * 100.0 / totalEstudiantes:F1}%)");
        Console.WriteLine($"   Nota máxima: {notaMaxima}");
        Console.WriteLine($"   Nota mínima: {notaMinima}");
        Console.WriteLine($"   Nota mínima aprobados: {notaMinimaAprobados}");
        
        // 4. Consulta adicional: Estudiantes con nota excelente (≥ 90)
        var excelentes = estudiantes
            .Where(e => e.Nota >= 90)
            .OrderByDescending(e => e.Nota)
            .ToList();
        
        Console.WriteLine($"\n🏆 ESTUDIANTES EXCELENTES (Nota ≥ 90): {excelentes.Count} estudiantes");
        foreach (var est in excelentes)
        {
            Console.WriteLine($"   ★ {est.Nombre} - {est.Nota} puntos");
        }
    }
    
    static void MostrarEstudiantesAprobados(List<EstudianteNota> estudiantes, string tipoConsulta)
    {
        Console.WriteLine($"\n🎓 ESTUDIANTES APROBADOS - {tipoConsulta} ({estudiantes.Count} estudiantes):");
        Console.WriteLine("┌─────────────────────┬──────┬────────────┐");
        Console.WriteLine("│ Nombre              │ Nota │ Calificación│");
        Console.WriteLine("├─────────────────────┼──────┼────────────┤");
        
        foreach (var est in estudiantes)
        {
            string calificacion = est.Nota switch
            {
                >= 90 => "Excelente",
                >= 80 => "Muy Bueno",
                >= 70 => "Bueno",
                >= 61 => "Satisfactorio",
                _ => "Reprobado"
            };
            
            Console.WriteLine($"│ {est.Nombre,-19} │ {est.Nota,4} │ {calificacion,-10} │");
        }
        Console.WriteLine("└─────────────────────┴──────┴────────────┘");
    }
    
    // ==================== EJERCICIO 2: Estudiantes filtrados por edad y estatura ====================
    static void EjercicioEstudiantesFiltradosLINQ()
    {
        Console.WriteLine("\n=== ESTUDIANTES MAYORES DE EDAD Y >1.65m CON LINQ ===");
        
        // Crear lista de estudiantes completos
        List<EstudianteCompleto> estudiantes = new List<EstudianteCompleto>
        {
            new EstudianteCompleto("Ana García", 20, 1.68, "Ingeniería"),
            new EstudianteCompleto("Luis Martínez", 17, 1.70, "Medicina"),
            new EstudianteCompleto("María López", 22, 1.62, "Derecho"),
            new EstudianteCompleto("Carlos Rodríguez", 19, 1.75, "Administración"),
            new EstudianteCompleto("Sofía Hernández", 25, 1.71, "Psicología"),
            new EstudianteCompleto("Diego Pérez", 16, 1.80, "Arquitectura"),
            new EstudianteCompleto("Elena Castro", 21, 1.59, "Contabilidad"),
            new EstudianteCompleto("Javier Díaz", 18, 1.66, "Informática"),
            new EstudianteCompleto("Laura Morales", 23, 1.73, "Marketing"),
            new EstudianteCompleto("Miguel Ruiz", 17, 1.78, "Ingeniería"),
            new EstudianteCompleto("Patricia Vargas", 19, 1.64, "Medicina"),
            new EstudianteCompleto("Roberto Silva", 20, 1.69, "Derecho"),
            new EstudianteCompleto("Isabel Mendoza", 24, 1.67, "Administración"),
            new EstudianteCompleto("Fernando Castro", 17, 1.72, "Psicología"),
            new EstudianteCompleto("Gabriela Ríos", 18, 1.63, "Arquitectura")
        };
        
        // Mostrar todos los estudiantes
        Console.WriteLine("\n📋 LISTA COMPLETA DE ESTUDIANTES:");
        Console.WriteLine("┌─────────────────────┬──────┬──────────┬─────────────┐");
        Console.WriteLine("│ Nombre              │ Edad │ Estatura │ Carrera     │");
        Console.WriteLine("├─────────────────────┼──────┼──────────┼─────────────┤");
        
        foreach (var est in estudiantes)
        {
            string mayorEdad = est.EsMayorDeEdad() ? "✅ Mayor" : "❌ Menor";
            Console.WriteLine($"│ {est.Nombre,-19} │ {est.Edad,4} │ {est.Estatura,6:F2}m │ {est.Carrera,-11} │");
        }
        Console.WriteLine("└─────────────────────┴──────┴──────────┴─────────────┘");
        
        // ========== CONSULTAS LINQ COMBINADAS ==========
        
        // 1. Consulta LINQ: Mayores de edad Y más de 1.65m
        Console.WriteLine("\n🔍 CONSULTA LINQ: MAYORES DE EDAD Y >1.65m");
        
        var filtradosQuery = from estudiante in estudiantes
                            where estudiante.Edad >= 18 && estudiante.Estatura > 1.65
                            orderby estudiante.Edad descending, estudiante.Estatura descending
                            select estudiante;
        
        var filtradosMethod = estudiantes
            .Where(e => e.Edad >= 18 && e.Estatura > 1.65)
            .OrderByDescending(e => e.Edad)
            .ThenByDescending(e => e.Estatura)
            .ToList();
        
        MostrarEstudiantesFiltrados(filtradosMethod, "Mayores de edad y >1.65m");
        
        // 2. Consultas adicionales con diferentes criterios
        Console.WriteLine("\n🔍 CONSULTAS ADICIONALES CON LINQ:");
        
        // Estudiantes entre 18-22 años
        var jovenes = estudiantes
            .Where(e => e.Edad >= 18 && e.Edad <= 22)
            .OrderBy(e => e.Edad)
            .ToList();
        
        Console.WriteLine($"\n👥 ESTUDIANTES JÓVENES (18-22 años): {jovenes.Count} estudiantes");
        foreach (var est in jovenes)
        {
            Console.WriteLine($"   👤 {est.Nombre} - {est.Edad} años - {est.Estatura:F2}m - {est.Carrera}");
        }
        
        // Agrupar por carrera
        var porCarrera = estudiantes
            .GroupBy(e => e.Carrera)
            .OrderByDescending(g => g.Count())
            .ToList();
        
        Console.WriteLine("\n🎓 ESTUDIANTES POR CARRERA:");
        foreach (var grupo in porCarrera)
        {
            Console.WriteLine($"   📚 {grupo.Key}: {grupo.Count()} estudiantes");
            Console.WriteLine($"      Edad promedio: {grupo.Average(e => e.Edad):F1} años");
            Console.WriteLine($"      Estatura promedio: {grupo.Average(e => e.Estatura):F2}m");
        }
        
        // 3. Estadísticas generales
        Console.WriteLine("\n📊 ESTADÍSTICAS GENERALES:");
        Console.WriteLine($"   Total estudiantes: {estudiantes.Count}");
        Console.WriteLine($"   Mayores de edad: {estudiantes.Count(e => e.Edad >= 18)}");
        Console.WriteLine($"   Menores de edad: {estudiantes.Count(e => e.Edad < 18)}");
        Console.WriteLine($"   Estatura promedio: {estudiantes.Average(e => e.Estatura):F2}m");
        Console.WriteLine($"   Edad promedio: {estudiantes.Average(e => e.Edad):F1} años");
        Console.WriteLine($"   Estatura máxima: {estudiantes.Max(e => e.Estatura):F2}m");
        Console.WriteLine($"   Estatura mínima: {estudiantes.Min(e => e.Estatura):F2}m");
        
        // 4. Consulta compleja: Mayores de edad, >1.65m, agrupados por carrera
        var consultaCompleja = estudiantes
            .Where(e => e.Edad >= 18 && e.Estatura > 1.65)
            .GroupBy(e => e.Carrera)
            .Select(g => new
            {
                Carrera = g.Key,
                Cantidad = g.Count(),
                EdadPromedio = g.Average(e => e.Edad),
                EstaturaPromedio = g.Average(e => e.Estatura)
            })
            .OrderByDescending(x => x.Cantidad)
            .ToList();
        
        Console.WriteLine("\n🏆 RESUMEN POR CARRERA (Mayores de edad y >1.65m):");
        foreach (var item in consultaCompleja)
        {
            Console.WriteLine($"   🎯 {item.Carrera}: {item.Cantidad} estudiantes");
            Console.WriteLine($"      Edad promedio: {item.EdadPromedio:F1} años");
            Console.WriteLine($"      Estatura promedio: {item.EstaturaPromedio:F2}m");
        }
    }
    
    static void MostrarEstudiantesFiltrados(List<EstudianteCompleto> estudiantes, string criterio)
    {
        Console.WriteLine($"\n✅ ESTUDIANTES QUE CUMPLEN: {criterio} ({estudiantes.Count} estudiantes):");
        Console.WriteLine("┌─────────────────────┬──────┬──────────┬─────────────┐");
        Console.WriteLine("│ Nombre              │ Edad │ Estatura │ Carrera     │");
        Console.WriteLine("├─────────────────────┼──────┼──────────┼─────────────┤");
        
        foreach (var est in estudiantes)
        {
            Console.WriteLine($"│ {est.Nombre,-19} │ {est.Edad,4} │ {est.Estatura,6:F2}m │ {est.Carrera,-11} │");
        }
        Console.WriteLine("└─────────────────────┴──────┴──────────┴─────────────┘");
    }
}