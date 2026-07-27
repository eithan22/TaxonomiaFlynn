using System;

public class Sisd
{
    public static void Ejecutar(int[] datos)
    {
        Console.WriteLine("\n=== SISD (Single Instruction, Single Data) ===");
        Console.WriteLine("Un solo flujo de instrucciones procesa un solo dato a la vez.\n");

        var cronometro = System.Diagnostics.Stopwatch.StartNew();

        for (int i = 0; i < datos.Length; i++)
        {
            int resultado = datos[i] * datos[i]; // instrucción: elevar al cuadrado
            Console.WriteLine($"Dato: {datos[i]} -> Cuadrado: {resultado}");
        }

        cronometro.Stop();
        Console.WriteLine($"\nTiempo SISD: {cronometro.ElapsedMilliseconds} ms");
    }
}