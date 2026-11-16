using System;
using Xunit;


public class PayeBoundaryTests
{

    [Theory]
    [InlineData(7000, 0)]
    [InlineData(20425, 2191.50)]
    [InlineData(20426, 2191.76)]
    [InlineData(20425.50, 2191.63)]
    [InlineData(70000, 18636.08)]
    public void CalculateMonthlyPAYE_ReturnsExpectedValue(decimal salary, decimal expected)
    {
        // Arrange
        var employee = new Employee();
        int age = 30;

        // Act
        decimal result = employee.CalculateMonthlyPAYE(salary, age);

        // Assert
        Assert.Equal(expected, result);
    }
}