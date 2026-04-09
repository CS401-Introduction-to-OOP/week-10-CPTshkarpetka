namespace week_10_CPTshkarpetka;

public enum EventType { Combat, Exploration, Rest, Trade }

public class Event
{
    public int TurnNumber { get; set; }
    public string Description { get; set; }
    public EventType Type { get; set; }
    public string Changes { get; set; }

    public Event(int turnNumber, string description, EventType type, string changes)
    {
        TurnNumber = turnNumber;
        Description = description;
        Type = type;
        Changes = changes;
    }
}