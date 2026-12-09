using System;
using System.Globalization;

public class ListaProductos
{
    private NodoProducto cabeza;

    public ListaProductos()
    {
        cabeza = null;
    }

    public bool EstaVacia()
    {
        return cabeza == null;
    }

    public bool ExisteCodigo(int codigo)
    {
        return BuscarPorCodigo(codigo) != null;
    }

    public void InsertarAlInicio(Producto producto)
    {
        if (producto == null)
            throw new ArgumentNullException(nameof(producto));
        if (ExisteCodigo(producto.Codigo))
            throw new InvalidOperationException($"Ya existe un producto con el código {producto.Codigo}.");

        NodoProducto nuevo = new NodoProducto(producto, cabeza);
        cabeza = nuevo;
    }

    public void InsertarAlFinal(Producto producto)
    {
        if (producto == null)
            throw new ArgumentNullException(nameof(producto));
        if (ExisteCodigo(producto.Codigo))
            throw new InvalidOperationException($"Ya existe un producto con el código {producto.Codigo}.");

        NodoProducto nuevo = new NodoProducto(producto, null);

        if (cabeza == null)
        {
            cabeza = nuevo;
            return;
        }

        NodoProducto actual = cabeza;
        while (actual.Siguiente != null)
        {
            actual = actual.Siguiente;
        }

        actual.Siguiente = nuevo;
    }

    public void MostrarTodos()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        Console.WriteLine("--- PRODUCTOS EN EL INVENTARIO ---");
        NodoProducto actual = cabeza;
        int indice = 1;

        while (actual != null)
        {
            Console.WriteLine($"{indice}. {actual.Dato}");
            actual = actual.Siguiente;
            indice++;
        }
    }

    public Producto BuscarPorCodigo(int codigo)
    {
        NodoProducto actual = cabeza;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                return actual.Dato;
            }
            actual = actual.Siguiente;
        }

        return null;
    }

    public void BuscarPorCategoria(string categoria)
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        string filtro = (categoria ?? string.Empty).Trim();
        NodoProducto actual = cabeza;
        int coincidencias = 0;

        Console.WriteLine($"--- PRODUCTOS EN CATEGORÍA: {filtro} ---");
        while (actual != null)
        {
            if (string.Equals(actual.Dato.Categoria, filtro, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"- {actual.Dato}");
                coincidencias++;
            }
            actual = actual.Siguiente;
        }

        if (coincidencias == 0)
        {
            Console.WriteLine("No se encontraron productos en esa categoría.");
        }
    }

    public bool ActualizarCantidad(int codigo, int nuevaCantidad)
    {
        if (nuevaCantidad < 0)
            throw new ArgumentOutOfRangeException(nameof(nuevaCantidad), "La cantidad no puede ser negativa.");

        Producto producto = BuscarPorCodigo(codigo);
        if (producto == null)
        {
            return false;
        }

        producto.Cantidad = nuevaCantidad;
        return true;
    }

    public bool EliminarPorCodigo(int codigo)
    {
        if (cabeza == null)
        {
            return false;
        }

        if (cabeza.Dato.Codigo == codigo)
        {
            cabeza = cabeza.Siguiente;
            return true;
        }

        NodoProducto anterior = cabeza;
        NodoProducto actual = cabeza.Siguiente;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                anterior.Siguiente = actual.Siguiente;
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }

        return false;
    }

    public decimal CalcularValorTotalInventario()
    {
        decimal total = 0m;
        NodoProducto actual = cabeza;

        while (actual != null)
        {
            total += actual.Dato.CalcularSubtotal();
            actual = actual.Siguiente;
        }

        return total;
    }

    public Producto ObtenerProductoMasCaro()
    {
        if (cabeza == null)
        {
            return null;
        }

        Producto masCaro = cabeza.Dato;
        NodoProducto actual = cabeza.Siguiente;

        while (actual != null)
        {
            if (actual.Dato.Precio > masCaro.Precio)
            {
                masCaro = actual.Dato;
            }
            actual = actual.Siguiente;
        }

        return masCaro;
    }

    public void MostrarEstadisticas()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío. No hay estadísticas para mostrar.");
            return;
        }

        CultureInfo co = new CultureInfo("es-CO");
        int totalReferencias = 0;
        int totalUnidades = 0;
        decimal sumaPrecios = 0m;
        decimal valorTotal = 0m;
        Producto masCaro = cabeza.Dato;
        Producto masBarato = cabeza.Dato;

        NodoProducto actual = cabeza;
        while (actual != null)
        {
            Producto p = actual.Dato;
            totalReferencias++;
            totalUnidades += p.Cantidad;
            sumaPrecios += p.Precio;
            valorTotal += p.CalcularSubtotal();

            if (p.Precio > masCaro.Precio)
                masCaro = p;
            if (p.Precio < masBarato.Precio)
                masBarato = p;

            actual = actual.Siguiente;
        }

        decimal precioPromedio = sumaPrecios / totalReferencias;

        Console.WriteLine("=== ESTADÍSTICAS DEL INVENTARIO ===");
        Console.WriteLine($"Productos distintos (nodos): {totalReferencias}");
        Console.WriteLine($"Unidades totales en stock: {totalUnidades}");
        Console.WriteLine($"Valor total del inventario: {valorTotal.ToString("C0", co)}");
        Console.WriteLine($"Precio unitario promedio: {precioPromedio.ToString("C0", co)}");
        Console.WriteLine($"Producto más caro: {masCaro.Nombre} ({masCaro.Precio.ToString("C0", co)})");
        Console.WriteLine($"Producto más barato: {masBarato.Nombre} ({masBarato.Precio.ToString("C0", co)})");
    }
}