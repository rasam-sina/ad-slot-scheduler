using AdSlots;

public class SchedulerTests
{
    private static Campaign[] Sample => [new("A", 8, 3, 1), new("B", 8, 5, 2), new("C", 10, 5, 1)];

    [Fact]
    public void PreservesPriorityAndQueuesOverflow()
    {
        var schedule = Scheduler.Build(new(1, 20, Sample));
        Assert.Equal("B", schedule.Placements[0].Name);
        Assert.Equal(13, schedule.Placements[1].Start);
        Assert.Equal("C", Assert.Single(schedule.Waiting));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void NeverDoubleBooks(int capacity)
    {
        var plan = Scheduler.Build(new(capacity, 20, Sample));
        for (int hour = 8; hour < 20; hour++)
        {
            var lanes = plan.Placements.Where(p => p.Start <= hour && hour < p.End)
                .Select(p => p.Lane).ToArray();
            Assert.Equal(lanes.Length, lanes.Distinct().Count());
            Assert.All(lanes, x => Assert.InRange(x, 0, capacity - 1));
        }
    }

    [Fact]
    public void EndBeforeStartAtBoundary()
    {
        var events = Scheduler.Build(new(1, 13, Sample)).Events;
        Assert.Equal(["Publish", "Remove", "Publish"], events.Select(x => x.Action).ToArray());
    }

    [Fact]
    public void ReplayIsDeterministic()
    {
        var plan = new Plan(2, 20, Sample);
        var log = Scheduler.Build(plan).Events;
        Assert.Equal(log, Scheduler.Build(plan).Events);
        Assert.Equal(log.Length, log.Distinct().Count());
    }

    [Fact]
    public void RejectsDuplicateNames() => Assert.Throws<ArgumentException>(() =>
        Scheduler.Build(new(2, 12, [Sample[0], Sample[0]])));
}
