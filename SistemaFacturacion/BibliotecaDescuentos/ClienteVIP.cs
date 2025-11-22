namespace BibliotecaDescuentos;

public class ClienteVIP : IDescuento
{
    public decimal AplicarDescuento(decimal total) => total * 0.85m; // 15% descuento
    public string Descripcion => "Cliente VIP - 15% de descuento";
}