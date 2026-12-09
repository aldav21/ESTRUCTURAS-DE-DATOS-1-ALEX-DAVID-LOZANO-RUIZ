using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        ListaProductos lista = new ListaProductos();
        int opcion;

        do
        {
            Console.WriteLine("\n=== INVENTARIO INTELIGENTE ===");
            Console.WriteLine("1.  Insertar producto al inicio");
            Console.WriteLine("2.  Insertar producto al final");
            Console.WriteLine("3.  Mostrar productos");
            Console.WriteLine("4.  Buscar producto");
            Console.WriteLine("5.  Eliminar producto");
            Console.WriteLine("6.  Actualizar cantidad");
            Console.WriteLine("7.  Contar productos");
            Console.WriteLine("8.  Calcular valor del inventario");
            Console.WriteLine("9.  Producto más caro");
            Console.WriteLine("10. Productos con bajo stock (< 5)");
            Console.WriteLine("0.  Salir");
            opcion = LeerEntero("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                case 2:
                    {
                        Producto producto = LeerProducto(lista);
                        bool agregado = opcion == 1
                            ? lista.InsertarInicio(producto)
                            : lista.InsertarFinal(producto);
                        Console.WriteLine(agregado ? "Producto registrado." : "El código ya existe.");
                        break;
                    }
                case 3:
                    lista.MostrarProductos();
                    break;
                case 4:
                    {
                        int codigo = LeerEntero("Código a buscar: ");
                        Producto? encontrado = lista.BuscarProducto(codigo);
                        Console.WriteLine(encontrado == null
                            ? "Producto no encontrado."
                            : encontrado.ToString());
                        break;
                    }
                case 5:
                    {
                        int codigo = LeerEntero("Código a eliminar: ");
                        Console.WriteLine(lista.EliminarProducto(codigo)
                            ? "Producto eliminado."
                            : "El código no existe o la lista está vacía.");
                        break;
                    }
                case 6:
                    {
                        int codigo = LeerEntero("Código del producto: ");
                        if (lista.BuscarProducto(codigo) == null)
                        {
                            Console.WriteLine("El código no existe.");
                            break;
                        }
                        int cantidad = LeerCantidad("Nueva cantidad (0 o más): ");
                        lista.ActualizarCantidad(codigo, cantidad);
                        Console.WriteLine("Cantidad actualizada.");
                        break;
                    }
                case 7:
                    Console.WriteLine($"Total de referencias: {lista.ContarProductos()}");
                    Console.WriteLine($"Total de unidades: {lista.CalcularUnidadesTotales()}");
                    break;
                case 8:
                    Console.WriteLine("Valor del inventario: " +
                        lista.CalcularValorInventario().ToString("C0", new CultureInfo("es-CO")) + " COP");
                    break;
                case 9:
                    {
                        Producto? masCaro = lista.ProductoMasCaro();
                        Console.WriteLine(masCaro == null
                            ? "El inventario está vacío."
                            : "Producto más caro: " + masCaro);
                        break;
                    }
                case 10:
                    if (lista.EstaVacia())
                        Console.WriteLine("El inventario está vacío.");
                    else if (lista.ProductosBajoStock() == 0)
                        Console.WriteLine("No hay productos con bajo stock.");
                    break;
                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;
                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }
        } while (opcion != 0);
    }

    // Lee un entero y repite la pregunta si el usuario escribe otra cosa
    static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int numero))
                return numero;
            Console.WriteLine("Ingrese un entero válido.");
        }
    }

    // Lee una cantidad (0 o más)
    static int LeerCantidad(string mensaje)
    {
        while (true)
        {
            int cantidad = LeerEntero(mensaje);
            if (cantidad >= 0)
                return cantidad;
            Console.WriteLine("La cantidad no puede ser negativa.");
        }
    }

    // Lee un texto que no puede estar vacío
    static string LeerTexto(string mensaje)
    {
        string texto;
        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(texto))
                Console.WriteLine("El campo no puede estar vacío.");
        } while (string.IsNullOrWhiteSpace(texto));
        return texto;
    }

    // Lee un precio mayor que cero (sin separador de miles, ej: 85000)
    static decimal LeerPrecio(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (decimal.TryParse(entrada, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out decimal precio) && precio > 0)
                return precio;
            Console.WriteLine("Ingrese un precio válido mayor que cero (ej: 85000).");
        }
    }

    // Pide los datos del producto validando cada uno
    static Producto LeerProducto(ListaProductos lista)
    {
        int codigo;
        while (true)
        {
            codigo = LeerEntero("Código positivo: ");
            if (codigo <= 0)
                Console.WriteLine("El código debe ser positivo.");
            else if (lista.BuscarProducto(codigo) != null)
                Console.WriteLine("Ese código ya existe, use otro.");
            else
                break;
        }

        string nombre = LeerTexto("Nombre: ");
        string categoria = LeerTexto("Categoría: ");
        decimal precio = LeerPrecio("Precio (COP): ");
        int cantidad = LeerCantidad("Cantidad: ");

        return new Producto(codigo, nombre, categoria, precio, cantidad);
    }
}
