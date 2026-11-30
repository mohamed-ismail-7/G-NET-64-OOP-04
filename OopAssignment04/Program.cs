if (args.Contains("--theory"))
{
    TheoryAnswers.Print();
    return;
}

Cinema cinema = new("Examiqo Cinema");
cinema.OpenCinema();

StandardTicket standard = new("Inception", 100m, "A-5");
VIPTicket vip = new("Avengers", 200m, true);
IMAXTicket imax = new("Dune", 180m, false);

Console.WriteLine("========== SetPrice Test ==========");
standard.SetPrice(150m);
Console.WriteLine($"Setting price directly: {standard.Price:0.##}");
standard.SetPrice(100m, 1.5m);
Console.WriteLine($"Setting price with multiplier: 100 x 1.5 = {standard.Price:0.##}");

cinema.AddTicket(standard);
cinema.AddTicket(vip);
cinema.AddTicket(imax);
cinema.PrintAllTickets();

Console.WriteLine("========== Process Single Ticket ==========");
ProcessTicket(vip);
cinema.CloseCinema();

static void ProcessTicket(Ticket ticket)
{
    ticket.PrintTicket();
}
