public static class TheoryAnswers
{
    public static void Print()
    {
        Console.WriteLine("Q1. Static binding is resolved at compile time, such as choosing a SetPrice overload by its arguments. Dynamic binding is resolved at runtime: a virtual PrintTicket call uses the actual ticket type.");
        Console.WriteLine("Q2. Overloading uses the same method name with different parameter lists. Overriding replaces a base class virtual method in a derived class with the same signature.");
        Console.WriteLine("Q3. virtual allows a base method to be overridden; override provides the derived implementation; abstract requires a derived implementation; sealed override prevents further overrides. The new keyword hides a method instead of overriding it, and base calls the parent implementation.");
    }
}
