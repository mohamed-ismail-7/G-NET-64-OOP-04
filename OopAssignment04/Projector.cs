using System;

public sealed class Projector
{
    public bool IsRunning { get; private set; }

    public void Start()
    {
        IsRunning = true;
        Console.WriteLine("Projector started.");
    }

    public void Stop()
    {
        IsRunning = false;
        Console.WriteLine("Projector stopped.");
    }
}
