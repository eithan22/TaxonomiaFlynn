using System;

class Program
{
    static void Main()
    {
        int[] datos = { 2, 4, 6, 8, 10 };
        int opcion;

        do
        {
            Console.WriteLine("\n========== TAXONOMÍA DE FLYNN ==========");
            Console.WriteLine("1. SISD (secuencial)");
            Console.WriteLine("2. SIMD (misma instrucción, varios datos)");
            Console.WriteLine("3. MIMD (varias instrucciones, varios datos)");
            Console.WriteLine("4. Ejecutar los 3 y comparar tiempos");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            string entrada = Console.ReadLine();
            int.TryParse(entrada, out opcion);

            switch (opcion)
            {
                case 1:
                    Sisd.Ejecutar(datos);
                    break;
                case 2:
                    Simd.Ejecutar(datos);
                    break;
                case 3:
                    Mimd.Ejecutar(datos);
                    break;
                case 4:
                    Sisd.Ejecutar(datos);
                    Simd.Ejecutar(datos);
                    Mimd.Ejecutar(datos);
                    break;
                case 0:
                    Console.WriteLine("Saliendo...");
                    break;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 0);
    }
}