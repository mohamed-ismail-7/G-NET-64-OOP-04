public sealed class IMAXTicket : Ticket
{
    public bool Is3D { get; }

    public IMAXTicket(string movieName, decimal price, bool is3D)
        : base(movieName, price + (is3D ? 30m : 0m))
    {
        Is3D = is3D;
    }

    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"  IMAX 3D: {(Is3D ? "Yes" : "No")}");
    }
}
