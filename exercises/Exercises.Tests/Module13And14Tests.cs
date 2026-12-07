namespace CSharpFundamentals.Exercises.Tests;

public class Module13_FilesTests : IDisposable
{
    private readonly string testDirectory = Path.Combine(Path.GetTempPath(), "csharp-fundamentals-tests", Guid.NewGuid().ToString());

    public void Dispose()
    {
        if (Directory.Exists(testDirectory))
            Directory.Delete(testDirectory, true);
    }

    [Fact]
    public void SaveNames_CreatesTheDirectory_AndLoadNamesReadsThemBack()
    {
        string path = Path.Combine(testDirectory, "nested", "names.txt");
        List<string> names = new List<string> { "Bethany", "George", "Mary" };

        Module13_Files.SaveNames(path, names);
        List<string> loaded = Module13_Files.LoadNames(path);

        Assert.True(File.Exists(path));
        Assert.Equal(names, loaded);
    }

    [Fact]
    public void LoadNames_MissingFile_ReturnsEmptyList()
    {
        List<string> loaded = Module13_Files.LoadNames(Path.Combine(testDirectory, "missing.txt"));

        Assert.Empty(loaded);
    }

    [Fact]
    public void CountLinesContaining_CountsMatchingLines()
    {
        Directory.CreateDirectory(testDirectory);
        string path = Path.Combine(testDirectory, "pies.txt");
        File.WriteAllLines(path, new[] { "apple pie", "cherry pie", "brownie", "pumpkin pie" });

        Assert.Equal(3, Module13_Files.CountLinesContaining(path, "pie"));
    }
}

public class Module14_ExceptionsTests
{
    [Theory]
    [InlineData("42", 42)]
    [InlineData("abc", null)]
    [InlineData("99999999999", null)]
    public void ParseAgeOrNull_ReturnsNullOnBadInput(string input, int? expected)
    {
        Assert.Equal(expected, Module14_Exceptions.ParseAgeOrNull(input));
    }

    [Fact]
    public void SafeDivide_HandlesDivideByZero()
    {
        Assert.Equal("5", Module14_Exceptions.SafeDivide(10, 2));
        Assert.Equal("Cannot divide by zero", Module14_Exceptions.SafeDivide(10, 0));
    }

    [Fact]
    public void ReadFirstLine_MissingFile_LogsAndStillRunsFinally()
    {
        List<string> log = new List<string>();

        string result = Module14_Exceptions.ReadFirstLine(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.txt"), log);

        Assert.Equal(string.Empty, result);
        Assert.Equal(new List<string> { "file not found", "done" }, log);
    }

    [Fact]
    public void ReadFirstLine_ExistingFile_ReturnsFirstLine_AndRunsFinally()
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.txt");
        File.WriteAllLines(path, new[] { "first", "second" });
        List<string> log = new List<string>();

        try
        {
            string result = Module14_Exceptions.ReadFirstLine(path, log);

            Assert.Equal("first", result);
            Assert.Equal(new List<string> { "done" }, log);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
