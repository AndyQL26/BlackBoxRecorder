public class FlightEvent
{
    public DateTime Time { get; private set; }
    public string Type { get; private set; }
    public string Description { get; private set; }

    public FlightEvent(string type, string description)
    {
        Time = DateTime.Now;
        Type = type;
        Description = description;
    }

    public override string ToString()
    {
        return $"[{Time:HH:mm:ss}] {Type}: {Description}";
    }
}