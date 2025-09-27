using System;
using System.Collections.Generic;

// === Ejercicio 1: Clase abstracta Figura ===
abstract class Figura
{
    // Método abstracto para calcular el área
    public abstract double CalcularArea();
}

// Clase derivada: Circulo
class Circulo : Figura
{
    private double Radio { get; set; }

    // Constructor
    public Circulo(double radio)
    {
        Radio = radio;
    }

    // Implementación del método CalcularArea
    public override double CalcularArea()
    {
        return Math.PI * Radio * Radio;
    }
}

// Clase derivada: Rectangulo
class Rectangulo : Figura
{
    private double Ancho { get; set; }
    private double Alto { get; set; }

    // Constructor
    public Rectangulo(double ancho, double alto)
    {
        Ancho = ancho;
        Alto = alto;
    }

    // Implementación del método CalcularArea
    public override double CalcularArea()
    {
        return Ancho * Alto;
    }
}

// === Ejercicio 2: Clase base con método virtual y polimorfismo ===
class Animal
{
    protected string Nombre { get; set; }

    // Constructor
    public Animal(string nombre)
    {
        Nombre = nombre;
    }

    // Método virtual
    public virtual string HacerSonido()
    {
        return $"{Nombre} hace un sonido genérico.";
    }
}

// Clase derivada: Perro
class Perro : Animal
{
    public Perro(string nombre) : base(nombre) { }

    // Sobrescribir método HacerSonido
    public override string HacerSonido()
    {
        return $"{Nombre} dice: ¡Guau!";
    }
}

// Clase derivada: Gato
class Gato : Animal
{
    public Gato(string nombre) : base(nombre) { }

    // Sobrescribir método HacerSonido
    public override string HacerSonido()
    {
        return $"{Nombre} dice: ¡Miau!";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Ejercicio 1: Clase abstracta Figura
        Console.WriteLine("=== Ejercicio 1: Clase abstracta Figura ===");
        Figura circulo = new Circulo(5.0);
        Figura rectangulo = new Rectangulo(4.0, 6.0);

        Console.WriteLine($"Área del círculo: {circulo.CalcularArea():F2} unidades cuadradas");
        Console.WriteLine($"Área del rectángulo: {rectangulo.CalcularArea():F2} unidades cuadradas");

        // Ejercicio 2: Polimorfismo con clase base Animal
        Console.WriteLine("\n=== Ejercicio 2: Polimorfismo con Animal ===");
        List<Animal> animales = new List<Animal>
        {
            new Perro("Rex"),
            new Gato("Luna"),
            new Perro("Max"),
            new Gato("Michi")
        };

        // Demostrar polimorfismo
        foreach (Animal animal in animales)
        {
            Console.WriteLine(animal.HacerSonido());
        }
    }
}