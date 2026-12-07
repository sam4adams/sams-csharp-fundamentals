namespace Module08.ValueAndReferenceTypes;

// A struct is a custom value type. It can be new'ed and can contain methods and other members.
public struct WorkTask
{
    public string description;
    public int hours;

    public void PerformWorkTask()
    {
        Console.WriteLine($"Task {description} of {hours} hour(s) has been performed.");
    }
}
