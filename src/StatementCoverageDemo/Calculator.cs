namespace StatementCoverageDemo;

public class Calculator
{
    public int Add(int a, int b) => a + b;

    public int Subtract(int a, int b) => a - b;

    // Intentionally untested — shows up as a coverage gap.
    public int Multiply(int a, int b) => a * b;

    // Dead path from test perspective until a test calls it.
    public int Divide(int a, int b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Divisor cannot be zero.");
        }

        return a / b;
    }

    public string Describe(int value)
    {
        if (value < 0)
        {
            return "negative";
        }

        if (value == 0)
        {
            return "zero";
        }

        return "positive";
    }
}
