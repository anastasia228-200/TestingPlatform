using Xunit;

namespace TestingPlatform.Tests.Helpers;

/// <summary>
/// Пример простых тестов для демонстрации принципов AAA
/// </summary>
public class SimpleExamplesTests
{
    // Простой класс для демонстрации
    public class Calculator
    {
        public int Add(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;
        public int Multiply(int a, int b) => a * b;
        public double Divide(int a, int b)
        {
            if (b == 0) throw new DivideByZeroException();
            return (double)a / b;
        }
    }

    [Fact]
    public void Add_ReturnsSumOfTwoNumbers()
    {
        // Arrange - подготовка
        var calculator = new Calculator();

        // Act - действие
        var result = calculator.Add(2, 3);

        // Assert - проверка
        Assert.Equal(5, result);
    }

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(0, 0, 0)]
    [InlineData(-1, 1, 0)]
    [InlineData(-5, -3, -8)]
    [InlineData(100, 200, 300)]
    public void Add_ReturnsCorrectResult_ForDifferentInputs(int a, int b, int expected)
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Subtract_ReturnsCorrectDifference()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Subtract(10, 3);

        // Assert
        Assert.Equal(7, result);
    }

    [Fact]
    public void Multiply_ReturnsCorrectProduct()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Multiply(4, 5);

        // Assert
        Assert.Equal(20, result);
    }

    [Fact]
    public void Divide_ReturnsCorrectQuotient()
    {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Divide(10, 2);

        // Assert
        Assert.Equal(5.0, result);
    }

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        // Arrange
        var calculator = new Calculator();

        // Act & Assert
        Assert.Throws<DivideByZeroException>(() => calculator.Divide(10, 0));
    }

    // Пример валидатора пароля
    public class PasswordValidator
    {
        public bool IsValid(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 8)
                return false;

            return password.Any(char.IsDigit);
        }
    }

    [Fact]
    public void IsValid_ShortPassword_ReturnsFalse()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.IsValid("Pass1");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValid_PasswordWithoutDigits_ReturnsFalse()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.IsValid("PasswordWithoutDigits");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValid_CorrectPassword_ReturnsTrue()
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.IsValid("SecurePass123");

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void IsValid_EmptyOrWhitespace_ReturnsFalse(string password)
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.IsValid(password);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("Password1", true)]
    [InlineData("Pass123", false)]  // Too short
    [InlineData("PasswordOnly", false)]  // No digits
    [InlineData("12345678", true)]  // Only digits but valid
    [InlineData("Abc12345", true)]
    public void IsValid_VariousPasswords_ReturnsExpectedResult(string password, bool expected)
    {
        // Arrange
        var validator = new PasswordValidator();

        // Act
        var result = validator.IsValid(password);

        // Assert
        Assert.Equal(expected, result);
    }
}
