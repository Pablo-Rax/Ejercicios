namespace BibliotecaDescuentos;

public class ClienteEmpleado : IDescuento
{
    public decimal AplicarDescuento(decimal total) => total * 0.70m; // 30% descuento
    public string Descripcion => "Empleado - 30% de descuento";
}