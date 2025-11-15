using System;
using System.Collections.Generic;
using System.Linq;

// ===== CLASE DIRECCIÓN (COMPOSICIÓN) =====
public class Direccion
{
    public string Calle { get; set; }
    public string Ciudad { get; set; }
    public string CodigoPostal { get; set; }
    public string Pais { get; set; }

    public Direccion(string calle, string ciudad, string codigoPostal, string pais)
    {
        Calle = calle;
        Ciudad = ciudad;
        CodigoPostal = codigoPostal;
        Pais = pais;
    }

    public override string ToString()
    {
        return $"{Calle}, {Ciudad}, {CodigoPostal}, {Pais}";
    }
}

// ===== CLASE DEPARTAMENTO (AGREGACIÓN) =====
public class Departamento
{
    public string Nombre { get; set; }
    public string Codigo { get; set; }
    public double Presupuesto { get; set; }

    public Departamento(string nombre, string codigo, double presupuesto)
    {
        Nombre = nombre;
        Codigo = codigo;
        Presupuesto = presupuesto;
    }

    public override string ToString()
    {
        return $"{Nombre} ({Codigo}) - Presupuesto: ${Presupuesto:N2}";
    }
}

// ===== CLASE BASE EMPLEADO =====
public abstract class Empleado
{
    // Propiedades básicas
    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }
    public DateTime FechaContratacion { get; set; }

    // Composición: La dirección es parte integral del empleado
    public Direccion Direccion { get; set; }

    // Agregación: El departamento existe independientemente
    public Departamento Departamento { get; set; }

    // Propiedades para cálculo de salario
    public double SalarioBase { get; set; }
    public int HorasTrabajadas { get; set; }

    protected Empleado(string id, string nombre, string apellido, string email, string telefono, 
                      DateTime fechaContratacion, Direccion direccion, double salarioBase)
    {
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        Telefono = telefono;
        FechaContratacion = fechaContratacion;
        Direccion = direccion;
        SalarioBase = salarioBase;
        HorasTrabajadas = 40; // Jornada completa por defecto
    }

    // Método virtual que puede ser sobrescrito
    public virtual void MostrarInformacion()
    {
        Console.WriteLine($"🧑‍💼 ID: {Id}");
        Console.WriteLine($"👤 Nombre: {Nombre} {Apellido}");
        Console.WriteLine($"📧 Email: {Email}");
        Console.WriteLine($"📞 Teléfono: {Telefono}");
        Console.WriteLine($"📅 Fecha Contratación: {FechaContratacion:dd/MM/yyyy}");
        Console.WriteLine($"🏠 Dirección: {Direccion}");
        
        if (Departamento != null)
        {
            Console.WriteLine($"🏢 Departamento: {Departamento.Nombre}");
        }
        else
        {
            Console.WriteLine($"🏢 Departamento: No asignado");
        }
        
        Console.WriteLine($"💰 Salario Base: ${SalarioBase:N2}");
        Console.WriteLine($"⏰ Horas Trabajadas: {HorasTrabajadas}");
    }

    // Método abstracto que debe ser implementado por las clases derivadas
    public abstract double CalcularSalario();

    // Método virtual para calcular antigüedad
    public virtual int CalcularAntiguedad()
    {
        return DateTime.Now.Year - FechaContratacion.Year;
    }

    public void AsignarDepartamento(Departamento departamento)
    {
        Departamento = departamento;
        Console.WriteLine($"✅ {Nombre} {Apellido} asignado al departamento: {departamento.Nombre}");
    }
}

// ===== CLASE EMPLEADO ADMINISTRATIVO =====
public class Administrativo : Empleado
{
    public string Categoria { get; set; } // Junior, Senior, Especialista
    public double BonoProductividad { get; set; }

    public Administrativo(string id, string nombre, string apellido, string email, string telefono,
                         DateTime fechaContratacion, Direccion direccion, double salarioBase,
                         string categoria, double bonoProductividad)
        : base(id, nombre, apellido, email, telefono, fechaContratacion, direccion, salarioBase)
    {
        Categoria = categoria;
        BonoProductividad = bonoProductividad;
    }

    public override double CalcularSalario()
    {
        double salarioTotal = SalarioBase + BonoProductividad;
        
        // Bono por antigüedad
        int antiguedad = CalcularAntiguedad();
        if (antiguedad > 5)
        {
            salarioTotal += SalarioBase * 0.10; // 10% extra por antigüedad
        }

        return salarioTotal;
    }

    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"📋 Tipo: Administrativo");
        Console.WriteLine($"🎯 Categoría: {Categoria}");
        Console.WriteLine($"💵 Bono Productividad: ${BonoProductividad:N2}");
        Console.WriteLine($"💰 Salario Total: ${CalcularSalario():N2}");
        Console.WriteLine("────────────────────────────────────────");
    }
}

