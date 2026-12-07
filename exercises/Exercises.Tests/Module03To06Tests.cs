namespace CSharpFundamentals.Exercises.Tests;

public class Module03_SyntaxTests
{
    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]
    public void CelsiusToFahrenheit_Converts(double celsius, double expected)
    {
        Assert.Equal(expected, Module03_Syntax.CelsiusToFahrenheit(celsius), 5);
    }

    [Fact]
    public void TruncateToInt_DropsDecimals()
    {
        Assert.Equal(9, Module03_Syntax.TruncateToInt(9.99));
    }

    [Fact]
    public void DaysBetween_ReturnsWholeDays()
    {
        Assert.Equal(30, Module03_Syntax.DaysBetween(new DateTime(2025, 1, 1), new DateTime(2025, 1, 31)));
    }

    [Theory]
    [InlineData('a', true)]
    [InlineData('7', true)]
    [InlineData('!', false)]
    [InlineData(' ', false)]
    public void IsDigitOrLetter_Works(char c, bool expected)
    {
        Assert.Equal(expected, Module03_Syntax.IsDigitOrLetter(c));
    }
}

public class Module04_DecisionsAndIterationsTests
{
    [Theory]
    [InlineData(16, "Too young")]
    [InlineData(70, "Too old")]
    [InlineData(42, "Perfect")]
    [InlineData(30, "Welcome")]
    [InlineData(18, "Welcome")]
    [InlineData(65, "Welcome")]
    public void GetApplicationResult_UsesTheRightCase(int age, string expected)
    {
        Assert.Equal(expected, Module04_DecisionsAndIterations.GetApplicationResult(age));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(4, 10)]
    [InlineData(100, 5050)]
    public void SumUpTo_AddsAllNumbers(int n, int expected)
    {
        Assert.Equal(expected, Module04_DecisionsAndIterations.SumUpTo(n));
    }

    [Theory]
    [InlineData(3, "Fizz")]
    [InlineData(10, "Buzz")]
    [InlineData(30, "FizzBuzz")]
    [InlineData(7, "7")]
    public void FizzBuzz_ReturnsTheRightWord(int number, string expected)
    {
        Assert.Equal(expected, Module04_DecisionsAndIterations.FizzBuzz(number));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(7, 1)]
    [InlineData(12345, 5)]
    [InlineData(-907, 3)]
    public void CountDigits_CountsDigits(int number, int expected)
    {
        Assert.Equal(expected, Module04_DecisionsAndIterations.CountDigits(number));
    }
}

public class Module05_MethodsTests
{
    [Fact]
    public void Add_TwoNumbers()
    {
        Assert.Equal(7, Module05_Methods.Add(3, 4));
    }

    [Fact]
    public void Add_ThreeNumbers_Overload()
    {
        Assert.Equal(12, Module05_Methods.Add(3, 4, 5));
    }

    [Fact]
    public void CalculateYearlyWage_UsesOptionalParameters()
    {
        Assert.Equal(12000, Module05_Methods.CalculateYearlyWage(1000));
        Assert.Equal(6000, Module05_Methods.CalculateYearlyWage(1000, 6));
        Assert.Equal(12500, Module05_Methods.CalculateYearlyWage(1000, bonus: 500));
    }

    [Fact]
    public void Square_ReturnsSquare()
    {
        Assert.Equal(81, Module05_Methods.Square(9));
        Assert.Equal(4, Module05_Methods.Square(-2));
    }
}

public class Module06_StringsTests
{
    [Fact]
    public void CreateEmployeeId_TrimsLowercasesAndJoins()
    {
        Assert.Equal("bethany-smith", Module06_Strings.CreateEmployeeId(" Bethany ", "SMITH"));
    }

    [Fact]
    public void CreateGreeting_UsesTheExpectedFormat()
    {
        Assert.Equal("Hello Bethany, you are 34 years", Module06_Strings.CreateGreeting("Bethany", 34));
    }

    [Theory]
    [InlineData("Bethany", "BETHANY", true)]
    [InlineData("bethany", "Bethany", true)]
    [InlineData("Bethany", "George", false)]
    public void NamesMatch_IgnoresCase(string a, string b, bool expected)
    {
        Assert.Equal(expected, Module06_Strings.NamesMatch(a, b));
    }

    [Theory]
    [InlineData("12.5", 0, 12.5)]
    [InlineData("1000", 0, 1000)]
    [InlineData("abc", 7, 7)]
    [InlineData("", 3, 3)]
    public void ParseWageOrDefault_FallsBackOnInvalidInput(string input, double defaultValue, double expected)
    {
        Assert.Equal(expected, Module06_Strings.ParseWageOrDefault(input, defaultValue));
    }

    [Theory]
    [InlineData("bethany smith", "BS")]
    [InlineData("George", "G")]
    [InlineData("  gill cleeren ", "GC")]
    public void GetInitials_ReturnsUppercaseInitials(string fullName, string expected)
    {
        Assert.Equal(expected, Module06_Strings.GetInitials(fullName));
    }
}
