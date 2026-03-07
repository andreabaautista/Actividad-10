namespace _9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, double> notas = new Dictionary<string, double>();
            int opcion;
            string nombre;
            double nota;

            do
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Agregar 3 estudiantes");
                Console.WriteLine("2. Buscar nota de estudiante");
                Console.WriteLine("3. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine("Ingrese nombre del estudiante:");
                            nombre = Console.ReadLine();

                            Console.WriteLine("Ingrese nota:");
                            nota = double.Parse(Console.ReadLine());

                            notas.Add(nombre, nota);
                        }
                        break;

                    case 2:
                        Console.WriteLine("Ingrese nombre del estudiante:");
                        nombre = Console.ReadLine();

                        if (notas.ContainsKey(nombre))
                        {
                            Console.WriteLine("La nota es: " + notas[nombre]);
                        }
                        else
                        {
                            Console.WriteLine("El estudiante no existe");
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