// ===== CLASE EMPLEADO TÉCNICO =====
public class Tecnico : Empleado
{
    public string Especialidad { get; set; }
    public double TarifaHoraExtra { get; set; }
    public int HorasExtras { get; set; }

    public Tecnico(string id, string nombre, string apellido, string email, string telefono,
                  DateTime fechaContratacion, Direccion direccion, double salarioBase,
                  string especialidad, double tarifaHoraExtra, int horasExtras = 0)
        : base(id, nombre, apellido, email, telefono, fechaContratacion, direccion, salarioBase)
    {
        Especialidad = especialidad;
        TarifaHoraExtra = tarifaHoraExtra;
        HorasExtras = horasExtras;
    }

    public override double CalcularSalario()
    {
        double salarioTotal = SalarioBase + (HorasExtras * TarifaHoraExtra);
        
        // Bono por especialidad
        if (Especialidad.ToLower() == "senior" || Especialidad.ToLower() == "especialista")
        {
            salarioTotal += SalarioBase * 0.15; // 15% extra por especialidad
        }

        return salarioTotal;
    }

    public void RegistrarHorasExtras(int horas)
    {
        HorasExtras += horas;
        Console.WriteLine($"✅ {horas} horas extras registradas para {Nombre} {Apellido}");
    }

    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"🔧 Tipo: Técnico");
        Console.WriteLine($"🛠️  Especialidad: {Especialidad}");
        Console.WriteLine($"⏱️  Horas Extras: {HorasExtras}");
        Console.WriteLine($"💵 Tarifa Hora Extra: ${TarifaHoraExtra:N2}");
        Console.WriteLine($"💰 Salario Total: ${CalcularSalario():N2}");
        Console.WriteLine("────────────────────────────────────────");
    }
}

// ===== CLASE EMPLEADO VENDEDOR =====
public class Vendedor : Empleado
{
    public double ComisionPorVenta { get; set; }
    public double VentasRealizadas { get; set; }
    public double MetaVentas { get; set; }

    public Vendedor(string id, string nombre, string apellido, string email, string telefono,
                   DateTime fechaContratacion, Direccion direccion, double salarioBase,
                   double comisionPorVenta, double metaVentas)
        : base(id, nombre, apellido, email, telefono, fechaContratacion, direccion, salarioBase)
    {
        ComisionPorVenta = comisionPorVenta;
        MetaVentas = metaVentas;
        VentasRealizadas = 0;
    }

    public override double CalcularSalario()
    {
        double comision = VentasRealizadas * ComisionPorVenta;
        double salarioTotal = SalarioBase + comision;

        // Bono por superar meta
        if (VentasRealizadas > MetaVentas)
        {
            salarioTotal += SalarioBase * 0.20; // 20% extra por superar meta
        }

        return salarioTotal;
    }

    public void RegistrarVenta(double montoVenta)
    {
        VentasRealizadas += montoVenta;
        Console.WriteLine($"✅ Venta de ${montoVenta:N2} registrada para {Nombre} {Apellido}");
        Console.WriteLine($"📊 Ventas acumuladas: ${VentasRealizadas:N2}");
        
        if (VentasRealizadas >= MetaVentas)
        {
            Console.WriteLine($"🎉 ¡Meta de ventas alcanzada! ({VentasRealizadas:N2} / {MetaVentas:N2})");
        }
    }

    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"💰 Tipo: Vendedor");
        Console.WriteLine($"📈 Comisión por Venta: {ComisionPorVenta:P2}");
        Console.WriteLine($"🎯 Meta de Ventas: ${MetaVentas:N2}");
        Console.WriteLine($"📊 Ventas Realizadas: ${VentasRealizadas:N2}");
        Console.WriteLine($"💵 Comisiones: ${(VentasRealizadas * ComisionPorVenta):N2}");
        Console.WriteLine($"💰 Salario Total: ${CalcularSalario():N2}");
        
        if (VentasRealizadas >= MetaVentas)
        {
            Console.WriteLine("🏆 ¡META ALCANZADA! +20% de bono");
        }
        
        Console.WriteLine("────────────────────────────────────────");
    }

    public override int CalcularAntiguedad()
    {
        int antiguedadBase = base.CalcularAntiguedad();
        // Vendedores con más de 3 años reciben bono adicional implícito
        if (antiguedadBase > 3)
        {
            Console.WriteLine($"⭐ Vendedor con {antiguedadBase} años de experiencia");
        }
        return antiguedadBase;
    }
}

