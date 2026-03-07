namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            
                Dictionary<int, string> estudiantes = new Dictionary<int, string>();
                int opcion;
                int ID;
                string nombre;
                
                do
                {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Ingrese 3 nuevos estudiantes");
                Console.WriteLine("2. Mostrar estudiante por ID");
                Console.WriteLine("3. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                    {
                        case 1:
                            for (int i = 0; i < 3; i++)
                            {
                                Console.WriteLine("Ingrese ID de estudiante a ingresar");
                                ID = int.Parse(Console.ReadLine());
                                Console.WriteLine("Ingrese el nombre del estudiante");
                                nombre = Console.ReadLine();
                                estudiantes.Add(ID, nombre);
                            }

                            break;
                        case 2:
                            Console.WriteLine("Ingrese el codigo de ID para buscar estudiante");
                            ID = int.Parse(Console.ReadLine());
                        if (estudiantes.ContainsKey(ID))
                        {
                            Console.WriteLine("Nombre: " + estudiantes[ID]);
                        }
                        else
                        {
                            Console.WriteLine("No existe ningun estudiante que coincida con el codigo ingresado. ");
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

