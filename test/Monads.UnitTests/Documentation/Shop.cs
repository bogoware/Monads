// What the examples of the documentation use without showing it. DocumentationTests adds the usings.

public record Author(int Id, string Name);
public record Book(string Title, decimal Price, Maybe<string> Subtitle = default);
public record Customer(string Name, string Email, Maybe<string> Phone = default);
public record Order(int Id, Customer Customer, decimal Total);
public record Receipt(int OrderId, decimal Total);

public class OutOfStock(string title) : LogicError($"'{title}' is out of stock")
{
    public string Title { get; } = title;
}

public partial class Shop
{
    static readonly Order order = new(1, new("Ada", "ada@example.com"), 10);
    static readonly List<Result<Order>> orders = [order];
    static readonly string name = "Ada";

    static Result<Order> FindOrder(int id) => order;
    static Task<Result<Order>> FindOrderAsync(int id) => Task.FromResult(FindOrder(id));
    static Result<Order> CheckStock(Order order) => order;
    static Result<Receipt> Pay(Order order) => new Receipt(order.Id, order.Total);
    static Task<Result<Receipt>> PayAsync(Order order) => Task.FromResult(Pay(order));
    static Result<Order> Save(Order order) => order;
    static Task<Result<Order>> SaveAsync(Order order) => Task.FromResult(Save(order));
    static Task SendReceiptAsync(Receipt receipt) => Task.CompletedTask;
    static Task<decimal> LoadPriceAsync(Order order) => Task.FromResult(order.Total);
    static Result<decimal> LoadPriceFromCache(string title) => 10m;

    static Maybe<Customer> FindCustomer(int id) => order.Customer;
    static string LoadDefaultPhone() => "";
    static Maybe<Author> FindAuthor(int id) => new Author(id, "Tolkien");
    static Task<Maybe<Author>> FindAuthorAsync(int id) => Task.FromResult(FindAuthor(id));
    static Task<bool> IsActiveAsync(Author author) => Task.FromResult(true);
    static Maybe<Book> FindLatestBook(Author author) => new Book("The Hobbit", 10);
    static Maybe<Book> FindBook(string title) => new Book(title, 10);
    static IAsyncEnumerable<Maybe<Book>> ReadBooks() => new[] { FindBook("Dune") }.ToAsyncEnumerable();
    static Task<string> TranslateAsync(string title, CancellationToken token = default) => Task.FromResult(title);

    static void Log(object message) { }
}
