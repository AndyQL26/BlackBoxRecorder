using System;
using System.Collections.Generic;

public class BlackBox
{
    private List<FlightEvent> events = new List<FlightEvent>();

    public void AddEvent(string type, string description)
    {
        events.Add(new FlightEvent(type, description));
    }

    public void ShowLog()
    {
        Console.Clear();
        Console.WriteLine("=== BLACK BOX FLIGHT LOG ===");

        if (events.Count == 0)
        {
            Console.WriteLine("No events recorded.");
        }
        else
        {
            foreach (FlightEvent flightEvent in events)
            {
                Console.WriteLine(flightEvent);
            }
        }

        Pause();
    }

    public int GetEventCount()
    {
        return events.Count;
    }

    public List<FlightEvent> GetEvents()
    {
        return events;
    }

    private void Pause()
    {
        Console.WriteLine("\nPress ENTER to continue...");
        Console.ReadLine();
    }
}