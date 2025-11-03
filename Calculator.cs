using System;

delegate int Operation(int x, int y);

class Calculator
{
    public int Add(int a, int b) => a + b;
    public int Subtract(int a, int b) => a - b;
}

/*class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        Console.Write("Enter first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        Operation opAdd = calc.Add;
        Operation opSub = calc.Subtract;

        Console.WriteLine($"Addition: {opAdd(num1, num2)}");
        Console.WriteLine($"Subtraction: {opSub(num1, num2)}");
    }
}*/
