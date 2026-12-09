using System;
using System.Globalization;

public class Producto
{
    private static readonly CultureInfo CulturaColombia = new CultureInfo("es-CO");
    private int cantidad;

    // Estos datos no cambian una vez creado el producto
    public int Codigo { get; }
    public string Nombre { get; }
    public string Categoria { get; }
    public decimal Precio { get; }

    // La cantidad si se puede modificar, pero nunca puede ser negativa
    public int Cantidad
    {
        get { return cantidad; }
        set
        {
            if (value < 0)
                throw new ArgumentException("La cantidad no puede ser negativa.");
            cantidad = value;
        }
    }

    // Constructor: valida los datos antes de crear el producto
    public Producto(int codigo, string nombre, string categoria, decimal precio, int cantidad)
    {
        if (codigo <= 0)
            throw new ArgumentException("El código debe ser positivo.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("La categoría no puede estar vacía.");
        if (precio <= 0)
            throw new ArgumentException("El precio debe ser mayor que cero.");

        Codigo = codigo;
        Nombre = nombre.Trim();
        Categoria = categoria.Trim();
        Precio = precio;
        Cantidad = cantidad; // usa el set, que valida que no sea negativa
    }

    // Valor total del producto (precio x cantidad)
    public decimal ValorTotal()
    {
        return Precio * Cantidad;
    }

    // Texto con los datos del producto para mostrarlo en consola
    public override string ToString()
    {
        return $"Código: {Codigo} | {Nombre} | {Categoria} | " +
               $"Precio: {Precio.ToString("C0", CulturaColombia)} | Cant.: {Cantidad}";
    }
}
