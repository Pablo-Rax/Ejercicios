using System;
using System.Collections.Generic;

// ===== EJERCICIO 1: SISTEMA DE PAGOS CON INTERFACES =====

public interface IMetodoPago
{
    bool ProcesarPago(decimal monto);
    string ObtenerTipoPago();
    string ObtenerEstado();
}

public class PagoPayPal : IMetodoPago
{
    private string email;
    private string transaccionId;
    
    public PagoPayPal(string email)
    {
        this.email = email;
    }
    
    public bool ProcesarPago(decimal monto)
    {
        Console.WriteLine($"🔗 Conectando con PayPal...");
        Console.WriteLine($"📧 Procesando pago de ${monto} desde {email}");
        
        // Simulación de procesamiento
        if (monto > 0 && monto <= 10000)
        {
            transaccionId = "PP" + DateTime.Now.Ticks.ToString().Substring(10);
            Console.WriteLine($"✅ Pago PayPal exitoso - Transacción: {transaccionId}");
            return true;
        }
        
        Console.WriteLine("❌ Pago PayPal rechazado");
        return false;
    }
    
    public string ObtenerTipoPago()
    {
        return "PayPal";
    }
    
    public string ObtenerEstado()
    {
        return string.IsNullOrEmpty(transaccionId) ? "Pendiente" : $"Completado - {transaccionId}";
    }
}

public class PagoStripe : IMetodoPago
{
    private string tokenTarjeta;
    private bool pagoExitoso;
    
    public PagoStripe(string tokenTarjeta)
    {
        this.tokenTarjeta = tokenTarjeta;
    }
    
    public bool ProcesarPago(decimal monto)
    {
        Console.WriteLine($"💳 Procesando con Stripe...");
        Console.WriteLine($"💰 Cargando ${monto} a la tarjeta tokenizada");
        
        // Simulación de validación
        if (monto > 0 && tokenTarjeta.StartsWith("tok_"))
        {
            pagoExitoso = true;
            Console.WriteLine($"✅ Pago Stripe procesado - Token: {tokenTarjeta}");
            return true;
        }
        
        Console.WriteLine("❌ Error en pago Stripe - Token inválido");
        return false;
    }
    
    public string ObtenerTipoPago()
    {
        return "Stripe";
    }
    
    public string ObtenerEstado()
    {
        return pagoExitoso ? "Procesado con Stripe" : "Fallido";
    }
}

public class PagoTransferenciaBancaria : IMetodoPago
{
    private string cuentaOrigen;
    private string cuentaDestino;
    private string referencia;
    
    public PagoTransferenciaBancaria(string cuentaOrigen, string cuentaDestino)
    {
        this.cuentaOrigen = cuentaOrigen;
        this.cuentaDestino = cuentaDestino;
    }
    
    public bool ProcesarPago(decimal monto)
    {
        Console.WriteLine($"🏦 Iniciando transferencia bancaria...");
        Console.WriteLine($"📤 De: {cuentaOrigen}");
        Console.WriteLine($"📥 A: {cuentaDestino}");
        Console.WriteLine($"💵 Monto: ${monto}");
        
        if (monto > 0 && cuentaOrigen.Length >= 10 && cuentaDestino.Length >= 10)
        {
            referencia = "TFR" + DateTime.Now.ToString("yyyyMMddHHmmss");
            Console.WriteLine($"✅ Transferencia exitosa - Referencia: {referencia}");
            return true;
        }
        
        Console.WriteLine("❌ Transferencia fallida");
        return false;
    }
    
    public string ObtenerTipoPago()
    {
        return "Transferencia Bancaria";
    }
    
    public string ObtenerEstado()
    {
        return string.IsNullOrEmpty(referencia) ? "Pendiente" : $"Completada - Ref: {referencia}";
    }
}

public class ProcesadorPagos
{
    private List<IMetodoPago> metodosPago;
    
    public ProcesadorPagos()
    {
        metodosPago = new List<IMetodoPago>();
    }
    
    public void AgregarMetodoPago(IMetodoPago metodo)
    {
        metodosPago.Add(metodo);
        Console.WriteLine($"➕ Método de pago agregado: {metodo.ObtenerTipoPago()}");
    }
    
