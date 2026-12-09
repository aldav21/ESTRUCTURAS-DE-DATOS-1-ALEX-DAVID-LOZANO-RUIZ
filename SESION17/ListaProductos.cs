using System;

public class ListaProductos
{
    // Primer nodo de la lista. Si es null, la lista está vacía
    private NodoProducto? cabeza;

    public ListaProductos()
    {
        cabeza = null;
    }

    // Revisa si la lista no tiene nodos
    public bool EstaVacia()
    {
        return cabeza == null;
    }

    // Agrega un producto al inicio. Devuelve false si el código ya existe
    public bool InsertarInicio(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);
        nuevo.Siguiente = cabeza; // primero se enlaza con la cabeza anterior
        cabeza = nuevo;           // luego el nuevo nodo pasa a ser la cabeza
        return true;
    }

    // Agrega un producto al final. Devuelve false si el código ya existe
    public bool InsertarFinal(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);

        // Si la lista está vacía, el nuevo nodo es la cabeza
        if (cabeza == null)
        {
            cabeza = nuevo;
            return true;
        }

        // Si no, se recorre hasta el último nodo y se enlaza ahí
        NodoProducto actual = cabeza;
        while (actual.Siguiente != null)
            actual = actual.Siguiente;

        actual.Siguiente = nuevo;
        return true;
    }

    // Muestra todos los productos de la lista
    public void MostrarProductos()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        Console.WriteLine("\nLISTADO DE PRODUCTOS");
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            Console.WriteLine(actual.Dato);
            actual = actual.Siguiente;
        }
    }

    // Busca un producto por código. Devuelve null si no existe
    public Producto? BuscarProducto(int codigo)
    {
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
                return actual.Dato;
            actual = actual.Siguiente;
        }
        return null;
    }

    // Elimina un producto por código. Devuelve false si no lo encuentra
    public bool EliminarProducto(int codigo)
    {
        // Lista vacía
        if (cabeza == null)
            return false;

        // El producto está en el primer nodo (o es el único)
        if (cabeza.Dato.Codigo == codigo)
        {
            cabeza = cabeza.Siguiente;
            return true;
        }

        // Nodo intermedio o último: se usan dos referencias
        NodoProducto anterior = cabeza;
        NodoProducto? actual = cabeza.Siguiente;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                anterior.Siguiente = actual.Siguiente; // se salta el nodo eliminado
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }
        return false;
    }

    // Cambia la cantidad de un producto. No acepta valores negativos
    public bool ActualizarCantidad(int codigo, int nuevaCantidad)
    {
        if (nuevaCantidad < 0)
            return false;

        Producto? producto = BuscarProducto(codigo);
        if (producto == null)
            return false;

        producto.Cantidad = nuevaCantidad;
        return true;
    }

    // Cuenta cuántos productos hay en la lista
    public int ContarProductos()
    {
        int contador = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }
        return contador;
    }

    // Suma el precio x cantidad de todos los productos
    public decimal CalcularValorInventario()
    {
        decimal total = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            total += actual.Dato.ValorTotal();
            actual = actual.Siguiente;
        }
        return total;
    }

    // Suma las unidades de todos los productos
    public int CalcularUnidadesTotales()
    {
        int total = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            total += actual.Dato.Cantidad;
            actual = actual.Siguiente;
        }
        return total;
    }

    // Devuelve el producto con el precio unitario más alto
    public Producto? ProductoMasCaro()
    {
        if (cabeza == null)
            return null;

        Producto masCaro = cabeza.Dato;
        NodoProducto? actual = cabeza.Siguiente;
        while (actual != null)
        {
            if (actual.Dato.Precio > masCaro.Precio)
                masCaro = actual.Dato;
            actual = actual.Siguiente;
        }
        return masCaro;
    }

    // Muestra los productos con menos de 5 unidades y devuelve cuántos hay
    public int ProductosBajoStock()
    {
        int encontrados = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Cantidad < 5)
            {
                if (encontrados == 0)
                    Console.WriteLine("\nPRODUCTOS CON BAJO STOCK");
                Console.WriteLine(actual.Dato);
                encontrados++;
            }
            actual = actual.Siguiente;
        }
        return encontrados;
    }
}
