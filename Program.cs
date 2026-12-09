using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo co = new CultureInfo("es-CO");
        ListaProductos inventario = new ListaProductos();
        bool salir = false;

        while (!salir)
        {
            MostrarMenu();
            int opcion = LeerEnteroEnRango("Seleccione una opción: ", 0, 10);
            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    Producto nuevoInicio = PedirDatosProducto(inventario);
                    inventario.InsertarAlInicio(nuevoInicio);
                    Console.WriteLine("Producto insertado al inicio correctamente.");
                    break;

                case 2:
                    Producto nuevoFinal = PedirDatosProducto(inventario);
                    inventario.InsertarAlFinal(nuevoFinal);
                    Console.WriteLine("Producto insertado al final correctamente.");
                    break;

                case 3:
                    inventario.MostrarTodos();
                    break;

                case 4:
                    int codigoBuscar = LeerEnteroPositivo("Ingrese el código a buscar: ");
                    Producto encontrado = inventario.BuscarPorCodigo(codigoBuscar);
                    if (encontrado != null)
                    {
                        Console.WriteLine("Producto encontrado:");
                        Console.WriteLine(encontrado.ToString());
                    }
                    else
                    {
                        Console.WriteLine("No existe un producto con ese código.");
                    }
                    break;

                case 5:
                    string categoriaBuscar = LeerTextoNoVacío("Ingrese la categoría a buscar: ");
                    inventario.BuscarPorCategoria(categoriaBuscar);
                    break;

                case 6:
                    int codigoActualizar = LeerEnteroPositivo("Ingrese el código del producto a actualizar: ");
                    int nuevaCantidad = LeerEnteroNoNegativo("Ingrese la nueva cantidad en stock: ");
                    if (inventario.ActualizarCantidad(codigoActualizar, nuevaCantidad))
                    {
                        Console.WriteLine("Cantidad actualizada correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("No se encontró un producto con ese código.");
                    }
                    break;

                case 7:
                    int codigoEliminar = LeerEnteroPositivo("Ingrese el código del producto a eliminar: ");
                    if (inventario.EliminarPorCodigo(codigoEliminar))
                    {
                        Console.WriteLine("Producto eliminado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("No se encontró un producto con ese código.");
                    }
                    break;

                case 8:
                    decimal valorTotal = inventario.CalcularValorTotalInventario();
                    Console.WriteLine($"Valor total del inventario: {valorTotal.ToString("C0", co)}");
                    break;

                case 9:
                    Producto masCaro = inventario.ObtenerProductoMasCaro();
                    if (masCaro != null)
                    {
                        Console.WriteLine("Producto con mayor precio unitario:");
                        Console.WriteLine(masCaro.ToString());
                    }
                    else
                    {
                        Console.WriteLine("El inventario está vacío.");
                    }
                    break;

                case 10:
                    inventario.MostrarEstadisticas();
                    break;

                case 0:
                    salir = true;
                    Console.WriteLine("Saliendo del sistema de inventario...");
                    break;
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine("=== INVENTARIO INTELIGENTE (LISTA SIMPLEMENTE ENLAZADA) ===");
        Console.WriteLine("1. Insertar producto al inicio");
        Console.WriteLine("2. Insertar producto al final");
        Console.WriteLine("3. Mostrar todos los productos");
        Console.WriteLine("4. Buscar producto por código");
        Console.WriteLine("5. Buscar productos por categoría");
        Console.WriteLine("6. Actualizar cantidad de un producto");
        Console.WriteLine("7. Eliminar producto por código");
        Console.WriteLine("8. Calcular valor total del inventario");
        Console.WriteLine("9. Mostrar producto más caro");
        Console.WriteLine("10. Mostrar estadísticas del inventario");
        Console.WriteLine("0. Salir");
        Console.WriteLine("============================================================");
    }

    static Producto PedirDatosProducto(ListaProductos inventario)
    {
        int codigo;
        while (true)
        {
            codigo = LeerEnteroPositivo("Código del producto (entero positivo): ");
            if (inventario.ExisteCodigo(codigo))
            {
                Console.WriteLine("Ese código ya está registrado. Ingrese uno diferente.");
            }
            else
            {
                break;
            }
        }

        string nombre = LeerTextoNoVacío("Nombre del producto: ");
        string categoria = LeerTextoNoVacío("Categoría del producto: ");
        decimal precio = LeerDecimalPositivo("Precio unitario: ");
        int cantidad = LeerEnteroNoNegativo("Cantidad inicial: ");

        return new Producto(codigo, nombre, categoria, precio, cantidad);
    }

    static int LeerEnteroEnRango(string mensaje, int min, int max)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();
            if (int.TryParse(entrada, out int valor) && valor >= min && valor <= max)
            {
                return valor;
            }
            Console.WriteLine($"Ingrese un número entero válido entre {min} y {max}.");
        }
    }

    static int LeerEnteroPositivo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();
            if (int.TryParse(entrada, out int valor) && valor > 0)
            {
                return valor;
            }
            Console.WriteLine("Ingrese un número entero mayor que 0.");
        }
    }

    static int LeerEnteroNoNegativo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();
            if (int.TryParse(entrada, out int valor) && valor >= 0)
            {
                return valor;
            }
            Console.WriteLine("Ingrese un número entero igual o mayor que 0.");
        }
    }

    static decimal LeerDecimalPositivo(string mensaje)
    {
        CultureInfo co = new CultureInfo("es-CO");
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();
            if ((decimal.TryParse(entrada, NumberStyles.Number, co, out decimal valor) ||
                 decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture, out valor)) &&
                valor > 0)
            {
                return valor;
            }
            Console.WriteLine("Ingrese un precio numérico mayor que 0.");
        }
    }

    static string LeerTextoNoVacío(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(entrada))
            {
                return entrada.Trim();
            }
            Console.WriteLine("El texto no puede estar vacío.");
        }
    }
}
