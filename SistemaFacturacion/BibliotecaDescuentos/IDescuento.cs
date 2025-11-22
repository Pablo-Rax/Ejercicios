namespace BibliotecaDescuentos;

public interface IDescuento
{
    decimal AplicarDescuento(decimal total);
    string Descripcion { get; }
}