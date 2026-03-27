namespace CalculatorApp;

public class Calculator
{
    public int Add(int a, int b) => a + b;

    public int Subtract(int a, int b) => a - b;

    public int Multiply(int a, int b) => a * b;

    public int Divide(int a, int b)
    {
        if (b == 0)
            throw new ArgumentException("На ноль делить нельзя!");
        return a / b;
    }

    public bool IsEven(int number) => number % 2 == 0;
}