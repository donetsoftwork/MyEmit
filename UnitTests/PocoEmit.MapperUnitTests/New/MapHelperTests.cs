using Hand.Maping;
using PocoEmit.MapperUnitTests.Supports;

namespace PocoEmit.MapperUnitTests.New;

public class MapHelperTests : MapHelperBaseTests
{
    [Fact]
    public void ConfigureMap()
    {
        IMapper mapper = Mapper.Create();
        mapper.ConfigureMap<AutoUserDTO, User>();
        var source = new AutoUserDTO{ UserId = "111", UserName = "Jxj1"  };
        var converter = mapper.GetConverter<AutoUserDTO, User>();
        Assert.NotNull(converter);
        var result = converter.Convert(source);
        Assert.NotNull(result);
        // ConfigureMap默认把类名作为前缀
        Assert.Equal(source.UserId, result.Id.ToString());
        Assert.Equal(source.UserName, result.Name);
    }
    [Fact]
    public void AddPrefix()
    {
        IMapper mapper = Mapper.Create();
        mapper.ConfigureMap<AutoUserDTO, UserEntity>()
            .Source
            .AddPrefix("User");
        var source = new AutoUserDTO { UserId = "222", UserName = "Jxj2" };
        var converter = mapper.GetConverter<AutoUserDTO, UserEntity>();
        Assert.NotNull(converter);
        var result = converter.Convert(source);
        Assert.NotNull(result);
        Assert.Equal(source.UserId, result.Id.ToString());
        Assert.Equal(source.UserName, result.UserName);
    }
    [Fact]
    public void UseConvertFunc()
    {
        IMapper mapper = Mapper.Create();
        mapper.ConfigureMap<UserDTO, User>()
            .UseConvertFunc(source => new User { Id= source.Id, Name = source.Name });

        var source = new UserDTO { Id = 333, Name = "Jxj3" };
        var converter = mapper.GetConverter<UserDTO, User>();
        Assert.NotNull(converter);
        var result = converter.Convert(source);
        Assert.NotNull(result);
        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.Name, result.Name);
    }
    [Fact]
    public void AddPrefix2()
    {
        IMapper mapper = Mapper.Create();
        mapper.ConfigureMap<AutoUserDTO, UserCustomDTO>()
            .Source
            .AddPrefix("User")
            .Dest
            .AddPrefix("U");
        var source = new AutoUserDTO { UserId = "444", UserName = "Jxj4" };
        var converter = mapper.GetConverter<AutoUserDTO, UserCustomDTO>();
        Assert.NotNull(converter);
        var result = converter.Convert(source);
        Assert.NotNull(result);
        Assert.Equal(source.UserId, result.UId.ToString());
        Assert.Equal(source.UserName, result.UName);
    }
    [Fact]
    public void Replace()
    {
        IMapper mapper = Mapper.Create();
        mapper.ConfigureMap<AutoUserDTO, UserCustomDTO>()
            .Source
            .AddPrefix("User", "U");
        var source = new AutoUserDTO { UserId = "555", UserName = "Jxj5" };
        var converter = mapper.GetConverter<AutoUserDTO, UserCustomDTO>();
        Assert.NotNull(converter);
        var result = converter.Convert(source);
        Assert.NotNull(result);
        Assert.Equal(source.UserId, result.UId.ToString());
        Assert.Equal(source.UserName, result.UName);
    }
    [Fact]
    public void Replace2()
    {
        IMapper mapper = Mapper.Create();
        mapper.ConfigureMap<AutoUserDTO, UserCustomDTO>()
            .Dest
            .AddPrefix("U", "User");
        var source = new AutoUserDTO { UserId = "555", UserName = "Jxj5" };
        var converter = mapper.GetConverter<AutoUserDTO, UserCustomDTO>();
        Assert.NotNull(converter);
        var result = converter.Convert(source);
        Assert.NotNull(result);
        Assert.Equal(source.UserId, result.UId.ToString());
        Assert.Equal(source.UserName, result.UName);
    }
    [Fact]
    public void SuffixReplace()
    {
        IMapper mapper = Mapper.Create();
        mapper.ConfigureMap<Customer, CustomerDTO>()
            .Source
            .AddSuffix("y", "ies");
        var source = new Customer("Jxj", "北京");
        var converter = mapper.GetConverter<Customer, CustomerDTO>();
        Assert.NotNull(converter);
        var result = converter.Convert(source);
        Assert.NotNull(result);
        Assert.Equal(source.Name, result.CustomerName);
        Assert.Equal(source.City, result.CustomerCities);
    }
    [Fact]
    public void AddProjection()
    {
        IMapper mapper = Mapper.Create();
        mapper.ConfigureMap<ProductJson, Product>()
            .Source
            .AddProjection(Projection.Replace("Nume", "Name", comparison: StringComparison.Ordinal))
            .AddProjection(Projection.Replace("nume", "name", comparison: StringComparison.Ordinal));
        var source = new ProductJson { CityNume = "北京", ProductNumeCount = 999 };
        var converter = mapper.GetConverter<ProductJson, Product>();
        Assert.NotNull(converter);
        var result = converter.Convert(source);
        Assert.NotNull(result);
        Assert.Equal(source.CityNume, result.CityName);
        Assert.Equal(source.ProductNumeCount, result.ProductNameCount);
    }
}
