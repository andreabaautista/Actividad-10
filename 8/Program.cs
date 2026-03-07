namespace _8
{ 
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> empleados = new Dictionary<int, string>();
            int opcion;
            int id;
            string nombre;
            string nuevoNombre;

            do
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Agregar 3 empleados");
                Console.WriteLine("2. Modificar nombre de empleado");
                Console.WriteLine("3. Mostrar empleados");
                Console.WriteLine("4. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine("Ingrese ID del empleado:");
                            id = int.Parse(Console.ReadLine());

                            Console.WriteLine("Ingrese nombre del empleado:");
                            nombre = Console.ReadLine();

                            empleados.Add(id, nombre);
                        }
                        break;

                    case 2:
                        Console.WriteLine("Ingrese el ID del empleado a modificar:");
                        id = int.Parse(Console.ReadLine());

                        if (empleados.ContainsKey(id))
                        {
                            Console.WriteLine("Ingrese el nuevo nombre:");
                            nuevoNombre = Console.ReadLine();

                            empleados[id] = nuevoNombre;

                            Console.WriteLine("Nombre actualizado");
                        }
                        else
                        {
                            Console.WriteLine("Empleado no encontrado");
                        }
                        break;

                    case 3:
                        foreach (var item in empleados)
                        {
                            Console.WriteLine("ID: " + item.Key + " Nombre: " + item.Value);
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