    public void ProcesarTodosLosPagos(decimal monto)
    {
        Console.WriteLine($"\n💸 PROCESANDO PAGOS POR ${monto}");
        Console.WriteLine("=================================");
        
        foreach (var metodo in metodosPago)
        {
            Console.WriteLine($"\n🔄 Intentando con: {metodo.ObtenerTipoPago()}");
            bool resultado = metodo.ProcesarPago(monto);
            Console.WriteLine($"📊 Estado: {metodo.ObtenerEstado()}");
            Console.WriteLine($"🎯 Resultado: {(resultado ? "ÉXITO" : "FALLO")}");
        }
    }
}

// ===== EJERCICIO 2: IMPRESIÓN DE REPORTES =====

public interface IImprimible
{
    void Imprimir();
    string ObtenerTipoDocumento();
}

public class Factura : IImprimible
{
    public string NumeroFactura { get; set; }
    public string Cliente { get; set; }
    public decimal Total { get; set; }
    public DateTime Fecha { get; set; }
    
    public Factura(string numero, string cliente, decimal total)
    {
        NumeroFactura = numero;
        Cliente = cliente;
        Total = total;
        Fecha = DateTime.Now;
    }
    
    public void Imprimir()
    {
        Console.WriteLine("🧾 === FACTURA ===");
        Console.WriteLine($"Número: {NumeroFactura}");
        Console.WriteLine($"Cliente: {Cliente}");
        Console.WriteLine($"Fecha: {Fecha:dd/MM/yyyy HH:mm}");
        Console.WriteLine($"Total: ${Total:F2}");
        Console.WriteLine("==================");
        Console.WriteLine("✅ Factura impresa correctamente para archivo físico");
    }
    
    public string ObtenerTipoDocumento()
    {
        return "Factura Comercial";
    }
}

public class Reporte : IImprimible
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Paginas { get; set; }
    public DateTime FechaGeneracion { get; set; }
    
    public Reporte(string titulo, string autor, int paginas)
    {
        Titulo = titulo;
        Autor = autor;
        Paginas = paginas;
        FechaGeneracion = DateTime.Now;
    }
    
    public void Imprimir()
    {
        Console.WriteLine("📊 === REPORTE ===");
        Console.WriteLine($"Título: {Titulo}");
        Console.WriteLine($"Autor: {Autor}");
        Console.WriteLine($"Páginas: {Paginas}");
        Console.WriteLine($"Generado: {FechaGeneracion:dd/MM/yyyy}");
        Console.WriteLine("==================");
        Console.WriteLine("📈 Reporte impreso con gráficos y tablas detalladas");
    }
    
    public string ObtenerTipoDocumento()
    {
        return "Reporte Analítico";
    }
}

public class Etiqueta : IImprimible
{
    public string Producto { get; set; }
    public string CodigoBarras { get; set; }
    public decimal Precio { get; set; }
    public DateTime FechaCaducidad { get; set; }
    
    public Etiqueta(string producto, string codigoBarras, decimal precio, DateTime fechaCaducidad)
    {
        Producto = producto;
        CodigoBarras = codigoBarras;
        Precio = precio;
        FechaCaducidad = fechaCaducidad;
    }
    
    public void Imprimir()
    {
        Console.WriteLine("🏷️  === ETIQUETA ===");
        Console.WriteLine($"Producto: {Producto}");
        Console.WriteLine($"Código: {CodigoBarras}");
        Console.WriteLine($"Precio: ${Precio:F2}");
        Console.WriteLine($"Caducidad: {FechaCaducidad:dd/MM/yyyy}");
        Console.WriteLine("===================");
        Console.WriteLine("🎯 Etiqueta impresa en formato adhesivo con código QR");
    }
    
    public string ObtenerTipoDocumento()
    {
        return "Etiqueta de Producto";
    }
}

public class Impresora
{
    public void ImprimirDocumento(IImprimible documento)
    {
        Console.WriteLine($"\n🖨️  Iniciando impresión de: {documento.ObtenerTipoDocumento()}");
        Console.WriteLine("----------------------------------------");
        documento.Imprimir();
    }
    
    public void ImprimirVarios(List<IImprimible> documentos)
    {
        Console.WriteLine($"\n📦 IMPRIMIENDO {documentos.Count} DOCUMENTOS");
        Console.WriteLine("========================================");
        
        foreach (var doc in documentos)
        {
            ImprimirDocumento(doc);
        }
    }
}

