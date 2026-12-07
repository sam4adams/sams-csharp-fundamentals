namespace Module11.ObjectOrientation.HR;

// Composition ("has-a"): an Employee HAS an Address
public class Address
{
    private string street = string.Empty;
    private string houseNumber = string.Empty;
    private string zipCode = string.Empty;
    private string city = string.Empty;

    public Address(string street, string houseNumber, string zipCode, string city)
    {
        Street = street;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
    }

    public string Street
    {
        get { return street; }
        set { street = value; }
    }

    public string HouseNumber
    {
        get { return houseNumber; }
        set { houseNumber = value; }
    }

    public string ZipCode
    {
        get { return zipCode; }
        set { zipCode = value; }
    }

    public string City
    {
        get { return city; }
        set { city = value; }
    }
}
