using System;
using System.Globalization;

public class Producto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; }
    public string Categoria { get; set; }
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }

    public Producto(int codigo, string nombre, string categoria, decimal precio, int cantidad)
    {
        if (codigo <= 0)
            throw new ArgumentException("El código debe ser un entero positivo.", nameof(codigo));
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("La categoría no puede estar vacía.", nameof(categoria));
        if (precio <= 0)
            throw new ArgumentException("El precio debe ser mayor que 0.", nameof(precio));
        if (cantidad < 0)
            throw new ArgumentException("La cantidad no puede ser negativa.", nameof(cantidad));

        Codigo = codigo;
        Nombre = nombre.Trim();
        Categoria = categoria.Trim();
        Precio = precio;
        Cantidad = cantidad;
    }

    public decimal CalcularSubtotal()
    {
        return Precio * Cantidad;
    }

    public override string ToString()
    {
        CultureInfo co = new CultureInfo("es-CO");
        return $"[{Codigo}] {Nombre} | Categoría: {Categoria} | Precio: {Precio.ToString("C0", co)} | Stock: {Cantidad} | Subtotal: {CalcularSubtotal().ToString("C0", co)}";
    }
}