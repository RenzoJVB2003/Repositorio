/*Ejercicio 6: Pago Total por Alquiler de una Casa
Una inmobiliaria calcula el alquiler mensual según los precios unitarios:
• S/.30.00 por cada habitación
• S/.10.00 por cada baño
• S/.15.00 por cada patio
El usuario ingresa las cantidades de cada uno. Mostrar el total mensual.
Pista: total = (habitaciones × 30) + (baños × 10) + (patios × 15)*/
using System;
class Ejercicio06
{
    static void Main()
    {
        //solicitar datos
        Console.Write(" Ingrese el numero de habitaciones: ");
        int habitaciones = Convert.ToInt32(Console.ReadLine());
        Console.Write(" Ingrese el numero de baños: ");
        int baños = Convert.ToInt32(Console.ReadLine());
        Console.Write(" Ingrese el numero de patios: ");
        int patios = Convert.ToInt32(Console.ReadLine());
        // procesos
        int total = (habitaciones * 30) + (baños * 10) + (patios * 15);
        //mostrar
        Console.WriteLine($"El pago total mensual a pagar es: S/ {total}");

    }
}