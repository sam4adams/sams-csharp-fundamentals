namespace CSharpFundamentals.Exercises;

// Encapsulation
public class Thermostat
{
    public const int Minimum = 10;
    public const int Maximum = 30;

    private int temperature = 20;

    public int Temperature
    {
        get { return temperature; }
        set
        {
            if (value < Minimum)
                temperature = Minimum;
            else if (value > Maximum)
                temperature = Maximum;
            else
                temperature = value;
        }
    }
}

// Inheritance and polymorphism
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

    public override double Area()
    {
        return Width * Height;
    }
}

public class Circle : Shape
{
    public double Radius { get; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}

// Interfaces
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

    public double CalculatePay()
    {
        return Hours * HourlyRate;
    }
}

public class SalariedWorker : IPayable
{
    public double MonthlySalary { get; }

    public SalariedWorker(double monthlySalary)
    {
        MonthlySalary = monthlySalary;
    }

    public double CalculatePay()
    {
        return MonthlySalary;
    }
}

public static class Payroll
{
    public static double TotalPayroll(List<IPayable> workers)
    {
        double total = 0;
        foreach (IPayable worker in workers)
        {
            total += worker.CalculatePay();
        }
        return total;
    }
}
