namespace BibliotecaDescuentos;

public class ClienteMayorista : IDescuento
{
    public decimal AplicarDescuento(decimal total)
    {
        // 20% si compra más de 1000, sino 10%
        return total > 1000 ? total * 0.80m : total * 0.90m;
    }

    public string Descripcion => "Cliente Mayorista - 10% o 20% según monto";
}