namespace Module07.ClassesAndObjects;

// The class template from the slides
public class MyClass
{
    public int a;
    public string b = "";

    public void MyMethod()
    {
        Console.WriteLine("Hello world");
    }
}

// When we define NO constructor, C# gives us a default (parameterless) constructor for free.
// As soon as we add any other constructor, the default one is no longer generated.
public class Pie
{
    public string name = "Apple pie";
    public double price = 12.5;
}

// Primary constructor (C# 12): the parameters are available throughout the class body
public class Customer(string name, int age)
{
    public string Name = name;

    public void Introduce()
    {
        Console.WriteLine($"Hi, I'm {Name} and I'm {age} years old.");
    }
}
