/*Ejercicio 3: Distancia entre dos puntos en el plano
La distancia entre los puntos (x1, y1) y (x2, y2) se calcula con el teorema de Pitágoras:
En código: Math.Sqrt( Math.Pow(x2-x1, 2) + Math.Pow(y2-y1, 2) )*/
using System;

class Ejercicio03
{
    static void Main()
    {
        //solicitar datos
        Console.Write("Ingrese x1: ");
        double x1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese y1: ");
        double y1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese x2: ");
        double x2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese y2: ");
        double y2 = Convert.ToDouble(Console.ReadLine());
        //proceso
        double distancia = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
        //mostrar
        Console.WriteLine($"La distancia entre ({x1},{y1}) y ({x2},{y2}) es: {distancia:F2}");

    }
}

