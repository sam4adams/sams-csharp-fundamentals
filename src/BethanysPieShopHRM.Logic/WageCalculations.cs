namespace BethanysPieShopHRM.Logic;

// Stand-in for the prebuilt BethanysPieShopHRM.Logic.dll that ships with the course:
// a class in an external library that our application uses through a project reference.
public class WageCalculations
{
    /// <summary>
    /// Estimates a yearly wage: the net monthly wage (after tax) for the given number of months,
    /// plus a fixed extra amount.
    /// </summary>
    public double ComplexWageCalculation(double wage, double taxRate, int numberOfMonths, int extraAmount)
    {
        double netWage = wage - (wage * taxRate);
        return netWage * numberOfMonths + extraAmount;
    }
}
