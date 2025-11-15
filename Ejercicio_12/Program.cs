using System;
using System.Collections.Generic;

// ===== EJERCICIO 1: GESTIÓN DE FIGURAS GEOMÉTRICAS =====

public class Figura
{
    public virtual double CalcularArea()
    {
        Console.WriteLine("Calculando área de una figura genérica...");
        return 0;
    }
    
    public virtual void MostrarInformacion()
    {
        Console.WriteLine("Figura geométrica");
    }
}

public class Triangulo : Figura
{
    public double Base { get; set; }
    public double Altura { get; set; }
    
    public Triangulo(double baseTriangulo, double altura)
    {
        Base = baseTriangulo;
        Altura = altura;
    }
    
    public override double CalcularArea()
    {
        return (Base * Altura) / 2;
    }
    
    public override void MostrarInformacion()
    {
        Console.WriteLine($"Triángulo - Base: {Base}, Altura: {Altura}");
        Console.WriteLine($"Área: {CalcularArea():F2}");
    }
}

public class Rectangulo : Figura
{
    public double Largo { get; set; }
    public double Ancho { get; set; }
    
    public Rectangulo(double largo, double ancho)
    {
        Largo = largo;
        Ancho = ancho;
    }
    
    public override double CalcularArea()
    {
        return Largo * Ancho;
    }
    
    public override void MostrarInformacion()
    {
        Console.WriteLine($"Rectángulo - Largo: {Largo}, Ancho: {Ancho}");
        Console.WriteLine($"Área: {CalcularArea():F2}");
    }
}

public class Circulo : Figura
{
    public double Radio { get; set; }
    private const double PI = 3.141592653589793;
    
    public Circulo(double radio)
    {
        Radio = radio;
    }
    
    public override double CalcularArea()
    {
        return PI * Radio * Radio;
    }
    
    public override void MostrarInformacion()
    {
        Console.WriteLine($"Círculo - Radio: {Radio}");
        Console.WriteLine($"Área: {CalcularArea():F2}");
    }
}

// ===== EJERCICIO 2: CATÁLOGO DE PRODUCTOS =====

public class Producto
{
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    
    public Producto(string nombre, decimal precio)
    {
        Nombre = nombre;
        Precio = precio;
    }
    
    public virtual void MostrarDescripcion()
    {
        Console.WriteLine($"Producto: {Nombre}");
        Console.WriteLine($"Precio: ${Precio}");
    }
    
    public virtual string ObtenerTipo()
    {
        return "Producto general";
    }
}

public class Electronico : Producto
{
    public string Marca { get; set; }
    public int GarantiaMeses { get; set; }
    
    public Electronico(string nombre, decimal precio, string marca, int garantia) 
        : base(nombre, precio)
    {
        Marca = marca;
        GarantiaMeses = garantia;
    }
    
    public override void MostrarDescripcion()
    {
        Console.WriteLine($"🖥️  PRODUCTO ELECTRÓNICO");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Marca: {Marca}");
        Console.WriteLine($"Precio: ${Precio}");
        Console.WriteLine($"Garantía: {GarantiaMeses} meses");
        Console.WriteLine($"Características: Tecnología avanzada y conectividad");
    }
    
    public override string ObtenerTipo()
    {
        return "Electrónico";
    }
}

public class Alimento : Producto
{
    public DateTime FechaCaducidad { get; set; }
    public string TipoAlimento { get; set; }
    
    public Alimento(string nombre, decimal precio, DateTime fechaCaducidad, string tipoAlimento) 
        : base(nombre, precio)
    {
        FechaCaducidad = fechaCaducidad;
        TipoAlimento = tipoAlimento;
    }
    
    public override void MostrarDescripcion()
    {
        Console.WriteLine($"🍎 PRODUCTO ALIMENTICIO");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Precio: ${Precio}");
        Console.WriteLine($"Tipo: {TipoAlimento}");
        Console.WriteLine($"Fecha de caducidad: {FechaCaducidad:dd/MM/yyyy}");
        Console.WriteLine($"Características: Producto fresco y nutritivo");
    }
    
    public override string ObtenerTipo()
    {
        return "Alimento";
    }
}

public class Ropa : Producto
{
    public string Talla { get; set; }
    public string Material { get; set; }
    public string Color { get; set; }
    
    public Ropa(string nombre, decimal precio, string talla, string material, string color) 
        : base(nombre, precio)
    {
        Talla = talla;
        Material = material;
        Color = color;
    }
    
