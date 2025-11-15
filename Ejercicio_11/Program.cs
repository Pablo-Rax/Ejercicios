using System;
using System.Collections.Generic;

// ===== SISTEMA COMPUTADORA =====

// Clases componentes para Computadora
public class Monitor
{
    public string Marca { get; set; }
    public string Resolucion { get; set; }
    
    public Monitor(string marca, string resolucion)
    {
        Marca = marca;
        Resolucion = resolucion;
    }
    
    public void MostrarInfo()
    {
        Console.WriteLine($"Monitor {Marca} - Resolución: {Resolucion}");
    }
}

public class Teclado
{
    public string Tipo { get; set; }
    public bool EsMecanico { get; set; }
    
    public Teclado(string tipo, bool esMecanico)
    {
        Tipo = tipo;
        EsMecanico = esMecanico;
    }
    
    public void MostrarInfo()
    {
        string tipoTeclado = EsMecanico ? "Mecánico" : "Membrana";
        Console.WriteLine($"Teclado {Tipo} - Tipo: {tipoTeclado}");
    }
}

public class Mouse
{
    public string Marca { get; set; }
    public int DPI { get; set; }
    
    public Mouse(string marca, int dpi)
    {
        Marca = marca;
        DPI = dpi;
    }
    
    public void MostrarInfo()
    {
        Console.WriteLine($"Mouse {Marca} - DPI: {DPI}");
    }
}

// Clase Computadora que usa composición
public class Computadora
{
    // COMPOSICIÓN: La computadora crea y posee estos componentes
    // Si la computadora se destruye, estos componentes también
    public Monitor Monitor { get; private set; }
    public Teclado Teclado { get; private set; }
    public Mouse Mouse { get; private set; }
    
    public Computadora(string marcaMonitor, string resolucion, 
                      string tipoTeclado, bool tecladoMecanico,
                      string marcaMouse, int dpiMouse)
    {
        // Creación de los componentes (composición)
        Monitor = new Monitor(marcaMonitor, resolucion);
        Teclado = new Teclado(tipoTeclado, tecladoMecanico);
        Mouse = new Mouse(marcaMouse, dpiMouse);
    }
    
    public void MostrarEspecificaciones()
    {
        Console.WriteLine("=== ESPECIFICACIONES DE LA COMPUTADORA ===");
        Monitor.MostrarInfo();
        Teclado.MostrarInfo();
        Mouse.MostrarInfo();
        Console.WriteLine();
    }
}

// ===== SISTEMA BIBLIOTECA =====

public class Libro
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    
    public Libro(string titulo, string autor)
    {
        Titulo = titulo;
        Autor = autor;
    }
    
    public void MostrarInfo()
    {
        Console.WriteLine($"Libro: '{Titulo}' - Autor: {Autor}");
    }
}

public class Estante
{
    // COMPOSICIÓN: El estante crea y posee su lista de libros
    // Si el estante se destruye, los libros también
    public int Numero { get; set; }
    private List<Libro> libros;
    
    public Estante(int numero)
    {
        Numero = numero;
        libros = new List<Libro>();
    }
    
    public void AgregarLibro(Libro libro)
    {
        libros.Add(libro);
        Console.WriteLine($"Libro '{libro.Titulo}' agregado al estante {Numero}");
    }
    
    public void MostrarContenido()
    {
        Console.WriteLine($"=== CONTENIDO DEL ESTANTE {Numero} ===");
        foreach (var libro in libros)
        {
            libro.MostrarInfo();
        }
        Console.WriteLine();
    }
    
    public int CantidadLibros()
    {
        return libros.Count;
    }
}

public class Bibliotecario
{
    public string Nombre { get; set; }
    
    // AGREGACIÓN: El bibliotecario usa estantes que existen independientemente
    // Si el bibliotecario se destruye, los estantes siguen existiendo
    private List<Estante> estantesAdministrados;
    
    public Bibliotecario(string nombre)
    {
        Nombre = nombre;
        estantesAdministrados = new List<Estante>();
    }
    
    public void AsignarEstante(Estante estante)
    {
        estantesAdministrados.Add(estante);
        Console.WriteLine($"Estante {estante.Numero} asignado al bibliotecario {Nombre}");
    }
    
    public void MostrarEstantesAdministrados()
    {
        Console.WriteLine($"=== ESTANTES ADMINISTRADOS POR {Nombre} ===");
        foreach (var estante in estantesAdministrados)
        {
            Console.WriteLine($"Estante {estante.Numero} - Libros: {estante.CantidadLibros()}");
        }
        Console.WriteLine();
    }
}

