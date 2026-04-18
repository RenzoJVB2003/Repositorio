/*Ejercicio 7: Factura de consumo eléctrico con IGV
Una distribuidora cobra: cargo fijo mensual S/.5.00 + S/.0.55 por kWh consumido. Al
subtotal se le aplica el IGV (18%).
El usuario ingresa los kWh consumidos. Mostrar subtotal, IGV y total.
Pista: subtotal = 5.00 + (kwh × 0.55) | igv = subtotal × 0.18 | total = subtotal + igv*/
using System;
class Ejercicio07
{
    static void Main()
    {
        //solicitar datos
        Console.Write("INgrese los kWh consumidos: ");
        double kwh = Convert.ToDouble(Console.ReadLine());
        //procesos 
        double subtotal = 5.00 + (kwh * 0.55);
        double igv = subtotal * 0.18;
        double total = subtotal + igv;
        // mostrar
        Console.WriteLine($"el subtotal es : S/ {subtotal:F2}");
        Console.WriteLine($"el igv es : S/ {igv:F2}");
        Console.WriteLine($"el total es : S/ {total:F2}");
    }
}