namespace BibliotecaDescuentos;

public class ClienteRegular : IDescuento
{
    public decimal AplicarDescuento(decimal total) => total; // 0% descuento
    public string Descripcion => "Cliente Regular - Sin descuento";
}