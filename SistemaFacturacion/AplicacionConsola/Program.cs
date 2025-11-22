using BibliotecaDescuentos;

Console.WriteLine("=== SISTEMA DE FACTURACIÓN CON DESCUENTOS ===\n");

Console.Write("Ingresa el total de la compra: ");
decimal total = Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("\nTipos de cliente disponibles:");
Console.WriteLine("1. Regular");
Console.WriteLine("2. VIP");
Console.WriteLine("3. Empleado");
Console.WriteLine("4. Mayorista");

Console.Write("\nElige el tipo de cliente (1-4): ");
string opcion = Console.ReadLine()!;

IDescuento descuento = opcion switch
{
    "1" => new ClienteRegular(),
    "2" => new ClienteVIP(),
    "3" => new ClienteEmpleado(),
    "4" => new ClienteMayorista(),
    _   => new ClienteRegular()
};

decimal totalFinal = descuento.AplicarDescuento(total);
decimal montoDescontado = total - totalFinal;

Console.WriteLine("\n" + new string('=', 50));
Console.WriteLine($"Total original:      {total,10:C}");
Console.WriteLine($"Descuento aplicado:  {montoDescontado,10:C}  ({descuento.Descripcion})");
Console.WriteLine(new string('-', 50));
Console.WriteLine($"TOTAL A PAGAR:       {totalFinal,10:C}");
Console.WriteLine(new string('=', 50));

Console.WriteLine("\nPresiona cualquier tecla para salir...");
Console.ReadKey();