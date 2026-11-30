public class Ticket
{
    private static int nextId;

    public int TicketId { get; }
    public string MovieName { get; }
    public decimal Price { get; private set; }
    public decimal PriceAfterTax => Price * 1.14m;

    public Ticket(string movieName, decimal price)
    {
        if (string.IsNullOrWhiteSpace(movieName))
            throw new ArgumentException("Movie name is required.", nameof(movieName));

        MovieName = movieName.Trim();
        SetPrice(price);
        TicketId = ++nextId;
    }

    public void SetPrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive.");

        Price = price;
    }

    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        if (basePrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Base price must be positive.");
        if (multiplier <= 0)
            throw new ArgumentOutOfRangeException(nameof(multiplier), "Multiplier must be positive.");

        SetPrice(basePrice * multiplier);
    }

    public virtual void PrintTicket()
    {
        Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price:0.##} EGP | After Tax: {PriceAfterTax:0.00} EGP");
    }
}
