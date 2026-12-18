namespace AdSlots;

public record Campaign(string Name, int Earliest, int Duration, int Priority);
public record Plan(int Capacity, int Hour, Campaign[] Campaigns);
public record Placement(string Name, int Lane, int Start, int End);
public record Dispatch(int Hour, string Name, string Action);
public record Schedule(List<Placement> Placements, List<string> Waiting, Dispatch[] Events);

public static class Scheduler
{
    public const int Open = 8, Close = 20;

    // Priority first. Preserve submission order for ties. Ranges are half-open.
    public static Schedule Build(Plan plan)
    {
        if (plan.Capacity is < 1 or > 4 || plan.Hour is < Open or > Close ||
            plan.Campaigns is null or { Length: > 32 })
            throw new ArgumentException("Choose 1 to 4 channels and a time between 08:00 and 20:00.");

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var placements = new List<Placement>();
        var waiting = new List<string>();
        foreach (var item in plan.Campaigns)
            if (item is null || string.IsNullOrWhiteSpace(item.Name) || item.Name.Length > 30 ||
                !names.Add(item.Name.Trim()) || item.Duration is < 1 or > 12 ||
                item.Earliest is < Open or >= Close || item.Priority is < 1 or > 5)
                throw new ArgumentException("Check campaign names, durations, start hours and priorities.");

        foreach (var item in plan.Campaigns.OrderByDescending(c => c.Priority))
        {
            var slot = FindSlot(item, plan.Capacity, placements);
            if (slot is null) waiting.Add(item.Name);
            else placements.Add(slot);
        }
        var events = placements.SelectMany(p => new[]
        {
            new Dispatch(p.Start, p.Name, "Publish"),
            new Dispatch(p.End, p.Name, "Remove")
        }).Where(x => x.Hour <= plan.Hour)
          .OrderBy(x => x.Hour).ThenBy(x => x.Action == "Remove" ? 0 : 1).ToArray();
        return new(placements, waiting, events);
    }

    private static Placement? FindSlot(Campaign item, int capacity, List<Placement> assigned)
    {
        for (int hour = item.Earliest; hour + item.Duration <= Close; hour++)
        for (int lane = 0; lane < capacity; lane++)
        {
            int end = hour + item.Duration;
            if (!assigned.Any(p => p.Lane == lane && p.Start < end && p.End > hour))
                return new(item.Name, lane, hour, end);
        }
        return null;
    }
}
