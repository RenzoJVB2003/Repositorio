/*Ejercicio 1: Suma y promedio de las 4 notas de un curso
Un estudiante tiene 4 notas en un curso.
El programa calcula su suma y promedio final.*/
class Ejercicio01
{
    static void Main()
    {
        //declarar y pedir notas//
        double nota1, nota2, nota3, nota4;
        Console.Write("Ingrese la nota 1: ");
        nota1 = double.Parse(Console.ReadLine());
        Console.Write("Ingrese la nota 2: ");
        nota2 = double.Parse(Console.ReadLine());
        Console.Write("Ingrese la nota 3: ");
        nota3 = double.Parse(Console.ReadLine());
        Console.Write("Ingrese la nota 4: ");
        nota4 = double.Parse(Console.ReadLine());
        //procesos//
        double suma = nota1 + nota2 + nota3 + nota4;
        double promedio = suma / 4.0;
        //mostrar//
        Console.WriteLine("La suma total es: " + suma);
        Console.WriteLine($"El promedio final es: {promedio}");


    }
}