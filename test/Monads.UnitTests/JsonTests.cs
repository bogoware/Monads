using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bogoware.Monads.UnitTests;

public record Customer(string Name, Maybe<string> Surname, Maybe<int> Age = default);

public record Card(Maybe<Customer> Owner);

// The generator does not look inside a Maybe: the types of the values that nothing else uses are listed too
[JsonSerializable(typeof(Customer)), JsonSerializable(typeof(int))]
public partial class CustomerJson : JsonSerializerContext;

public class JsonTests
{
    [Fact]
    public void Maybe_is_its_value_or_null()
    {
        JsonSerializer.Serialize(new Customer("Ada", "Lovelace", 36)).Should().Be("""{"Name":"Ada","Surname":"Lovelace","Age":36}""");
        JsonSerializer.Serialize(new Customer("Ada", None.Instance)).Should().Be("""{"Name":"Ada","Surname":null,"Age":null}""");
        JsonSerializer.Serialize(Maybe.Some(5)).Should().Be("5");
        JsonSerializer.Serialize(Maybe.None<int>()).Should().Be("null");
    }

    [Theory]
    [InlineData("""{"Name":"Ada","Surname":"Lovelace","Age":36}""", "Lovelace", 36)]
    [InlineData("""{"Name":"Ada","Surname":null,"Age":null}""", null, null)]
    [InlineData("""{"Name":"Ada"}""", null, null)]
    public void Value_null_and_missing_are_read(string json, string? surname, int? age)
        => JsonSerializer.Deserialize<Customer>(json).Should().Be(new Customer("Ada", surname, Maybe.From(age)));

    [Fact]
    public void Maybe_of_an_object_and_a_list_of_Maybes_come_back()
    {
        var card = new Card(new Customer("Ada", "Lovelace", 36));
        JsonSerializer.Deserialize<Card>(JsonSerializer.Serialize(card)).Should().Be(card);

        Maybe<int>[] numbers = [1, None.Instance, 3];
        JsonSerializer.Serialize(numbers).Should().Be("[1,null,3]");
        JsonSerializer.Deserialize<Maybe<int>[]>("[1,null,3]").Should().Equal(numbers);
    }

    [Fact]
    public void Options_apply_to_the_value()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        JsonSerializer.Serialize(Maybe.Some(new Customer("Ada", "L")), options).Should().Be("""{"name":"Ada","surname":"L","age":null}""");
    }

    [Fact]
    public void Generated_serializer_works_too()
    {
        var customer = new Customer("Ada", "Lovelace", 36);
        var json = JsonSerializer.Serialize(customer, CustomerJson.Default.Customer);

        json.Should().Be("""{"Name":"Ada","Surname":"Lovelace","Age":36}""");
        JsonSerializer.Deserialize(json, CustomerJson.Default.Customer).Should().Be(customer);
    }

    [Fact]
    public void Wrong_type_is_a_JsonException()
        => FluentActions.Invoking(() => JsonSerializer.Deserialize<Maybe<int>>("\"x\"")).Should().Throw<JsonException>();

    [Fact]
    public void Result_says_to_match_it_first()
    {
        FluentActions.Invoking(() => JsonSerializer.Serialize(Result.Success(5))).Should().Throw<NotSupportedException>().WithMessage("*Match*");
        FluentActions.Invoking(() => JsonSerializer.Deserialize<Result<int>>("5")).Should().Throw<NotSupportedException>().WithMessage("*Match*");
        FluentActions.Invoking(() => JsonSerializer.Serialize(new[] { Result.Success(5) })).Should().Throw<NotSupportedException>().WithMessage("*Match*");
    }
}
