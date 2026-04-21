namespace PocoEmit.MapperUnitTests.Supports;

public class CustomerDTO
{
    public string CustomerName { get; set; }

    public string CustomerCities { get; set; }
}

public record Customer(string Name, string City);
