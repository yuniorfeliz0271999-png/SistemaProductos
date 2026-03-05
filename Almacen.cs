using System;
using System.Collections.Generic;

public class Almacen
{
    private List<Producto> productos = new List<Producto>();

    public void AgregarProducto(Producto producto)
    {
        foreach (var p in productos)
        {
            if (p.Codigo == producto.Codigo)
            {
                Console.WriteLine("Error: Ya existe un producto con ese codigo.");
                return;
            }
        }

        productos.Add(producto);
        Console.WriteLine("Producto agregado correctamente.");
    }

    public Producto BuscarProducto(int codigo)
    {
        foreach (var p in productos)
        {
            if (p.Codigo == codigo)
            {
                return p;
            }
        }

        return null;
    }

    public void EliminarProducto(int codigo)
    {
        Producto p = BuscarProducto(codigo);

        if (p != null)
        {
            productos.Remove(p);
            Console.WriteLine("Producto eliminado.");
        }
        else
        {
            Console.WriteLine("Producto no encontrado.");
        }
    }

    public void ListarProductos()
    {
        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        foreach (var p in productos)
        {
            p.Mostrar();
        }
    }

    public int TotalProductos()
    {
        return productos.Count;
    }
}