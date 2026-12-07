namespace Module11.ObjectOrientation.HR;

public class Developer : Employee
{
    private string currentProject = string.Empty;

    public Developer(string firstName, string lastName, string email, DateTime birthDay, double? hourlyRate)
        : base(firstName, lastName, email, birthDay, hourlyRate)
    {
    }

    public string CurrentProject
    {
        get { return currentProject; }
        set { currentProject = value; }
    }
}
