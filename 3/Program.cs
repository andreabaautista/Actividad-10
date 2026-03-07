namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, double> estudiantes = new Dictionary<string, double>();
            int opcion;
            string nombre;
            double nota;

            do
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Ingrese 3 nuevos estudiantes");
                Console.WriteLine("2. Mostrar estudiantes por nota");
                Console.WriteLine("3. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine("Ingrese nombre de estudiante");
                            nombre = Console.ReadLine();
                            Console.WriteLine("Ingrese nota de estudiante");
                            nota = double.Parse(Console.ReadLine());
                            estudiantes.Add(nombre,nota);
                        }

                        break;
                    case 2:
                        Console.WriteLine("Ingrese nota de estudiante");
                        nota = double.Parse(Console.ReadLine());

                        Console.WriteLine("Los estudiantes con esa nota son: ");
                        foreach (var item in estudiantes)
                        {
                            if (item.Value == nota)
                            {
                                Console.WriteLine(item.Key);
                            }
                            else
                            {
                                Console.WriteLine("No existe estudiante con esa nota ");
                            }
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
