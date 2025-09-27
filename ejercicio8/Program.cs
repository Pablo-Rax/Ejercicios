using System;

// Clase Producto
class Producto
{
    private string nombre;
    private double precio;
    private int cantidad;

    // Constructor para inicializar los valores
    public Producto(string nombre, double precio, int cantidad)
    {
        this.nombre = nombre;
        this.precio = precio;
        this.cantidad = cantidad;
    }

    // Método para mostrar la información del producto
    public void MostrarInformacion()
    {
        Console.WriteLine($"Producto: {nombre}, Precio: ${precio}, Cantidad: {cantidad}");
    }
}

// Clase Estudiante
class Estudiante
{
    private string nombre;
    private double nota;

    // Constructor
    public Estudiante(string nombre, double nota)
    {
        this.nombre = nombre;
        this.nota = nota;
    }

    // Método MostrarInfo con solo el nombre
    public void MostrarInfo()
    {
        Console.WriteLine($"Nombre del estudiante: {nombre}");
    }

    // Sobrecarga de MostrarInfo con nombre y nota
    public void MostrarInfo(bool incluirNota)
    {
        if (incluirNota)
        {
            Console.WriteLine($"Nombre: {nombre}, Nota: {nota}");
        }
        else
        {
            Console.WriteLine($"Nombre: {nombre}");
        }
    }
}

// Clase Vehículo
class Vehiculo
{
    private string marca;
    private string modelo;
    private int? anio; // Nullable para manejar el caso donde no se proporciona el año

    // Constructor con marca y modelo
    public Vehiculo(string marca, string modelo)
    {
        this.marca = marca;
        this.modelo = modelo;
        this.anio = null;
    }

    // Constructor con marca, modelo y año
    public Vehiculo(string marca, string modelo, int anio)
    {
        this.marca = marca;
        this.modelo = modelo;
        this.anio = anio;
    }

    // Método para mostrar la información
    public void MostrarInformacion()
    {
        if (anio.HasValue)
        {
            Console.WriteLine($"Vehículo: {marca} {modelo}, Año: {anio}");
        }
        else
        {
            Console.WriteLine($"Vehículo: {marca} {modelo}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Ejercicio 1: Clase Producto
        Console.WriteLine("=== Ejercicio 1: Producto ===");
        Producto producto = new Producto("Laptop", 1200.50, 5);
        producto.MostrarInformacion();

        // Ejercicio 2: Clase Estudiante
        Console.WriteLine("\n=== Ejercicio 2: Estudiante ===");
        Estudiante estudiante = new Estudiante("Juan Pérez", 8.5);
        estudiante.MostrarInfo(); // Mostrar solo nombre
        estudiante.MostrarInfo(true); // Mostrar nombre y nota

        // Ejercicio 3: Clase Vehículo
        Console.WriteLine("\n=== Ejercicio 3: Vehículo ===");
        Vehiculo vehiculo1 = new Vehiculo("Toyota", "Corolla");
        Vehiculo vehiculo2 = new Vehiculo("Honda", "Civic", 2020);
        vehiculo1.MostrarInformacion();
        vehiculo2.MostrarInformacion();
    }
}