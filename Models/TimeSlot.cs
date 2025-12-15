namespace BlazorApp.Models;

public class TimeSlot
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }

    public TimeSpan Duration => End - Start;

    public bool IsValid()
    {
        return Start < End;
    }

    public bool Intersects(Event ev)
    {
        return Start < ev.End && End > ev.Start;
    }
}
