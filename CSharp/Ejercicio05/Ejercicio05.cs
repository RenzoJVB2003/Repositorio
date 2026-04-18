/*Ejercicio 5: Redondeo de precios: Ceiling, Floor y truncado
Una plataforma de pagos necesita aplicar diferentes tipos de redondeo. Dada una
cantidad de soles con decimales, muestra los tres tipos. Completa únicamente las
llamadas a las funciones matemáticas.*/
using System;
class Ejercicio05
{
    static void Main()
    {
        //solicictar datos
        Console.Write("Ingrese la cantidad en soles: ");
        double cantidad = Convert.ToDouble(Console.ReadLine());
        //procesos
        double Ceiling = Math.Ceiling(cantidad);
        double Floor = Math.Floor(cantidad);
        double truncado = Math.Truncate(cantidad);
        //mostrar
        Console.WriteLine($"Resultado en Ceiling: {Ceiling}");
        Console.WriteLine($"Resultado en Floor: {Floor}");
        Console.WriteLine($"Resultado en Truncado: {truncado}");
    }
}
