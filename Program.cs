// Sistema de gestion de productos
using System;

class Program
{

    static void Main(string[] args)
    {
        Almacen almacen = new Almacen();
        int opcion = 0;

        while (opcion != 5)
        {
            Console.WriteLine("\n--- SISTEMA DE PRODUCTOS ---");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Buscar producto");
            Console.WriteLine("3. Eliminar producto");
            Console.WriteLine("4. Listar productos");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opcion: ");

            try
            {
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Codigo: ");
                        int codigo = int.Parse(Console.ReadLine());

                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Precio: ");
                        double precio = double.Parse(Console.ReadLine());

                        Producto nuevo = new Producto(codigo, nombre, precio);
                        almacen.AgregarProducto(nuevo);
                        break;

                    case 2:
                        Console.Write("Codigo a buscar: ");
                        int buscar = int.Parse(Console.ReadLine());

                        Producto encontrado = almacen.BuscarProducto(buscar);

                        if (encontrado != null)
                        {
                            encontrado.Mostrar();
                        }
                        else
                        {
                            Console.WriteLine("Producto no encontrado.");
                        }
                        break;

                    case 3:
                        Console.Write("Codigo a eliminar: ");
                        int eliminar = int.Parse(Console.ReadLine());

                        almacen.EliminarProducto(eliminar);
                        break;

                    case 4:
                        almacen.ListarProductos();
                        Console.WriteLine("Total productos: " + almacen.TotalProductos());
                        break;

                    case 5:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            }
            catch
            {
                Console.WriteLine("Error: Entrada invalida.");
            }
        }
    }
}