    public override void MostrarDescripcion()
    {
        Console.WriteLine($"👕 PRODUCTO DE ROPA");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Precio: ${Precio}");
        Console.WriteLine($"Talla: {Talla}");
        Console.WriteLine($"Material: {Material}");
        Console.WriteLine($"Color: {Color}");
        Console.WriteLine($"Características: Diseño cómodo y estilo moderno");
    }
    
    public override string ObtenerTipo()
    {
        return "Ropa";
    }
}

// ===== EJERCICIO 3: SISTEMA DE PAGOS =====

public class Pago
{
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public string Concepto { get; set; }
    
    public Pago(decimal monto, DateTime fecha, string concepto)
    {
        Monto = monto;
        Fecha = fecha;
        Concepto = concepto;
    }
    
    public virtual bool ValidarPago()
    {
        if (Monto <= 0)
        {
            Console.WriteLine("Error: El monto debe ser mayor a 0");
            return false;
        }
        
        if (string.IsNullOrEmpty(Concepto))
        {
            Console.WriteLine("Error: El concepto no puede estar vacío");
            return false;
        }
        
        return true;
    }
    
    public virtual void Procesar()
    {
        Console.WriteLine("Procesando pago genérico...");
        if (ValidarPago())
        {
            Console.WriteLine($"Pago de ${Monto} procesado correctamente");
        }
        else
        {
            Console.WriteLine("Error en la validación del pago");
        }
    }
    
    public virtual void Confirmar()
    {
        Console.WriteLine("Pago confirmado genéricamente");
    }
}

public class PagoEfectivo : Pago
{
    public decimal Cambio { get; set; }
    
    public PagoEfectivo(decimal monto, DateTime fecha, string concepto, decimal cambio) 
        : base(monto, fecha, concepto)
    {
        Cambio = cambio;
    }
    
    public override bool ValidarPago()
    {
        if (!base.ValidarPago())
            return false;
            
        if (Cambio < 0)
        {
            Console.WriteLine("Error: El cambio no puede ser negativo");
            return false;
        }
        
        Console.WriteLine("✓ Validación de pago en efectivo exitosa");
        return true;
    }
    
    public override void Procesar()
    {
        Console.WriteLine("💵 PROCESANDO PAGO EN EFECTIVO");
        Console.WriteLine($"Monto: ${Monto}");
        Console.WriteLine($"Cambio: ${Cambio}");
        Console.WriteLine($"Concepto: {Concepto}");
        
        if (ValidarPago())
        {
            Console.WriteLine("✅ Pago en efectivo procesado exitosamente");
            Console.WriteLine("💰 Entregando comprobante...");
        }
        else
        {
            Console.WriteLine("❌ Error al procesar pago en efectivo");
        }
    }
    
    public override void Confirmar()
    {
        Console.WriteLine($"✅ Pago en efectivo confirmado - ${Monto} recibido");
    }
}

public class PagoTarjeta : Pago
{
    public string NumeroTarjeta { get; set; }
    public string TipoTarjeta { get; set; }
    public int MesVencimiento { get; set; }
    public int AnioVencimiento { get; set; }
    
    public PagoTarjeta(decimal monto, DateTime fecha, string concepto, 
                      string numeroTarjeta, string tipoTarjeta, int mesVencimiento, int anioVencimiento) 
        : base(monto, fecha, concepto)
    {
        NumeroTarjeta = numeroTarjeta;
        TipoTarjeta = tipoTarjeta;
        MesVencimiento = mesVencimiento;
        AnioVencimiento = anioVencimiento;
    }
    
    public override bool ValidarPago()
    {
        if (!base.ValidarPago())
            return false;
            
        if (string.IsNullOrEmpty(NumeroTarjeta) || NumeroTarjeta.Length != 16)
        {
            Console.WriteLine("Error: Número de tarjeta inválido");
            return false;
        }
        
        if (DateTime.Now.Year > AnioVencimiento || 
           (DateTime.Now.Year == AnioVencimiento && DateTime.Now.Month > MesVencimiento))
        {
            Console.WriteLine("Error: Tarjeta vencida");
            return false;
        }
        
        Console.WriteLine("✓ Validación de tarjeta exitosa");
        return true;
    }
    
    public override void Procesar()
    {
        Console.WriteLine("💳 PROCESANDO PAGO CON TARJETA");
        Console.WriteLine($"Monto: ${Monto}");
        Console.WriteLine($"Tarjeta: {TipoTarjeta} ****{NumeroTarjeta.Substring(12)}");
        Console.WriteLine($"Concepto: {Concepto}");
        
        if (ValidarPago())
        {
            Console.WriteLine("🔐 Conectando con el banco...");
            Console.WriteLine("📋 Verificando fondos...");
            Console.WriteLine("✅ Transacción con tarjeta aprobada");
        }
        else
        {
            Console.WriteLine("❌ Transacción con tarjeta rechazada");
        }
    }
    
