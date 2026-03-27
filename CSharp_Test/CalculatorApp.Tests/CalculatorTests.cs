using Xunit;
using CalculatorApp; 

namespace CalculatorApp.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator = new Calculator();

    [Fact]
    public void Add_ShouldReturnSum() 
    {
        Assert.Equal(8, _calculator.Add(5, 3));
    }

    [Fact]
    public void Subtract_ShouldReturnDifference() 
    {
        Assert.Equal(6, _calculator.Subtract(10, 4));
    }

    [Fact]
    public void Multiply_ShouldReturnProduct() 
    {
        Assert.Equal(20, _calculator.Multiply(4, 5));
    }

    [Fact]
    public void Divide_ShouldReturnQuotient() 
    {
        Assert.Equal(5, _calculator.Divide(10, 2));
    }

    [Fact]
    public void Divide_ByZero_ShouldThrowException() 
    {
        Assert.Throws<ArgumentException>(() => _calculator.Divide(10, 0));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(10)]
    public void IsEven_EvenNumber_ReturnsTrue(int number) 
    {
        Assert.True(_calculator.IsEven(number));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(7)]
    public void IsEven_OddNumber_ReturnsFalse(int number) 
    {
        Assert.False(_calculator.IsEven(number));
    }
}