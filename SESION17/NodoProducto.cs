public class NodoProducto
{
    public Producto Dato { get; }             // producto que guarda el nodo
    public NodoProducto? Siguiente { get; set; } // siguiente nodo (null si es el último)

    public NodoProducto(Producto producto)
    {
        Dato = producto;
        Siguiente = null;
    }
}
