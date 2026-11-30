public class Cinema
{
    private readonly Projector projector = new();
    private readonly Ticket?[] tickets = new Ticket?[20];

    public string CinemaName { get; }

    public Cinema(string cinemaName)
    {
        if (string.IsNullOrWhiteSpace(cinemaName))
            throw new ArgumentException("Cinema name is required.", nameof(cinemaName));

        CinemaName = cinemaName.Trim();
    }

    public bool AddTicket(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] is null)
            {
                tickets[i] = ticket;
                return true;
            }
        }

        return false;
    }

    public void PrintAllTickets()
    {
        Console.WriteLine("========== All Tickets ==========");
        foreach (Ticket? ticket in tickets)
            ticket?.PrintTicket();
    }

    public void OpenCinema()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine("========== Cinema Closed ==========");
        projector.Stop();
    }
}
