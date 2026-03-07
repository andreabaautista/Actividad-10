namespace _7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> productos = new Dictionary<int, string>();
            int opcion;
            int codigo;
            string nombre;

            do
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Mostrar productos");
                Console.WriteLine("3. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese codigo del producto:");
                        codigo = int.Parse(Console.ReadLine());

                        if (productos.ContainsKey(codigo))
                        {
                            Console.WriteLine("El producto ya existe");
                        }
                        else
                        {
                            Console.WriteLine("Ingrese nombre del producto:");
                            nombre = Console.ReadLine();

                            productos.Add(codigo, nombre);
                            Console.WriteLine("Producto agregado");
                        }
                        break;

                    case 2:
                        foreach (var item in productos)
                        {
                            Console.WriteLine("Codigo: " + item.Key + " Producto: " + item.Value);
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


