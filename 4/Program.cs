namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> ciudades = new Dictionary<int, string>();
            int opcion;
            int codigo;
            string ciudad;

            do
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Ingresar 5 ciudades");
                Console.WriteLine("2. Buscar ciudad por codigo");
                Console.WriteLine("3. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 5; i++)
                        {
                            Console.WriteLine("Ingrese codigo de ciudad:");
                            codigo = int.Parse(Console.ReadLine());

                            Console.WriteLine("Ingrese nombre de ciudad:");
                            ciudad = Console.ReadLine();

                            ciudades.Add(codigo, ciudad);
                        }
                        break;

                    case 2:
                        Console.WriteLine("Ingrese codigo de ciudad a buscar:");
                        codigo = int.Parse(Console.ReadLine());

                        if (ciudades.ContainsKey(codigo))
                        {
                            Console.WriteLine("La ciudad es: " + ciudades[codigo]);
                        }
                        else
                        {
                            Console.WriteLine("Codigo no encontrado");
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