// ===== EJERCICIO 3: SISTEMA DE LOGIN =====

public interface IAutenticable
{
    bool Autenticar(string credenciales);
    string ObtenerRol();
    bool TienePermiso(string permiso);
}

public class UsuarioWeb : IAutenticable
{
    public string Username { get; set; }
    public string Email { get; set; }
    private string passwordHash;
    
    public UsuarioWeb(string username, string email, string password)
    {
        Username = username;
        Email = email;
        passwordHash = HashPassword(password);
    }
    
    public bool Autenticar(string credenciales)
    {
        // Formato esperado: "username:password"
        var partes = credenciales.Split(':');
        if (partes.Length != 2)
            return false;
            
        string username = partes[0];
        string password = partes[1];
        
        bool autenticado = username == Username && HashPassword(password) == passwordHash;
        
        Console.WriteLine($"🌐 Autenticando usuario web: {Username}");
        Console.WriteLine($"📧 Email: {Email}");
        Console.WriteLine($"🔐 Resultado: {(autenticado ? "ACCESO CONCEDIDO" : "CREDENCIALES INVÁLIDAS")}");
        
        return autenticado;
    }
    
    public string ObtenerRol()
    {
        return "Usuario Web";
    }
    
    public bool TienePermiso(string permiso)
    {
        var permisosUsuario = new List<string> { "ver_perfil", "editar_perfil", "comprar" };
        return permisosUsuario.Contains(permiso);
    }
    
    private string HashPassword(string password)
    {
        // Simulación simple de hash
        return password.GetHashCode().ToString();
    }
}

public class Administrador : IAutenticable
{
    public string Nombre { get; set; }
    public string Departamento { get; set; }
    private string tokenAdmin;
    
    public Administrador(string nombre, string departamento)
    {
        Nombre = nombre;
        Departamento = departamento;
        tokenAdmin = GenerateAdminToken();
    }
    
    public bool Autenticar(string credenciales)
    {
        // Para admin, esperamos un token específico
        bool autenticado = credenciales == tokenAdmin;
        
        Console.WriteLine($"👨‍💼 Autenticando administrador: {Nombre}");
        Console.WriteLine($"🏢 Departamento: {Departamento}");
        Console.WriteLine($"🔑 Usando token de administrador");
        Console.WriteLine($"🔐 Resultado: {(autenticado ? "ACCESO ADMIN CONCEDIDO" : "TOKEN INVÁLIDO")}");
        
        return autenticado;
    }
    
    public string ObtenerRol()
    {
        return "Administrador del Sistema";
    }
    
    public bool TienePermiso(string permiso)
    {
        // Los administradores tienen todos los permisos
        Console.WriteLine($"🔓 Administrador tiene permiso para: {permiso} -> SIEMPRE AUTORIZADO");
        return true;
    }
    
    private string GenerateAdminToken()
    {
        return "ADMIN_" + DateTime.Now.Ticks.ToString().Substring(10) + "_TOKEN";
    }
}

public class Invitado : IAutenticable
{
    public string SessionId { get; set; }
    
    public Invitado()
    {
        SessionId = "GUEST_" + Guid.NewGuid().ToString().Substring(0, 8);
    }
    
    public bool Autenticar(string credenciales)
    {
        // Los invitados siempre se autentican automáticamente
        Console.WriteLine($"👤 Autenticando usuario invitado");
        Console.WriteLine($"🆔 Session ID: {SessionId}");
        Console.WriteLine($"🔓 Acceso concedido automáticamente (modo invitado)");
        
        return true;
    }
    
    public string ObtenerRol()
    {
        return "Usuario Invitado";
    }
    
    public bool TienePermiso(string permiso)
    {
        var permisosInvitado = new List<string> { "ver_catalogo", "buscar_productos" };
        bool tienePermiso = permisosInvitado.Contains(permiso);
        
        Console.WriteLine($"🔐 Invitado solicita permiso: {permiso} -> {(tienePermiso ? "PERMITIDO" : "DENEGADO")}");
        
        return tienePermiso;
    }
}

public class SistemaAutenticacion
{
    private List<IAutenticable> usuarios;
    
    public SistemaAutenticacion()
    {
        usuarios = new List<IAutenticable>();
    }
    
