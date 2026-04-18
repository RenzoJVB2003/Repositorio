/*Ejercicio 4: Área y perímetro de un círculo
Dado el radio de un círculo, calcula su área y su perímetro (circunferencia). Usa la
constante p que el lenguaje ya tiene definida.
Fórmulas:
• Área = π × r²
• Perímetro = 2 × π × r*/
using System;
class Ejercicio04
{
    static void Main()
    {
        //solicitar datos
        Console.Write("Ingrese el radio del circulo: ");
        double radio = Convert.ToDouble(Console.ReadLine());
        //procesos
        double area = Math.PI * Math.Pow(radio, 2);
        double perimetro = 2 * Math.PI * radio;
        //mostrar
        Console.WriteLine($"El area es: {area:F2}");
        Console.WriteLine($"El perimetro es: {perimetro:F2}");
    }
}