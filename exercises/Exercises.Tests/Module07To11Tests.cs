namespace CSharpFundamentals.Exercises.Tests;

public class Module07_PieOrderTests
{
    [Fact]
    public void Constructor_StoresCustomerAndPies()
    {
        PieOrder order = new PieOrder("Bethany", 3);

        Assert.Equal("Bethany", order.customerName);
        Assert.Equal(3, order.numberOfPies);
    }

    [Fact]
    public void ChainedConstructor_StartsWithOnePie()
    {
        PieOrder order = new PieOrder("George");

        Assert.Equal("George", order.customerName);
        Assert.Equal(1, order.numberOfPies);
    }

    [Fact]
    public void AddPies_And_CalculateTotal()
    {
        PieOrder order = new PieOrder("Bethany", 2);

        order.AddPies(2);

        Assert.Equal(4, order.numberOfPies);
        Assert.Equal(4 * PieOrder.PricePerPie, order.CalculateTotal());
    }
}

public class Module08_ValueAndReferenceTypesTests
{
    [Fact]
    public void Swap_SwapsTheCallersVariables()
    {
        int a = 1;
        int b = 2;

        Module08_ValueAndReferenceTypes.Swap(ref a, ref b);

        Assert.Equal(2, a);
        Assert.Equal(1, b);
    }

    [Fact]
    public void Divide_ReturnsQuotientAndRemainder()
    {
        int quotient = Module08_ValueAndReferenceTypes.Divide(17, 5, out int remainder);

        Assert.Equal(3, quotient);
        Assert.Equal(2, remainder);
    }

    [Fact]
    public void BuildEmployeeList_PutsEveryNameOnItsOwnLine()
    {
        string nl = Environment.NewLine;

        string list = Module08_ValueAndReferenceTypes.BuildEmployeeList(new[] { "Bethany Smith", "George Jones" });

        Assert.Equal($"Employee list{nl}Bethany Smith{nl}George Jones{nl}", list);
    }

    [Theory]
    [InlineData(PieType.Apple, false)]
    [InlineData(PieType.Cherry, false)]
    [InlineData(PieType.Pumpkin, true)]
    [InlineData(PieType.Pecan, true)]
    public void IsSeasonal_Works(PieType pieType, bool expected)
    {
        Assert.Equal(expected, Module08_ValueAndReferenceTypes.IsSeasonal(pieType));
    }

    [Fact]
    public void Point_ManhattanDistance()
    {
        Point a = new Point(1, 2);
        Point b = new Point(4, -2);

        Assert.Equal(7, a.ManhattanDistanceTo(b));
    }

    [Fact]
    public void Point_IsAValueType_CopiesAreIndependent()
    {
        Point original = new Point(1, 1);
        Point copy = original;

        copy.X = 99;

        Assert.Equal(1, original.X);
    }
}

public class Module09_MoreWithClassesTests
{
    [Fact]
    public void Ticket_StaticCounter_IsSharedByAllTickets()
    {
        int before = Ticket.TotalCreated;

        Ticket first = new Ticket();
        Ticket second = new Ticket();

        Assert.Equal(before + 2, Ticket.TotalCreated);
        Assert.Equal(first.Number + 1, second.Number);
    }

    [Fact]
    public void Pie_WithSameValues_AreEqual()
    {
        Pie pie1 = new Pie("Apple pie", 12.5);
        Pie pie2 = new Pie("Apple pie", 12.5);

        Assert.True(pie1 == pie2, "Two pies with the same data should be equal: make Pie a record.");
    }

    [Theory]
    [InlineData(25.0, 25.0)]
    [InlineData(null, 10.0)]
    public void GetRateOrDefault_UsesTenForNull(double? rate, double expected)
    {
        Assert.Equal(expected, Module09_MoreWithClasses.GetRateOrDefault(rate));
    }

    [Fact]
    public void GetNameLengthOrZero_HandlesNull()
    {
        Assert.Equal(0, Module09_MoreWithClasses.GetNameLengthOrZero(null));
        Assert.Equal(7, Module09_MoreWithClasses.GetNameLengthOrZero("Bethany"));
    }
}

public class Module10_ArraysAndListsTests
{
    [Fact]
    public void FindMax_ReturnsLargest()
    {
        Assert.Equal(943, Module10_ArraysAndLists.FindMax(new[] { 55, 1, 943, 78 }));
        Assert.Equal(-1, Module10_ArraysAndLists.FindMax(new[] { -5, -1, -10 }));
    }

    [Fact]
    public void ReverseCopy_ReturnsReversedCopy_AndLeavesOriginalAlone()
    {
        int[] original = { 1, 2, 3 };

        int[] reversed = Module10_ArraysAndLists.ReverseCopy(original);

        Assert.Equal(new[] { 3, 2, 1 }, reversed);
        Assert.Equal(new[] { 1, 2, 3 }, original);
    }

    [Fact]
    public void RemoveDuplicates_KeepsFirstOccurrenceOrder()
    {
        List<int> result = Module10_ArraysAndLists.RemoveDuplicates(new List<int> { 5, 1, 5, 3, 1 });

        Assert.Equal(new List<int> { 5, 1, 3 }, result);
    }

    [Fact]
    public void Average_IsNotAnIntegerDivision()
    {
        Assert.Equal(2.5, Module10_ArraysAndLists.Average(new List<int> { 2, 3 }));
        Assert.Equal(0, Module10_ArraysAndLists.Average(new List<int>()));
    }
}

public class Module11_ObjectOrientationTests
{
    [Theory]
    [InlineData(21, 21)]
    [InlineData(5, Thermostat.Minimum)]
    [InlineData(50, Thermostat.Maximum)]
    public void Thermostat_ProtectsItsTemperature(int requested, int expected)
    {
        Thermostat thermostat = new Thermostat();

        thermostat.Temperature = requested;

        Assert.Equal(expected, thermostat.Temperature);
    }

    [Fact]
    public void Shapes_OverrideArea()
    {
        Shape rectangle = new Rectangle(3, 4);
        Shape circle = new Circle(1);

        Assert.Equal(12, rectangle.Area(), 5);
        Assert.Equal(Math.PI, circle.Area(), 5);
    }

    [Fact]
    public void Describe_UsesTheOverriddenArea_Polymorphism()
    {
        List<Shape> shapes = new List<Shape> { new Rectangle(2, 5), new Circle(2) };

        Assert.Equal("Rectangle with area 10.00", shapes[0].Describe().Replace(',', '.'));
        Assert.Equal("Circle with area 12.57", shapes[1].Describe().Replace(',', '.'));
    }

    [Fact]
    public void TotalPayroll_AddsEveryWorkersPay()
    {
        List<IPayable> workers = new List<IPayable>
        {
            new Contractor(10, 50),        // 500
            new SalariedWorker(3000),      // 3000
            new Contractor(4, 25),         // 100
        };

        Assert.Equal(3600, Payroll.TotalPayroll(workers));
    }
}
