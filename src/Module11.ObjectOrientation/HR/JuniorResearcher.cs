namespace Module11.ObjectOrientation.HR;

// Inheritance can be more than one level deep: JuniorResearcher -> Researcher -> Employee
public class JuniorResearcher : Researcher
{
    public JuniorResearcher(string firstName, string lastName, string email, DateTime birthDay, double? hourlyRate)
        : base(firstName, lastName, email, birthDay, hourlyRate)
    {
    }
}
