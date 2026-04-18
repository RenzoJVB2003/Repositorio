/*Ejercicio 2: Precio y Cantidad de Productos
Una tienda cobra el precio por la cantidad de productos y luego aplica el IGV del 18%. El
programa calcula el subtotal, el monto del IGV y el total final. Observa cómo se encadenan
las variables intermedias.*/
using System;


class Ejercicio02
{
    static void Main()
    {
        //solicitar datos
        Console.Write("Ingrese el precio unitario: ");
        double precio = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la cantidad de productos: ");
        int cantidad = int.Parse(Console.ReadLine());
        //procesos
        double subtotal = precio * cantidad;
        double igv = subtotal * 0.18;
        double total = subtotal + igv;
        //mostrar resultados
        Console.WriteLine($"El subtotal es : S/{subtotal:F2}");
        Console.WriteLine($"El igv es : S/{igv:F2}");
        Console.WriteLine($"El total es : S/{total:F2}");

    }
}
