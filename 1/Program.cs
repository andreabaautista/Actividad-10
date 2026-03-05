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
                Console.WriteLine("MENU");
                Console.WriteLine("1. Ingrese nuevo estudiante");
                Console.WriteLine("2. Mostrar estudiantes");
                Console.WriteLine("3. Salir");
                opcion = int.Parse(Console.ReadLine());
                do
                {
                    switch (opcion)
                    {
                        case 1:
                            for (int i = 0; i < 3; i++)
                            {
                                Console.WriteLine("Ingrese ID de estudiante a ingresar");
                                ID = int.Parse(Console.ReadLine());
                                Console.WriteLine("Ingrese el nombre del usuario");
                                nombre = Console.ReadLine();
                                estudiantes.Add(ID, nombre);
                            }

                            break;
                        case 2:
                            Console.WriteLine("Ingrese el codigo de ID para buscar estudiante");
                            
                            
                      
                            foreach (var item in estudiantes)
                            {
                                Console.WriteLine("ID: " + item.Key + " Nombre: " + item.Value);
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

