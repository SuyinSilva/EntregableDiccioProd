using System;
using System.Collections.Generic;

class Producto
{
    public string Nombre;
    public int Stock;

    public Producto(string nombre, int stock)
    {
        Nombre = nombre;
        Stock = stock;
    }
}

class Program
{
    static void Main()
    {
        Dictionary<int, Producto> inventario = new Dictionary<int, Producto>();

        inventario[1] = new Producto("mochila", 5);
        inventario[2] = new Producto("cartuchera", 4);
        inventario[3] = new Producto("cuaderno", 8);
        inventario[4] = new Producto("lonchera", 2);

        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("* INVENTARIO *");
            Console.WriteLine("1. Buscar producto");
            Console.WriteLine("2. Actualizar stock");
            Console.WriteLine("3. Eliminar producto");
            Console.WriteLine("4. Mostrar stock bajo");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el ID: ");
                    int id = int.Parse(Console.ReadLine());

                    if (inventario.ContainsKey(id))
                    {
                        Console.WriteLine("Producto: " + inventario[id].Nombre);
                        Console.WriteLine("Stock: " + inventario[id].Stock);
                    }
                    else
                    {
                        Console.WriteLine("No existe ese producto.");
                    }
                    break;

                case 2:
                    Console.Write("Ingrese el ID: ");
                    id = int.Parse(Console.ReadLine());

                    if (inventario.ContainsKey(id))
                    {
                        Console.Write("Ingrese el nuevo stock: ");
                        int stock = int.Parse(Console.ReadLine());

                        inventario[id].Stock = stock;

                        Console.WriteLine("Stock actualizado.");
                    }
                    else
                    {
                        Console.WriteLine("No existe ese producto.");
                    }
                    break;

                case 3:
                    Console.Write("Ingrese el ID que desea eliminar: ");
                    id = int.Parse(Console.ReadLine());

                    if (inventario.Remove(id))
                    {
                        Console.WriteLine("Producto eliminado.");
                    }
                    else
                    {
                        Console.WriteLine("No existe ese producto.");
                    }
                    break;

                case 4:
                    Console.WriteLine("===== STOCK BAJO =====");

                    foreach (var item in inventario)
                    {
                        if (item.Value.Stock < 5)
                        {
                            Console.WriteLine(
                                "ID: " + item.Key +
                                " | " + item.Value.Nombre +
                                " | Stock: " + item.Value.Stock
                            );
                        }
                    }
                    break;

                case 5:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }

            if (opcion != 5)
            {
                Console.WriteLine("\nPresione ENTER para continuar");
                Console.ReadLine();
            }

        } while (opcion != 5);
    }
}