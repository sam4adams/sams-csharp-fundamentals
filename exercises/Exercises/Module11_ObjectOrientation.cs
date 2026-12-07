namespace CSharpFundamentals.Exercises;

// Module 11 - Understanding the Fundamentals of Object-orientation

// --- Encapsulation ---------------------------------------------------------
public class Thermostat
{
    public const int Minimum = 10;
    public const int Maximum = 30;

    private int temperature = 20;

    // TODO: the setter must protect the data: values below Minimum become Minimum,
    // values above Maximum become Maximum.
    public int Temperature
    {
        get { return temperature; }
        set { throw new NotImplementedException(); }
    }
}

// --- Inheritance and polymorphism -------------------------------------------
public class Shape
{
    public virtual double Area()
    {
        return 0;
    }

    public string Describe()
    {
        return $"{GetType().Name} with area {Area():F2}";
    }
}

public class Rectangle : Shape
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    // TODO: override Area: width * height
    public override double Area()
    {
        throw new NotImplementedException();
    }
}

public class Circle : Shape
{
    public double Radius { get; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    // TODO: override Area: Math.PI * radius * radius
    public override double Area()
    {
        throw new NotImplementedException();
    }
}

// --- Interfaces -------------------------------------------------------------
public interface IPayable
{
    double CalculatePay();
}

public class Contractor : IPayable
{
    public int Hours { get; }
    public double HourlyRate { get; }

    public Contractor(int hours, double hourlyRate)
    {
        Hours = hours;
        HourlyRate = hourlyRate;
    }

    // TODO: hours * hourly rate
    public double CalculatePay()
    {
        throw new NotImplementedException();
    }
}

public class SalariedWorker : IPayable
{
    public double MonthlySalary { get; }

    public SalariedWorker(double monthlySalary)
    {
        MonthlySalary = monthlySalary;
    }

    // TODO: a salaried worker gets the monthly salary
    public double CalculatePay()
    {
        throw new NotImplementedException();
    }
}

public static class Payroll
{
    // TODO: add up CalculatePay() of every worker. Notice that you don't need to know
    // which concrete class each worker is: that's polymorphism through an interface.
    public static double TotalPayroll(List<IPayable> workers)
    {
        throw new NotImplementedException();
    }
}
