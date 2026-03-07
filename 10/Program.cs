namespace _9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> inventario = new Dictionary<int, string>();
            int opcion;
            int codigo;
            string producto;

            do
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Agregar 3 productos");
                Console.WriteLine("2. Eliminar producto por codigo");
                Console.WriteLine("3. Mostrar inventario");
                Console.WriteLine("4. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine("Ingrese codigo del producto:");
                            codigo = int.Parse(Console.ReadLine());

                            Console.WriteLine("Ingrese nombre del producto:");
                            producto = Console.ReadLine();

                            inventario.Add(codigo, producto);
                        }
                        break;

                    case 2:
                        Console.WriteLine("Ingrese codigo del producto a eliminar:");
                        codigo = int.Parse(Console.ReadLine());

                        if (inventario.ContainsKey(codigo))
                        {
                            inventario.Remove(codigo);
                            Console.WriteLine("Producto eliminado");
                        }
                        else
                        {
                            Console.WriteLine("Producto no encontrado");
                        }
                        break;

                    case 3:
                        foreach (var item in inventario)
                        {
                            Console.WriteLine("Codigo: " + item.Key + " Producto: " + item.Value);
                        }
                        break;

                    case 4:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida");
                        break;
                }

            } while (opcion != 4);
        }
    }
}