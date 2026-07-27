using System;
using System.Threading;

public class Simd
{
    public static void Ejecutar(int[] datos)
    {
        Console.WriteLine("\n=== SIMD (Single Instruction, Multiple Data) ===");
        Console.WriteLine("La MISMA instrucción se aplica a varios datos al mismo tiempo, en hilos distintos.\n");

        var cronometro = System.Diagnostics.Stopwatch.StartNew();

        Thread[] hilos = new Thread[datos.Length];

        for (int i = 0; i < datos.Length; i++)
        {
            int indice = i; // copia local para evitar problemas de closure
            hilos[i] = new Thread(() =>
            {
                int resultado = datos[indice] * datos[indice]; // misma instrucción en todos los hilos
                Console.WriteLine($"[Hilo {indice}] Dato: {datos[indice]} -> Cuadrado: {resultado}");
            });
        }

        foreach (var hilo in hilos) hilo.Start();
        foreach (var hilo in hilos) hilo.Join(); // esperar a que todos terminen

        cronometro.Stop();
        Console.WriteLine($"\nTiempo SIMD: {cronometro.ElapsedMilliseconds} ms");
    }
}