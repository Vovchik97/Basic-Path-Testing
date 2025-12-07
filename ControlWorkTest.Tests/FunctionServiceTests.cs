using ControlWorkTest.Models;
using ControlWorkTest.Services;
using Xunit;

namespace ControlWorkTest.Tests;
public class FunctionServiceTests
{
    private readonly FunctionService _functionService;

    public FunctionServiceTests()
    {
        _functionService = new FunctionService();
    }

    [Theory]
    [InlineData(1.0, 1.0, 2.0, -1.0, 2.0)]      // a*x⁴ + b*x² = 1*1 + 1*1 = 2
    [InlineData(2.0, 3.0, 1.0, -2.0, 44.0)]     // 2*16 + 3*4 = 32 + 12 = 44
    [InlineData(0.5, 2.0, 3.0, -3.0, 49.5)]     // 0.5*81 + 2*9 = 40.5 + 18 = 58.5
    public void CalculateFunction_WhenXLessThanZeroAndBNotZero_ReturnsFirstFunction(
        double a, double b, double c, double x, double expected)
    {
        // Arrange
        var input = new FunctionInput { A = a, B = b, C = c, X = x };
        // Act
        var (result, path) = _functionService.CalculateFunction(input);
        // Assert
        Assert.Equal(expected, result, 4);
        Assert.Equal("x < 0, b ≠ 0", path);
    }

    [Theory]
    [InlineData(1.0, 0.0, 2.0, 1.0, 1.0)]       // (1+1)/2 = 2/2 = 1
    [InlineData(2.0, 0.0, 3.0, 5.0, 2.3333)]    // (5+2)/3 = 7/3 ≈ 2.3333
    [InlineData(3.0, 0.0, 1.0, 4.0, 7.0)]       // (4+3)/1 = 7/1 = 7
    public void CalculateFunction_WhenXGreaterOrEqualZeroAndCNotZero_ReturnsSecondFunction(
        double a, double b, double c, double x, double expected)
    {
        // Arrange
        var input = new FunctionInput { A = a, B = b, C = c, X = x };
        // Act
        var (result, path) = _functionService.CalculateFunction(input);
        // Assert
        Assert.Equal(expected, result, 4);
        Assert.Equal("x ≥ 0, c ≠ 0", path);
    }

    [Theory]
    [InlineData(1.0, 1.0, 0.0, 0.0, 0.0)]       // 15*0/(0+9) = 0/9 = 0
    [InlineData(1.0, 0.0, 0.0, -1.0, -1.6667)]  // 15*(-1)/(0+9) = -15/9 ≈ -1.6667
    [InlineData(2.0, 2.0, 0.0, 5.0, 8.3333)]    // 15*5/(0+9) = 75/9 ≈ 8.3333
    public void CalculateFunction_DefaultCase_ReturnsThirdFunction(
        double a, double b, double c, double x, double expected)
    {
        // Arrange
        var input = new FunctionInput { A = a, B = b, C = c, X = x };
        // Act
        var (result, path) = _functionService.CalculateFunction(input);
        // Assert
        Assert.Equal(expected, result, 4);
        Assert.Equal("Остальные случаи", path);
    }

    [Theory]
    [InlineData(1.0, 0.0, 0.0, 1.0, double.NaN)]   // Деление на 0: (1+1)/0 = 2/0
    [InlineData(1.0, 0.0, -9.0, 10.0, double.NaN)] // Деление на 0: 15*10/(-9+9) = 150/0
    public void CalculateFunction_DivisionByZero_ReturnsNaN(
        double a, double b, double c, double x, double expected)
    {
        // Arrange
        var input = new FunctionInput { A = a, B = b, C = c, X = x };
        // Act
        var (result, path) = _functionService.CalculateFunction(input);
        // Assert
        Assert.True(double.IsNaN(result));
        Assert.True(double.IsNaN(expected));
    }

    [Fact]
    public void CalculateFunction_BoundaryCase_XNegativeWithBZero_ReturnsThirdFunction()
    {
        // Arrange
        var input = new FunctionInput { A = 1.0, B = 0.0, C = 2.0, X = -1.0 };
        // Act
        var (result, path) = _functionService.CalculateFunction(input);
        // Assert
        Assert.Equal("Остальные случаи", path);
        Assert.Equal(-7.5, result, 4);
    }

    [Fact]
    public void CalculateFunction_BoundaryCase_XZeroWithCZero_ReturnsThirdFunction()
    {
        // Arrange
        var input = new FunctionInput { A = 1.0, B = 1.0, C = 0.0, X = 0.0 };
        // Act
        var (result, path) = _functionService.CalculateFunction(input);
        // Assert
        Assert.Equal("Остальные случаи", path);
        Assert.Equal(0.0, result, 4);
    }
}