# Revision notes


#### Monday

using System;
using Microsoft.Data.SqlClient;
using System.Data;

private readonly string _connectionString;

public Employee? FindEmployeeById(int id)
{
    try
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand("SELECT Id, FirstName, LastName, Email, Department, Position, Salary, HireDate, DateOfBirth FROM Employees WHERE Id = @id", connection);
        
        command.Parameters.AddWithValue("@Id", id);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            int employeeId = reader.GetInt32(reader.GetOrdinal("Id"));
            string firstName = reader.GetString(reader.GetOrdinal("FirstName"));
            string lastName = reader.GetString(reader.GetOrdinal("LastName"));
            string email = reader.GetString(reader.GetOrdinal("Email"));
            Departments department = Enum.Parse<Departments>(reader.GetString(reader.GetOrdinal("Department")));
            string position = reader.GetString(reader.GetOrdinal("Position"));
            decimal salary = reader.GetDecimal(reader.GetOrdinal("Salary"));
            DateTime hireDate = reader.GetDateTime(reader.GetOrdinal("HireDate"));
            DateTime dateOfBirth = reader.GetDateTime(reader.GetOrdinal("DateOfBirth"));

            return new Employee
            {
                Id = employeeId,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Department = department,
                Position = position,
                Salary = salary,
                HireDate = hireDate,
                DateOfBirth = dateOfBirth
            };
        }
    }

    catch(SqlException)
    {
        Console.WriteLine("An error has occurred while retrieving the employee");
        throw;
    }

    return null;
}


string input = "' OR 1=1 --";
string sql = "SELECT Id, FirstName, LastName FROM Employees WHERE LastName = '" + input + "'";
Console.WriteLine(sql);


1. Why a parameter stops SQL injection
2. What using does for a connection
3. Why decimal is used for money
4. Why the unique constraint is needed even with PayrollExists
5. What a breakpoint and Step Over do

Points:
1. IsDBNull before reading a column that can be NULL
2. DateTime? means “a date or no value”



#### Tuesday


public static decimal PAYECalculation(decimal Salary)
{
    decimal annualSalary = Salary * 12m;
    decimal tax = 0m;

    if (annualSalary >= 0 && annualSalary <= 245100m)
    {
        tax = annualSalary * 0.18m;
    }
    else if (annualSalary > 245100m && annualSalary <= 383100m)
    {
        tax = 44118m + (annualSalary - 245100m) * 0.26m;
    }
    else if (annualSalary > 383100m && annualSalary <= 530200m)
    {
        tax = 79998m + ((annualSalary -383100m) * 0.31m);
    }
    else
    {
        tax = 125599m + ((annualSalary - 530200m) * 0.36m);
    }

    decimal primaryRebate = 17820m;
    tax -= primaryRebate;

    if (tax < 0m)
    {
        tax = 0m;
    }

    decimal monthlyPAYE = tax / 12m;
    return Math.Round(monthlyPAYE, 2, MidpointRounding.AwayFromZero);
}