using System;
using System.Threading;

public class Mimd
{
    public static void Ejecutar(int[] datos)
    {
        Console.WriteLine("\n=== MIMD (Multiple Instruction, Multiple Data) ===");
        Console.WriteLine("Distintos hilos ejecutan distintas instrucciones sobre distintos datos.\n");

        var cronometro = System.Diagnostics.Stopwatch.StartNew();

        // Dividimos el arreglo en 2 grupos, cada uno con su propia instrucción
        int mitad = datos.Length / 2;
        int[] grupoA = datos[..mitad];
        int[] grupoB = datos[mitad..];

        Thread hiloA = new Thread(() =>
        {
            foreach (int dato in grupoA)
            {
                int resultado = dato * dato; // instrucción 1: elevar al cuadrado
                Console.WriteLine($"[Hilo A] Dato: {dato} -> Cuadrado: {resultado}");
            }
        });

        Thread hiloB = new Thread(() =>
        {
            foreach (int dato in grupoB)
            {
                int resultado = dato * 10; // instrucción 2: multiplicar por 10
                Console.WriteLine($"[Hilo B] Dato: {dato} -> x10: {resultado}");
            }
        });

        hiloA.Start();
        hiloB.Start();
        hiloA.Join();
        hiloB.Join();

        cronometro.Stop();
        Console.WriteLine($"\nTiempo MIMD: {cronometro.ElapsedMilliseconds} ms");
    }
}