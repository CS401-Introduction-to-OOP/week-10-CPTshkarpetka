using System.Collections;

namespace week_10_CPTshkarpetka;

public class EventLog : IEnumerable<Event>
{
    private List<Event> events = new List<Event>();

    public EventLog(List<Event>? initialEvents = null)
    {
        if (initialEvents != null)
        {
            events.AddRange(initialEvents);
        }
    }

    public void Add(Event e)
    {
        events.Add(e);
    }

    public void Remove(Event e)
    {
        events.Remove(e);
    }

    public IEnumerator<Event> GetEnumerator()
    {
        foreach (var e in events)
        {
            yield return e;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    public IEnumerable<Event> GetEventsByType(EventType type)
    {
        foreach (var e in events)
        {
            if (e.Type == type)
            {
                yield return e;
            }
        }
    }

    public IEnumerable<Event> GetLastNEvents(int n)
    {
        var lastEvents = events.Skip(Math.Max(0, events.Count - n));
        foreach (var e in lastEvents)
        {
            yield return e;
        }
    }
}