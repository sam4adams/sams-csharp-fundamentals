namespace CSharpFundamentals.Exercises;

public class PieOrder
{
    public const double PricePerPie = 12.5;

    public string customerName;
    public int numberOfPies;

    public PieOrder(string customer, int pies)
    {
        customerName = customer;
        numberOfPies = pies;
    }

    public PieOrder(string customer) : this(customer, 1)
    {
    }

    public void AddPies(int pies)
    {
        numberOfPies += pies;
    }

    public double CalculateTotal()
    {
        return numberOfPies * PricePerPie;
    }
}
