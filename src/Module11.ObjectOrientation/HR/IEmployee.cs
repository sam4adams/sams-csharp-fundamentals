namespace Module11.ObjectOrientation.HR;

// An interface defines a contract: every class that implements it must provide these members.
// We can't create an instance of an interface (new IEmployee() does not compile),
// but we can use it as a type: IEmployee e1 = new Manager(...);
public interface IEmployee
{
    double ReceiveWage(bool resetHours = true);
    void GiveBonus();
    void PerformWork();
    void PerformWork(int numberOfHours);
    void DisplayEmployeeDetails();
    void GiveCompliment();
}
