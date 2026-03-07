namespace _6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> estudiantes = new Dictionary<int, string>();
            int opcion;
            int id;
            string nombre;

            do
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Agregar 3 estudiantes");
                Console.WriteLine("2. Eliminar estudiante");
                Console.WriteLine("3. Mostrar estudiantes");
                Console.WriteLine("4. Salir");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine("Ingrese ID del estudiante:");
                            id = int.Parse(Console.ReadLine());

                            Console.WriteLine("Ingrese nombre del estudiante:");
                            nombre = Console.ReadLine();

                            estudiantes.Add(id, nombre);
                        }
                        break;

