namespace Module07.ClassesAndObjects;

// A class is the blueprint of an object: it defines data (fields) and functionality (methods).
// Identity: name. Attributes: age, wage... Behaviors: perform work, get paid.
public class Employee
{
    // Fields: class-level variables that hold the state of each object.
    // They are public for now; module 11 replaces them with properties (encapsulation).
    public string firstName;
    public string lastName;
    public string email;

    public int numberOfHoursWorked;
    public double wage;
    public double hourlyRate;

    public DateTime birthDay;

    const int minimalHoursWorkedUnit = 1;

    // A constructor is called when the object is instantiated and sets the initial values
    public Employee(string first, string last, string em, DateTime bd, double rate)
    {
        firstName = first;
        lastName = last;
        email = em;
        birthDay = bd;
        hourlyRate = rate;
    }

    // Constructor chaining: this(...) calls the other constructor with a default rate
    public Employee(string first, string last, string em, DateTime bd) : this(first, last, em, bd, 0)
    {
    }

    // Methods perform actions and often change the state of the object
    public void PerformWork()
    {
        PerformWork(minimalHoursWorkedUnit);
    }

    public void PerformWork(int numberOfHours)
    {
        numberOfHoursWorked += numberOfHours;

        Console.WriteLine($"{firstName} {lastName} has worked for {numberOfHours} hour(s)!");
    }

    public double ReceiveWage(bool resetHours = true)
    {
        wage = numberOfHoursWorked * hourlyRate;

        Console.WriteLine($"{firstName} {lastName} has received a wage of {wage} for {numberOfHoursWorked} hour(s) of work.");

        if (resetHours)
            numberOfHoursWorked = 0;

        return wage;
    }

    public void DisplayEmployeeDetails()
    {
        Console.WriteLine($"\nFirst name: \t{firstName}\nLast name: \t{lastName}\nEmail: \t\t{email}\nBirthday: \t{birthDay.ToShortDateString()}\n");
    }
}
