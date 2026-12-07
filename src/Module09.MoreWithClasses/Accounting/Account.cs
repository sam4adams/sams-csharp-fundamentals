namespace Module09.MoreWithClasses.Accounting;

// A positional record: a reference type aimed at "just" holding data.
// The compiler generates a constructor, read-only (init) properties, value-based equality and ToString().
//   public record Account;            -> record (class)
//   public record class Account;      -> same thing, explicit
//   public record struct Account;     -> value-type record
public record Account(string AccountNumber);

// The same idea for an employee, used to compare records and classes in the demo
public record EmployeeRecord(string FirstName, string LastName);
