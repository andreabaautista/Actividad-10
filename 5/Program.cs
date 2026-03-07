namespace _5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> usuarios = new Dictionary<string, string>();
            int opcion;
            string usuario;
            string contrasena;

            do
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Agregar usuarios");
                Console.WriteLine("2. Buscar contraseña de usuario");
                Console.WriteLine("3. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine("Ingrese nombre de usuario:");
                            usuario = Console.ReadLine();

                            Console.WriteLine("Ingrese contraseña:");
                            contrasena = Console.ReadLine();

                            usuarios.Add(usuario, contrasena);
                        }
                        break;

                    case 2:
                        Console.WriteLine("Ingrese el usuario a buscar:");
                        usuario = Console.ReadLine();

                        if (usuarios.ContainsKey(usuario))
                        {
                            Console.WriteLine("La contraseña es: " + usuarios[usuario]);
                        }
                        else
                        {
                            Console.WriteLine("Usuario no encontrado");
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
