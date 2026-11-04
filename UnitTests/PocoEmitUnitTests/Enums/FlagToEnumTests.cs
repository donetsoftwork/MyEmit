using PocoEmit;
using PocoEmitUnitTests.Supports;

namespace PocoEmitUnitTests.Enums;

public class FlagToEnumTests : PocoConvertTestBase
{
    [Fact]
    public void ShouldMapFlagsEnumByMatchingNames()
    {
        var expression = _poco.BuildConverter<DaysOfWeek, DaysOfWeekDTO>();
        var code = FastExpressionCompiler.ToCSharpPrinter.ToCSharpString(expression);
        Assert.NotNull(code);
        var dto = _poco.Convert<DaysOfWeek, DaysOfWeekDTO>(DaysOfWeek.Monday | DaysOfWeek.Wednesday);
        Assert.Equal(DaysOfWeekDTO.monday, dto);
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
