using BenchmarkDotNet.Attributes;

namespace PocoEmitBench;

[MemoryDiagnoser, SimpleJob(launchCount: 2, warmupCount: 10, iterationCount: 10, invocationCount: 1000000000)]
public class HasFlagBench
{
    private readonly DaysOfWeek _week = DaysOfWeek.Monday;

    [Benchmark(Baseline = true)]
    public DaysOfWeekDTO HasFlag()
    {
        return HasFlag(_week);
    }
    [Benchmark]
    public DaysOfWeekDTO Bitwise()
    {
        return Bitwise(_week);
    }

    public static DaysOfWeekDTO HasFlag(DaysOfWeek week)
    {
        if (week.HasFlag(DaysOfWeek.Sunday))
            return DaysOfWeekDTO.sunday;
        if (week.HasFlag(DaysOfWeek.Monday))
            return DaysOfWeekDTO.monday;
        if (week.HasFlag(DaysOfWeek.Tuesday))
            return DaysOfWeekDTO.tuesday;
        if (week.HasFlag(DaysOfWeek.Wednesday))
            return DaysOfWeekDTO.wednesday;
        if (week.HasFlag(DaysOfWeek.Thursday))
            return DaysOfWeekDTO.thursday;
        if (week.HasFlag(DaysOfWeek.Friday))
            return DaysOfWeekDTO.friday;
        if (week.HasFlag(DaysOfWeek.Saturday))
            return DaysOfWeekDTO.saturday;

        return default;
    }
    public static DaysOfWeekDTO Bitwise(DaysOfWeek source)
    {
        int week = (int)source;
        if ((week & 2) == 2)
            return DaysOfWeekDTO.sunday;
        if ((week & 4) == 4)
            return DaysOfWeekDTO.monday;
        if ((week & 8) == 8)
            return DaysOfWeekDTO.tuesday;
        if ((week & 16) == 16)
            return DaysOfWeekDTO.wednesday;
        if ((week & 32) == 32)
            return DaysOfWeekDTO.thursday;
        if ((week & 64) == 64)
            return DaysOfWeekDTO.friday;
        if ((week & 128) == 128)
            return DaysOfWeekDTO.saturday;

        return default;
    }

    [Flags]
    public enum DaysOfWeek
    {
        Sunday = 1,
        Monday = 1 << 1,
        Tuesday = 1 << 2,
        Wednesday = 1 << 3,
        Thursday = 1 << 4,
        Friday = 1 << 5,
        Saturday = 1 << 6,
    }
    [Flags]
    public enum DaysOfWeekDTO
    {
        monday = 1,
        tuesday = 1 << 1,
        wednesday = 1 << 2,
        thursday = 1 << 3,
        friday = 1 << 4,
        saturday = 1 << 5,
        sunday = 1 << 6,
    }
}
