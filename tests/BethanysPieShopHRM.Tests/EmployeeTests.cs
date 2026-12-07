using BethanysPieShopHRM.HR;

namespace BethanysPieShopHRM.Tests;

// Every test follows Arrange - Act - Assert
public class EmployeeTests
{
    private static Employee CreateBethany() =>
        new Employee("Bethany", "Smith", "bethany@snowball.be", new DateTime(1979, 1, 16), 25);

    [Fact]
    public void PerformWork_Adds_NumberOfHours()
    {
        //Arrange
        Employee employee = CreateBethany();
        int numberOfHours = 3;

        //Act
        employee.PerformWork(numberOfHours);

        //Assert
        Assert.Equal(numberOfHours, employee.NumberOfHoursWorked);
    }

    [Fact]
    public void PerformWork_Adds_DefaultNumberOfHours_IfNoValueSpecified()
    {
        //Arrange
        Employee employee = CreateBethany();

        //Act
        employee.PerformWork();

        //Assert
        Assert.Equal(1, employee.NumberOfHoursWorked);
    }

    [Fact]
    public void ReceiveWage_AppliesTax_And_ResetsHours()
    {
        Employee employee = CreateBethany();   // hourly rate 25
        employee.PerformWork(10);

        double wage = employee.ReceiveWage();

        double expected = 10 * 25 * (1 - Employee.taxRate);
        Assert.Equal(expected, wage, 5);
        Assert.Equal(0, employee.NumberOfHoursWorked);
    }

    [Fact]
    public void ReceiveWage_KeepsHours_WhenResetHoursIsFalse()
    {
        Employee employee = CreateBethany();
        employee.PerformWork(4);

        employee.ReceiveWage(resetHours: false);

        Assert.Equal(4, employee.NumberOfHoursWorked);
    }

    [Fact]
    public void HourlyRate_NegativeValue_IsStoredAsZero()
    {
        Employee employee = CreateBethany();

        employee.HourlyRate = -10;

        Assert.Equal(0, employee.HourlyRate);
    }

    [Fact]
    public void Constructor_NullHourlyRate_DefaultsToTen()
    {
        Employee employee = new Employee("Kevin", "Marks", "kevin@snowball.be", new DateTime(1953, 12, 12), null);

        Assert.Equal(10, employee.HourlyRate);
    }

    [Fact]
    public void Manager_AttendManagementMeeting_Adds_TenHours()
    {
        Manager manager = new Manager("Mary", "Jones", "mary@snowball.be", new DateTime(1965, 1, 16), 30);

        manager.AttendManagementMeeting();

        Assert.Equal(10, manager.NumberOfHoursWorked);
    }
}
