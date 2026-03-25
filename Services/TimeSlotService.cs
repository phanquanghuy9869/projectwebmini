namespace LMS.Api.Services;

public interface ITimeSlotService
{
    (TimeSpan Start, TimeSpan End) ParseTimeSlot(string timeSlot);
    bool DoesOverlap(string slot1, string slot2);
}

public class TimeSlotService : ITimeSlotService
{
    public (TimeSpan Start, TimeSpan End) ParseTimeSlot(string timeSlot)
    {
        var parts = timeSlot.Split('-');
        if (parts.Length != 2)
            throw new ArgumentException("Invalid time slot format. Expected 'HH:MM-HH:MM'");

        var start = TimeSpan.Parse(parts[0].Trim());
        var end = TimeSpan.Parse(parts[1].Trim());
        return (start, end);
    }

    public bool DoesOverlap(string slot1, string slot2)
    {
        var (s1, e1) = ParseTimeSlot(slot1);
        var (s2, e2) = ParseTimeSlot(slot2);
        return s1 < e2 && s2 < e1;
    }
}
