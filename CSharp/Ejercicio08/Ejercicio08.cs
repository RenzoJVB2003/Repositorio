/*Ejercicio 8: Conversor de temperatura (°C → °F y °K)
El usuario ingresa una temperatura en Celsius. Convertirla a Fahrenheit y a Kelvin.
Fórmulas:
Fahrenheit: F = C × (9.0/5) + 32
Kelvin: K = C + 273.15
¡Ojo en C#! 9/5 = 1 (entero). Usa 9.0/5 para obtener 1.8.*/
using System;
class Ejercicio08
{
    static void Main()
    {
        //solicitar datos
        Console.Write("Ingrese la temperatura en Celsius: ");
        double C = Convert.ToDouble(Console.ReadLine());
        //procesos
        double F = C * (9.0 / 5) + 32;
        double K = C + 273.15;
        //mostrar
        Console.WriteLine($"En grados Fahrenheit: {F:F2}");
        Console.WriteLine($"En grados Kelvin: {K:F2}");
    }
}
