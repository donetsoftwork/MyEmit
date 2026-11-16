namespace PocoEmitUnitTests;

public class TypeTest
{
    [Fact]
    public void Nullable()
    {
        int? nullableInt = null;
        Assert.Null(nullableInt);
        string? nullableString = null;
        Assert.Null(nullableString);
    }
    [Fact]
    public void IsValueType()
    {
        Assert.True(typeof(int).IsValueType);
        Assert.True(typeof(int?).IsValueType);
        Assert.True(typeof(DateTime).IsValueType);
        Assert.True(typeof(DateTime?).IsValueType);
        Assert.False(typeof(string).IsValueType);
        Assert.False(typeof(object).IsValueType);
    }
    [Fact]
    public void Struct()
    {
        StructPoint point = default;
        Assert.Equal(0, point.X);
        Assert.Equal(0, point.Y);
    }
    [Fact]
    public void Record()
    {
        Point point = default!;
        Assert.Null(point);
    }

    public readonly record struct StructPoint(int X, int Y);
    public record Point(int X, int Y);
}
