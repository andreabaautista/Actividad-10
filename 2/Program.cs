namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, (string producto, double precio) > productos = new Dictionary<int, (string, double)>();
            int opcion;
            int codigo;
            double precio;
            string producto;

            do
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Ingrese 3 nuevos productos");
                Console.WriteLine("2. Mostrar productos");
                Console.WriteLine("3. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine("Ingrese codigo de prodcuto a ingresar");
                            codigo = int.Parse(Console.ReadLine());
                            Console.WriteLine("Ingrese el nombre del producto");
                            producto = Console.ReadLine();
                            Console.WriteLine("Ingrese el precio del producto");
                            precio = double.Parse(Console.ReadLine());
                            productos.Add(codigo,( producto, precio));
                        }

                        break;
                    case 2:
                        foreach (var item in productos)
                        {
                            Console.WriteLine("Codigo de producto: " + item.Key + ", Nombre del producto: " +item.Value.producto+ ", Precio: " + item.Value.precio);
                        }
                       
                        break;
                    case 3:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opcion invalida");
                        break;
                }
            } while (opcion != 3);
        }
    }
}
