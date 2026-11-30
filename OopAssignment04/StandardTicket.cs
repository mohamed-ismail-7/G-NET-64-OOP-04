public sealed class StandardTicket : Ticket
{
    public string SeatNumber { get; }

    public StandardTicket(string movieName, decimal price, string seatNumber)
        : base(movieName, price)
    {
        if (string.IsNullOrWhiteSpace(seatNumber))
            throw new ArgumentException("Seat number is required.", nameof(seatNumber));

        SeatNumber = seatNumber.Trim();
    }

    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"  Seat: {SeatNumber}");
    }
}
