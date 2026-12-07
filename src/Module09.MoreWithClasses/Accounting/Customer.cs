namespace Module09.MoreWithClasses.Accounting;

// A regular class: equality is memory-based (two variables are equal only if they point to the same object)
public class Customer
{
    private string customerId = "";
    private string name = "";

    public string CustomerId
    {
        get { return customerId; }
        set
        {
            customerId = value;
        }
    }

    public string Name
    {
        get { return name; }
        set
        {
            name = value;
        }
    }
}
