using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el segundo número (divisor): ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double resultado = num1 / num2;
            Console.WriteLine($"Resultado: {resultado}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: No se puede dividir entre cero.");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Debes ingresar valores numéricos.");
        }
    }
}
