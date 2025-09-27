using System;
using System.Collections.Generic;

// === Jerarquía de Vehículos ===
// Clase base: Vehiculo
abstract class Vehiculo
{
    protected string Marca { get; set; }
    protected string Modelo { get; set; }

    // Constructor
    public Vehiculo(string marca, string modelo)
    {
        Marca = marca;
        Modelo = modelo;
    }

    // Método virtual para mostrar información
    public virtual void MostrarInformacion()
    {
        Console.WriteLine($"Vehículo: {Marca} {Modelo}");
    }
}

// Clase derivada: Motocicleta
class Motocicleta : Vehiculo
{
    private int Cilindraje { get; set; }

    // Constructor
    public Motocicleta(string marca, string modelo, int cilindraje)
        : base(marca, modelo)
    {
        Cilindraje = cilindraje;
    }

    // Sobrescribir método MostrarInformacion
    public override void MostrarInformacion()
    {
        Console.WriteLine($"Motocicleta: {Marca} {Modelo}, Cilindraje: {Cilindraje}cc");
    }
}

// Clase derivada: Camion
class Camion : Vehiculo
{
    private double CapacidadCarga { get; set; }

    // Constructor
    public Camion(string marca, string modelo, double capacidadCarga)
        : base(marca, modelo)
    {
        CapacidadCarga = capacidadCarga;
    }

    // Sobrescribir método MostrarInformacion
    public override void MostrarInformacion()
    {
        Console.WriteLine($"Camión: {Marca} {Modelo}, Capacidad de Carga: {CapacidadCarga} toneladas");
    }
}

// === Jerarquía de Empleados ===
// Clase base: Empleado
abstract class Empleado
{
    protected string Nombre { get; set; }
    protected string Puesto { get; set; }
    protected List<string> Certificaciones { get; set; }

    // Constructor
    public Empleado(string nombre, string puesto, List<string> certificaciones)
    {
        Nombre = nombre;
        Puesto = puesto;
        Certificaciones = certificaciones ?? new List<string>();
    }

    // Método virtual para mostrar información
    public virtual void MostrarInformacion()
    {
        Console.WriteLine($"Nombre: {Nombre}, Puesto: {Puesto}");
        Console.WriteLine("Certificaciones: " + (Certificaciones.Count > 0 ? string.Join(", ", Certificaciones) : "Ninguna"));
    }
}

// Clase derivada: Gerente
class Gerente : Empleado
{
    private string Departamento { get; set; }

    // Constructor
    public Gerente(string nombre, string puesto, List<string> certificaciones, string departamento)
        : base(nombre, puesto, certificaciones)
    {
        Departamento = departamento;
    }

    // Sobrescribir método MostrarInformacion
    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"Departamento: {Departamento}");
    }
}

// Clase derivada: Programador
class Programador : Empleado
{
    private List<string> LenguajesProgramacion { get; set; }

    // Constructor
    public Programador(string nombre, string puesto, List<string> certificaciones, List<string> lenguajesProgramacion)
        : base(nombre, puesto, certificaciones)
    {
        LenguajesProgramacion = lenguajesProgramacion ?? new List<string>();
    }

    // Sobrescribir método MostrarInformacion
    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine("Lenguajes de Programación: " + (LenguajesProgramacion.Count > 0 ? string.Join(", ", LenguajesProgramacion) : "Ninguno"));
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Ejercicio 1: Jerarquía de Vehículos
        Console.WriteLine("=== Ejercicio 1: Jerarquía de Vehículos ===");
        Vehiculo motocicleta = new Motocicleta("Yamaha", "MT-07", 689);
        Vehiculo camion = new Camion("Volvo", "FH16", 25.5);

        motocicleta.MostrarInformacion();
        camion.MostrarInformacion();

        // Ejercicio 2: Jerarquía de Empleados
        Console.WriteLine("\n=== Ejercicio 2: Jerarquía de Empleados ===");
        Empleado gerente = new Gerente(
            "Ana López",
            "Gerente de Proyectos",
            new List<string> { "PMP", "Scrum Master" },
            "TI"
        );

        Empleado programador = new Programador(
            "Carlos Gómez",
            "Desarrollador Senior",
            new List<string> { "Microsoft Certified", "AWS Developer" },
            new List<string> { "C#", "Python", "JavaScript" }
        );

        gerente.MostrarInformacion();
        Console.WriteLine();
        programador.MostrarInformacion();
    }
}