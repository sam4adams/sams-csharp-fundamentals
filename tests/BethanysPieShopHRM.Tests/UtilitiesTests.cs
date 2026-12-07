using BethanysPieShopHRM.HR;

namespace BethanysPieShopHRM.Tests;

public class UtilitiesTests
{
    [Fact]
    public void SaveEmployees_ThenLoadEmployees_RestoresEmployeesAndTheirTypes()
    {
        // Arrange
        string path = Path.Combine(Path.GetTempPath(), $"employees-{Guid.NewGuid()}.txt");
        List<Employee> employees = new List<Employee>
        {
            new Employee("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25.5),
            new Manager("Mary", "Jones", "mary@snowball.be", new DateTime(1965, 1, 16), 30),
            new JuniorResearcher("Bob", "Spencer", "bob@snowball.be", new DateTime(1988, 1, 23), 17),
        };

        try
        {
            // Act
            Utilities.SaveEmployees(employees, path);
            List<Employee> loaded = new List<Employee>();
            Utilities.LoadEmployees(loaded, path);

            // Assert
            Assert.Equal(3, loaded.Count);
            Assert.Equal("Bethany", loaded[0].FirstName);
            Assert.Equal(25.5, loaded[0].HourlyRate);
            Assert.Equal(new DateTime(1979, 1, 16), loaded[0].BirthDay);
            Assert.IsType<Manager>(loaded[1]);
            Assert.IsType<JuniorResearcher>(loaded[2]);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void LoadEmployees_CorruptFile_DoesNotThrow()
    {
        string path = Path.Combine(Path.GetTempPath(), $"employees-{Guid.NewGuid()}.txt");
        File.WriteAllText(path, "this line has no separators");

        try
        {
            List<Employee> loaded = new List<Employee>();

            // The IndexOutOfRangeException is caught inside LoadEmployees
            Exception? exception = Record.Exception(() => Utilities.LoadEmployees(loaded, path));

            Assert.Null(exception);
            Assert.Empty(loaded);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