    public void RegistrarUsuario(IAutenticable usuario)
    {
        usuarios.Add(usuario);
        Console.WriteLine($"✅ Usuario registrado: {usuario.ObtenerRol()}");
    }
    
    public bool IniciarSesion(IAutenticable usuario, string credenciales)
    {
        Console.WriteLine($"\n🔐 INTENTO DE INICIO DE SESIÓN");
        Console.WriteLine("===============================");
        
        bool autenticado = usuario.Autenticar(credenciales);
        
        if (autenticado)
        {
            Console.WriteLine($"🎉 Bienvenido - Rol: {usuario.ObtenerRol()}");
        }
        else
        {
            Console.WriteLine("🚫 Acceso denegado");
        }
        
        return autenticado;
    }
    
    public void VerificarPermiso(IAutenticable usuario, string permiso)
    {
        Console.WriteLine($"\n🔍 VERIFICANDO PERMISO: {permiso}");
        Console.WriteLine($"👤 Usuario: {usuario.ObtenerRol()}");
        
        if (usuario.TienePermiso(permiso))
        {
            Console.WriteLine($"✅ Permiso CONCEDIDO para {permiso}");
        }
        else
        {
            Console.WriteLine($"❌ Permiso DENEGADO para {permiso}");
        }
    }
}

// ===== PROGRAMA PRINCIPAL =====
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("🎯 EJERCICIOS #13 - INTERFACES");
        Console.WriteLine("==============================\n");
        
        // EJERCICIO 1: SISTEMA DE PAGOS
        Console.WriteLine("1. SISTEMA DE PAGOS DESACOPLADO");
        Console.WriteLine("================================\n");
        
        var procesador = new ProcesadorPagos();
        
        IMetodoPago paypal = new PagoPayPal("cliente@empresa.com");
        IMetodoPago stripe = new PagoStripe("tok_123456789abcdef");
        IMetodoPago transferencia = new PagoTransferenciaBancaria("1234567890", "0987654321");
        
        procesador.AgregarMetodoPago(paypal);
        procesador.AgregarMetodoPago(stripe);
        procesador.AgregarMetodoPago(transferencia);
        
        procesador.ProcesarTodosLosPagos(250.75m);
        
        // EJERCICIO 2: IMPRESIÓN DE REPORTES
        Console.WriteLine("\n\n2. SISTEMA DE IMPRESIÓN");
        Console.WriteLine("=======================\n");
        
        var impresora = new Impresora();
        
        List<IImprimible> documentos = new List<IImprimible>
        {
            new Factura("FAC-2024-001", "Juan Pérez", 1500.50m),
            new Reporte("Ventas Q4 2024", "María García", 25),
            new Etiqueta("Laptop Gaming", "8901234567890", 1299.99m, DateTime.Now.AddYears(2))
        };
        
        impresora.ImprimirVarios(documentos);
        
        // EJERCICIO 3: SISTEMA DE LOGIN
        Console.WriteLine("\n\n3. SISTEMA DE AUTENTICACIÓN");
        Console.WriteLine("===========================\n");
        
        var sistemaAuth = new SistemaAutenticacion();
        
        IAutenticable usuarioWeb = new UsuarioWeb("juanito", "juan@email.com", "password123");
        IAutenticable admin = new Administrador("Carlos López", "TI");
        IAutenticable invitado = new Invitado();
        
        sistemaAuth.RegistrarUsuario(usuarioWeb);
        sistemaAuth.RegistrarUsuario(admin);
        sistemaAuth.RegistrarUsuario(invitado);
        
        // Intentos de autenticación
        sistemaAuth.IniciarSesion(usuarioWeb, "juanito:password123");
        sistemaAuth.IniciarSesion(admin, "ADMIN_123456_TOKEN_INVALIDO");
        sistemaAuth.IniciarSesion(invitado, "");
        
        // Verificación de permisos
        sistemaAuth.VerificarPermiso(usuarioWeb, "comprar");
        sistemaAuth.VerificarPermiso(admin, "eliminar_usuario");
        sistemaAuth.VerificarPermiso(invitado, "ver_catalogo");
        sistemaAuth.VerificarPermiso(invitado, "comprar");
        
        Console.WriteLine("\n\n🎉 DEMOSTRACIÓN COMPLETADA");
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}