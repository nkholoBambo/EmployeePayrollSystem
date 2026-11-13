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



/*
    [Fact]
    public void MonthlyPaye_ExpectedResultZero()
    {
        var calculator = new Employee();
        //Arrange
        decimal salary = 7000m;
        int age = 30;
        //Act
        decimal result = calculator.CalculateMonthlyPAYE(salary, age);

        //Assert
        Assert.Equal(0m, result);
    }


    [Fact]
    public void MonthlyPaye_ExpectedResultTwoOneNineOnePointFive()
    {
        //Arrange
        var calculator = new Employee();
        decimal salary = 20425m;
        int age = 30;
        //Act
        decimal result = calculator.CalculateMonthlyPAYE(salary, age);

        //Assert
        Assert.Equal(2191.50m, result);
    }


    [Fact]
    public void MonthlyPaye_ExpectedResultTwoOneNineOnePointSevenSix()
    {
        //Arrange
        var calculator = new Employee();
        decimal salary = 20426m;
        int age = 30;

        //Act
        decimal result = calculator.CalculateMonthlyPAYE(salary, age);

        //Assert
        Assert.Equal(2191.76m, result);
    }
}

*/