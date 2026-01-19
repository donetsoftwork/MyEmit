using PocoEmit;
using PocoEmit.Converters;

namespace PocoEmitUnitTests;

public class CloneConverterTests
{
    [Fact]
    public void Clone()
    {
        var cloner = CloneConverter.GetCloner<CloneType>();
        Assert.NotNull(cloner);
        var func = cloner.CompileFunc<CloneType, CloneType>();
        Assert.NotNull(func);
        CloneType source = new(nameof(CloneType));
        var dest = func(source);
        Assert.NotNull(source);
    }
    [Fact]
    public void Clone2()
    {
        var cloner = CloneConverter.GetCloner<CloneType2>();
        Assert.NotNull(cloner);
        var func = cloner.CompileFunc<CloneType2, CloneType2>();
        Assert.NotNull(func);
        CloneType2 source = new(nameof(CloneType2));
        var dest = func(source);
        Assert.NotNull(source);
    }
    [Fact]
    public void Clone3()
    {
        var cloner = CloneConverter.GetCloner<CloneType3>();
        Assert.NotNull(cloner);
        var func = cloner.CompileFunc<CloneType3, CloneType3>();
        Assert.NotNull(func);
        CloneType3 source = new(nameof(CloneType3));
        var dest = func(source);
        Assert.NotNull(source);
    }
    class CloneType(string name) : ICloneable
    {
        public string Name { get; } = name;
        public object Clone()
            => MemberwiseClone();
    }
    class CloneType2(string name) : ICloneable
    {
        public string Name { get; } = name;
        object ICloneable.Clone()
            => MemberwiseClone();
    }
    class CloneType3(string name) : ICloneable
    {
        public string Name { get; } = name;
        public CloneType3 Clone()
            => new(Name);
        object ICloneable.Clone()
            => Clone();
    }
}