// ===== SISTEMA CASA =====

// Clase para composición
public class Habitacion
{
    public string Nombre { get; set; }
    public double MetrosCuadrados { get; set; }
    
    public Habitacion(string nombre, double metrosCuadrados)
    {
        Nombre = nombre;
        MetrosCuadrados = metrosCuadrados;
    }
    
    public void MostrarInfo()
    {
        Console.WriteLine($"Habitación: {Nombre} - {MetrosCuadrados}m²");
    }
}

// Clase para agregación
public class Mueble
{
    public string Tipo { get; set; }
    public string Material { get; set; }
    
    public Mueble(string tipo, string material)
    {
        Tipo = tipo;
        Material = material;
    }
    
    public void MostrarInfo()
    {
        Console.WriteLine($"Mueble: {Tipo} - Material: {Material}");
    }
}

public class Casa
{
    public string Direccion { get; set; }
    
    // COMPOSICIÓN: La casa crea y posee sus habitaciones
    // Si la casa se destruye, las habitaciones también
    private List<Habitacion> habitaciones;
    
    // AGREGACIÓN: La casa usa muebles que existen independientemente
    // Si la casa se destruye, los muebles siguen existiendo
    private List<Mueble> muebles;
    
    public Casa(string direccion)
    {
        Direccion = direccion;
        habitaciones = new List<Habitacion>();
        muebles = new List<Mueble>();
        
        // Crear habitaciones (composición)
        CrearHabitaciones();
    }
    
    private void CrearHabitaciones()
    {
        habitaciones.Add(new Habitacion("Sala", 20.5));
        habitaciones.Add(new Habitacion("Cocina", 15.0));
        habitaciones.Add(new Habitacion("Dormitorio Principal", 18.0));
        habitaciones.Add(new Habitacion("Baño", 8.0));
    }
    
    // Método para agregación
    public void AgregarMueble(Mueble mueble)
    {
        muebles.Add(mueble);
        Console.WriteLine($"Mueble {mueble.Tipo} agregado a la casa");
    }
    
    public void MostrarInformacion()
    {
        Console.WriteLine($"=== CASA EN {Direccion} ===");
        
        Console.WriteLine("\nHABITACIONES (Composición):");
        foreach (var habitacion in habitaciones)
        {
            habitacion.MostrarInfo();
        }
        
        Console.WriteLine("\nMUEBLES (Agregación):");
        foreach (var mueble in muebles)
        {
            mueble.MostrarInfo();
        }
        Console.WriteLine();
    }
}

// ===== PROGRAMA PRINCIPAL =====
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== DEMOSTRACIÓN DE COMPOSICIÓN Y AGREGACIÓN ===\n");
        
        // 1. SISTEMA COMPUTADORA (Composición)
        Console.WriteLine("1. SISTEMA COMPUTADORA - COMPOSICIÓN");
        Computadora miPC = new Computadora(
            "Samsung", "1920x1080",
            "QWERTY", false,
            "Logitech", 1600
        );
        miPC.MostrarEspecificaciones();
        
        // 2. SISTEMA BIBLIOTECA (Composición y Agregación)
        Console.WriteLine("2. SISTEMA BIBLIOTECA");
        
        // Crear estantes (composición con libros)
        Estante estante1 = new Estante(1);
        estante1.AgregarLibro(new Libro("Cien años de soledad", "Gabriel García Márquez"));
        estante1.AgregarLibro(new Libro("1984", "George Orwell"));
        
        Estante estante2 = new Estante(2);
        estante2.AgregarLibro(new Libro("El Quijote", "Miguel de Cervantes"));
        
        // Crear bibliotecario (agregación con estantes)
        Bibliotecario bibliotecario = new Bibliotecario("Ana García");
        bibliotecario.AsignarEstante(estante1);
        bibliotecario.AsignarEstante(estante2);
        
        bibliotecario.MostrarEstantesAdministrados();
        
        // 3. SISTEMA CASA (Composición y Agregación)
        Console.WriteLine("3. SISTEMA CASA - COMPOSICIÓN Y AGREGACIÓN");
        
        Casa miCasa = new Casa("Calle Principal 123");
        
        // Agregar muebles (agregación)
        miCasa.AgregarMueble(new Mueble("Sofá", "Cuero"));
        miCasa.AgregarMueble(new Mueble("Mesa", "Madera"));
        miCasa.AgregarMueble(new Mueble("Silla", "Metal"));
        
        miCasa.MostrarInformacion();
        
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}