    public override void Confirmar()
    {
        Console.WriteLine($"✅ Transacción con tarjeta confirmada - ${Monto} debitado");
        Console.WriteLine("📧 Enviando comprobante por email...");
    }
}

public class PagoTransferencia : Pago
{
    public string NumeroCuenta { get; set; }
    public string Banco { get; set; }
    public string Referencia { get; set; }
    
    public PagoTransferencia(decimal monto, DateTime fecha, string concepto, 
                           string numeroCuenta, string banco, string referencia) 
        : base(monto, fecha, concepto)
    {
        NumeroCuenta = numeroCuenta;
        Banco = banco;
        Referencia = referencia;
    }
    
    public override bool ValidarPago()
    {
        if (!base.ValidarPago())
            return false;
            
        if (string.IsNullOrEmpty(NumeroCuenta))
        {
            Console.WriteLine("Error: Número de cuenta requerido");
            return false;
        }
        
        if (string.IsNullOrEmpty(Banco))
        {
            Console.WriteLine("Error: Banco requerido");
            return false;
        }
        
        Console.WriteLine("✓ Validación de transferencia exitosa");
        return true;
    }
    
    public override void Procesar()
    {
        Console.WriteLine("🏦 PROCESANDO TRANSFERENCIA BANCARIA");
        Console.WriteLine($"Monto: ${Monto}");
        Console.WriteLine($"Banco: {Banco}");
        Console.WriteLine($"Cuenta: {NumeroCuenta}");
        Console.WriteLine($"Referencia: {Referencia}");
        Console.WriteLine($"Concepto: {Concepto}");
        
        if (ValidarPago())
        {
            Console.WriteLine("🌐 Iniciando transferencia interbancaria...");
            Console.WriteLine("⏳ Esperando confirmación del banco...");
            Console.WriteLine("✅ Transferencia procesada exitosamente");
        }
        else
        {
            Console.WriteLine("❌ Error en la transferencia bancaria");
        }
    }
    
    public override void Confirmar()
    {
        Console.WriteLine($"✅ Transferencia confirmada - ${Monto} transferido");
        Console.WriteLine($"📋 Referencia: {Referencia}");
    }
}

// ===== PROGRAMA PRINCIPAL =====
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== EJERCICIO 1: GESTIÓN DE FIGURAS GEOMÉTRICAS ===\n");
        
        List<Figura> figuras = new List<Figura>
        {
            new Triangulo(10, 5),
            new Rectangulo(8, 6),
            new Circulo(7),
            new Triangulo(12, 8)
        };
        
        foreach (var figura in figuras)
        {
            figura.MostrarInformacion();
            Console.WriteLine();
        }
        
        Console.WriteLine("=== EJERCICIO 2: CATÁLOGO DE PRODUCTOS ===\n");
        
        List<Producto> productos = new List<Producto>
        {
            new Electronico("iPhone 15", 999.99m, "Apple", 12),
            new Alimento("Manzanas Golden", 2.50m, DateTime.Now.AddDays(14), "Fruta"),
            new Ropa("Camiseta Básica", 19.99m, "M", "Algodón", "Azul"),
            new Electronico("Laptop Gaming", 1299.99m, "ASUS", 24),
            new Alimento("Leche Entera", 1.20m, DateTime.Now.AddDays(7), "Lácteo")
        };
        
        foreach (var producto in productos)
        {
            producto.MostrarDescripcion();
            Console.WriteLine();
        }
        
        Console.WriteLine("=== EJERCICIO 3: SISTEMA DE PAGOS ===\n");
        
        List<Pago> pagos = new List<Pago>
        {
            new PagoEfectivo(150.50m, DateTime.Now, "Compra en supermercado", 9.50m),
            new PagoTarjeta(299.99m, DateTime.Now, "Compra en línea", "1234567812345678", "Visa", 12, 2025),
            new PagoTransferencia(500.00m, DateTime.Now, "Pago de servicios", "001234567890", "BBVA", "TRF2024001"),
            new PagoTarjeta(75.25m, DateTime.Now, "Restaurante", "8765432187654321", "MasterCard", 8, 2024)
        };
        
        foreach (var pago in pagos)
        {
            pago.Procesar();
            pago.Confirmar();
            Console.WriteLine("---");
        }
        
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}