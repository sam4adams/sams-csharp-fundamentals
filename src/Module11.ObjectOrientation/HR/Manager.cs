namespace Module11.ObjectOrientation.HR;

// Inheritance: a Manager IS-AN Employee. It gets all public/protected members of Employee.
public class Manager : Employee
{
    // base(...) calls the constructor of the base class
    public Manager(string firstName, string lastName, string email, DateTime birthDay, double? hourlyRate)
        : base(firstName, lastName, email, birthDay, hourlyRate)
    {
    }

    public void AttendManagementMeeting()
    {
        NumberOfHoursWorked += 10;   // allowed because the setter is protected
        Console.WriteLine($"Manager {FirstName} {LastName} is now attending a long meeting that could have been an email!");
    }

    // override: a new implementation of the virtual base method
    public override void GiveBonus()
    {
        if (NumberOfHoursWorked > 5)
            Console.WriteLine($"Manager {FirstName} {LastName} received a management bonus of 500!");
        else
            Console.WriteLine($"Manager {FirstName} {LastName} received a management bonus of 250!");
    }
}
