namespace CSharpFundamentals.Exercises;

// Module 7 - Creating Your First Class and Objects
public class PieOrder
{
    public const double PricePerPie = 12.5;

    public string customerName = string.Empty;
    public int numberOfPies;

    // TODO: store the arguments in the fields
    public PieOrder(string customer, int pies)
    {
        throw new NotImplementedException();
    }

    // TODO: chain to the other constructor with : this(...) so the order starts with 1 pie.
    // (Remove the throw once the constructor is chained.)
    public PieOrder(string customer)
    {
        throw new NotImplementedException();
    }

    // TODO: add pies to the order
    public void AddPies(int pies)
    {
        throw new NotImplementedException();
    }

    // TODO: return the number of pies times the price per pie
    public double CalculateTotal()
    {
        throw new NotImplementedException();
    }
}
