using StatementCoverageDemo;

namespace StatementCoverageDemo.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsSum()
    {
        var calculator = new Calculator();
        Assert.Equal(5, calculator.Add(2, 3));
    }

    [Fact]
    public void Subtract_ReturnsDifference()
    {
        var calculator = new Calculator();
        Assert.Equal(1, calculator.Subtract(3, 2));
    }

    [Fact]
    public void Describe_PositiveValue_ReturnsPositive()
    {
        var calculator = new Calculator();
        Assert.Equal("positive", calculator.Describe(10));
    }
}