// ===== SISTEMA DE GESTIÓN =====
public class SistemaGestionEmpleados
{
    private List<Empleado> empleados;
    private List<Departamento> departamentos;

    public SistemaGestionEmpleados()
    {
        empleados = new List<Empleado>();
        departamentos = new List<Departamento>();
    }

    public void AgregarDepartamento(Departamento departamento)
    {
        departamentos.Add(departamento);
        Console.WriteLine($"✅ Departamento agregado: {departamento.Nombre}");
    }

    public void AgregarEmpleado(Empleado empleado)
    {
        empleados.Add(empleado);
        Console.WriteLine($"✅ Empleado agregado: {empleado.Nombre} {empleado.Apellido}");
    }

    public void AsignarEmpleadoADepartamento(string idEmpleado, string codigoDepartamento)
    {
        var empleado = empleados.FirstOrDefault(e => e.Id == idEmpleado);
        var departamento = departamentos.FirstOrDefault(d => d.Codigo == codigoDepartamento);

        if (empleado != null && departamento != null)
        {
            empleado.AsignarDepartamento(departamento);
        }
        else
        {
            Console.WriteLine("❌ Error: Empleado o departamento no encontrado");
        }
    }

    public void MostrarTodosLosEmpleados()
    {
        Console.WriteLine("\n📋 LISTA COMPLETA DE EMPLEADOS");
        Console.WriteLine("==========================================");
        
        if (!empleados.Any())
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        foreach (var empleado in empleados)
        {
            empleado.MostrarInformacion();
        }
    }

    public void MostrarEmpleadosPorTipo<T>() where T : Empleado
    {
        string tipo = typeof(T).Name;
        Console.WriteLine($"\n👥 EMPLEADOS DE TIPO: {tipo.ToUpper()}");
        Console.WriteLine("==========================================");

        var empleadosFiltrados = empleados.OfType<T>().ToList();
        
        if (!empleadosFiltrados.Any())
        {
            Console.WriteLine($"No hay empleados de tipo {tipo}.");
            return;
        }

        foreach (var empleado in empleadosFiltrados)
        {
            empleado.MostrarInformacion();
        }
    }

    public void CalcularNominaTotal()
    {
        Console.WriteLine("\n💰 CÁLCULO DE NÓMINA TOTAL");
        Console.WriteLine("==========================================");

        if (!empleados.Any())
        {
            Console.WriteLine("No hay empleados para calcular nómina.");
            return;
        }

        double nominaTotal = 0;
        var nominaPorTipo = new Dictionary<string, double>();

        foreach (var empleado in empleados)
        {
            double salario = empleado.CalcularSalario();
            nominaTotal += salario;

            string tipo = empleado.GetType().Name;
            if (!nominaPorTipo.ContainsKey(tipo))
            {
                nominaPorTipo[tipo] = 0;
            }
            nominaPorTipo[tipo] += salario;

            Console.WriteLine($"${salario,8:N2} - {empleado.Nombre} {empleado.Apellido} ({tipo})");
        }

        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"💵 NÓMINA TOTAL: ${nominaTotal:N2}");

        Console.WriteLine("\n📊 DESGLOSE POR TIPO:");
        foreach (var kvp in nominaPorTipo)
        {
            Console.WriteLine($"   {kvp.Key}: ${kvp.Value:N2}");
        }
    }

    public void BuscarEmpleadoPorId(string id)
    {
        var empleado = empleados.FirstOrDefault(e => e.Id == id);
        if (empleado != null)
        {
            Console.WriteLine("\n🔍 EMPLEADO ENCONTRADO:");
            empleado.MostrarInformacion();
        }
        else
        {
            Console.WriteLine("❌ Empleado no encontrado");
        }
    }

    public void MostrarDepartamentos()
    {
        Console.WriteLine("\n🏢 DEPARTAMENTOS REGISTRADOS");
        Console.WriteLine("==========================================");
        
        foreach (var depto in departamentos)
        {
            int empleadosEnDepto = empleados.Count(e => e.Departamento?.Codigo == depto.Codigo);
            Console.WriteLine($"{depto} - Empleados: {empleadosEnDepto}");
        }
    }
}

