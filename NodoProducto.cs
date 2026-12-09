public class NodoProducto
{
    public Producto Dato { get; set; }
    public NodoProducto Siguiente { get; set; }

    public NodoProducto(Producto dato, NodoProducto siguiente = null)
    {
        Dato = dato;
        Siguiente = siguiente;
    }
}