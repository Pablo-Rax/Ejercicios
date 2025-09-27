using System;

class Libro
{
    // Atributos privados con propiedades
    private string titulo;
    private string autor;
    private int anioPublicacion;
    private string genero;
    private int numeroPaginas;
    
    // Propiedades públicas
    public string Titulo
    {
        get { return titulo; }
        set { titulo = !string.IsNullOrWhiteSpace(value) ? value : "Desconocido"; }
    }
    
    public string Autor
    {
        get { return autor; }
        set { autor = !string.IsNullOrWhiteSpace(value) ? value : "Anónimo"; }
    }
    
    public int AnioPublicacion
    {
        get { return anioPublicacion; }
        set { anioPublicacion = (value > 0 && value <= DateTime.Now.Year) ? value : DateTime.Now.Year; }
    }
    
    public string Genero
    {
        get { return genero; }
        set { genero = !string.IsNullOrWhiteSpace(value) ? value : "Sin género"; }
    }
    
    public int NumeroPaginas
    {
        get { return numeroPaginas; }
        set { numeroPaginas = value > 0 ? value : 1; }
    }
    
    // Constructor por defecto
    public Libro() { }
    
    // Constructor con parámetros
    public Libro(string titulo, string autor, int anio, string genero, int paginas)
    {
        Titulo = titulo;
        Autor = autor;
        AnioPublicacion = anio;
        Genero = genero;
        NumeroPaginas = paginas;
    }
    
    // Método para mostrar todos los datos
    public void MostrarDatos()
    {
        Console.WriteLine("\n📖 INFORMACIÓN DEL LIBRO 📖");
        Console.WriteLine("┌────────────────────────────────────┐");
        Console.WriteLine($"│ 📚 Título: {Titulo,-25} │");
        Console.WriteLine($"│ ✍️  Autor: {Autor,-26} │");
        Console.WriteLine($"│ 📅 Año: {AnioPublicacion,-28} │");
        Console.WriteLine($"│ 🏷️  Género: {Genero,-26} │");
        Console.WriteLine($"│ 📄 Páginas: {NumeroPaginas,-25} │");
        Console.WriteLine("└────────────────────────────────────┘");
    }
    
    // Método adicional para mostrar información resumida
    public void MostrarResumen()
    {
        Console.WriteLine($"\"{Titulo}\" por {Autor} ({AnioPublicacion})");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("🎯 REGISTRO DE LIBROS 🎯");
        Console.WriteLine("========================");
        
        // Crear un libro solicitando datos al usuario
        Libro libro1 = CrearLibroDesdeEntrada();
        
        // Mostrar la información completa
        libro1.MostrarDatos();
        
        // Mostrar resumen
        Console.Write("\nResumen: ");
        libro1.MostrarResumen();
        
        // Ejemplo con constructor parametrizado
        Console.WriteLine("\n\n--- Libro predefinido ---");
        Libro libro2 = new Libro("Cien años de soledad", "Gabriel García Márquez", 1967, "Realismo mágico", 471);
        libro2.MostrarDatos();
    }
    
    static Libro CrearLibroDesdeEntrada()
    {
        Libro libro = new Libro();
        
        Console.Write("Ingrese el título del libro: ");
        libro.Titulo = Console.ReadLine();
        
        Console.Write("Ingrese el autor del libro: ");
        libro.Autor = Console.ReadLine();
        
        libro.AnioPublicacion = ObtenerNumero("el año de publicación", 1450, DateTime.Now.Year);
        libro.NumeroPaginas = ObtenerNumero("el número de páginas", 1, 5000);
        
        Console.Write("Ingrese el género del libro: ");
        libro.Genero = Console.ReadLine();
        
        return libro;
    }
    
    static int ObtenerNumero(string descripcion, int min, int max)
    {
        while (true)
        {
            Console.Write($"Ingrese {descripcion} ({min}-{max}): ");
            if (int.TryParse(Console.ReadLine(), out int numero) && numero >= min && numero <= max)
            {
                return numero;
            }
            Console.WriteLine($"❌ Error: Ingrese un número válido entre {min} y {max}.");
        }
    }
}