// ===== PROGRAMA PRINCIPAL =====
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("🏢 SISTEMA DE GESTIÓN - TECHSOLUTIONS");
        Console.WriteLine("==========================================\n");

        // Crear sistema de gestión
        var sistema = new SistemaGestionEmpleados();

        // Crear departamentos
        var deptoRH = new Departamento("Recursos Humanos", "RH", 50000);
        var deptoTI = new Departamento("Tecnología", "TI", 150000);
        var deptoVentas = new Departamento("Ventas", "VNT", 200000);

        sistema.AgregarDepartamento(deptoRH);
        sistema.AgregarDepartamento(deptoTI);
        sistema.AgregarDepartamento(deptoVentas);

        // Crear direcciones
        var dir1 = new Direccion("Av. Principal 123", "Ciudad Tech", "10001", "TechLand");
        var dir2 = new Direccion("Calle Secundaria 456", "Ciudad Tech", "10002", "TechLand");
        var dir3 = new Direccion("Boulevard Tecnológico 789", "Ciudad Tech", "10003", "TechLand");
        var dir4 = new Direccion("Plaza Central 321", "Ciudad Tech", "10004", "TechLand");

        // Crear empleados
        var admin1 = new Administrativo(
            "ADM001", "Ana", "García", "ana.garcia@techsolutions.com", "555-0101",
            new DateTime(2020, 3, 15), dir1, 2500, "Senior", 300
        );

        var tecnico1 = new Tecnico(
            "TEC001", "Carlos", "López", "carlos.lopez@techsolutions.com", "555-0102",
            new DateTime(2021, 6, 10), dir2, 2800, "Especialista", 45, 10
        );

        var vendedor1 = new Vendedor(
            "VND001", "María", "Rodríguez", "maria.rodriguez@techsolutions.com", "555-0103",
            new DateTime(2022, 1, 20), dir3, 2200, 0.10, 50000
        );

        var admin2 = new Administrativo(
            "ADM002", "Pedro", "Martínez", "pedro.martinez@techsolutions.com", "555-0104",
            new DateTime(2023, 8, 5), dir4, 2000, "Junior", 150
        );

        // Agregar empleados al sistema
        sistema.AgregarEmpleado(admin1);
        sistema.AgregarEmpleado(tecnico1);
        sistema.AgregarEmpleado(vendedor1);
        sistema.AgregarEmpleado(admin2);

        // Asignar empleados a departamentos
        sistema.AsignarEmpleadoADepartamento("ADM001", "RH");
        sistema.AsignarEmpleadoADepartamento("TEC001", "TI");
        sistema.AsignarEmpleadoADepartamento("VND001", "VNT");
        sistema.AsignarEmpleadoADepartamento("ADM002", "RH");

        // Simular algunas ventas para el vendedor
        vendedor1.RegistrarVenta(15000);
        vendedor1.RegistrarVenta(25000);
        vendedor1.RegistrarVenta(12000);

        // Simular horas extras para el técnico
        tecnico1.RegistrarHorasExtras(5);

        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("📊 REPORTES DEL SISTEMA");
        Console.WriteLine(new string('=', 50));

        // Mostrar todos los empleados
        sistema.MostrarTodosLosEmpleados();

        // Mostrar empleados por tipo
        sistema.MostrarEmpleadosPorTipo<Administrativo>();
        sistema.MostrarEmpleadosPorTipo<Tecnico>();
        sistema.MostrarEmpleadosPorTipo<Vendedor>();

        // Calcular nómina total
        sistema.CalcularNominaTotal();

        // Mostrar departamentos
        sistema.MostrarDepartamentos();

        // Búsqueda de empleado
        Console.WriteLine("\n🔍 BÚSQUEDA DE EMPLEADO:");
        sistema.BuscarEmpleadoPorId("TEC001");

        // Demostración de polimorfismo
        Console.WriteLine("\n🎭 DEMOSTRACIÓN DE POLIMORFISMO");
        Console.WriteLine("==========================================");
        
        List<Empleado> listaPolimorfica = new List<Empleado> { admin1, tecnico1, vendedor1 };
        
        foreach (var empleado in listaPolimorfica)
        {
            Console.WriteLine($"📝 {empleado.Nombre} - Salario: ${empleado.CalcularSalario():N2}");
            Console.WriteLine($"   Antigüedad: {empleado.CalcularAntiguedad()} años");
        }

        Console.WriteLine("\n🎉 SISTEMA DE GESTIÓN COMPLETADO");
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}