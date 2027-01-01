// Written for version 11: it compiles with Bogoware.Monads 11.5.2
using Bogoware.Monads;

namespace Sample.Orders;

public class PaymentError(string message) : Error
{
    public override string Message { get; } = message;
}

public class StockError : Error
{
    public override string Message { get; }
    public int Missing { get; }

    public StockError(string message, int missing)
    {
        Message = message;
        Missing = missing;
    }
}

public record Order(int Id, string? Coupon, decimal Total);

public class OrderService(List<Order> orders, Action<string> log)
{
    public Result<Order> Find(int id)
        => orders.Where(o => o.Id == id).ToMaybe().MapToResult(() => new LogicError("No such order"));

    public Maybe<string> Coupon(Order order) => order.Coupon.Where(c => c.StartsWith("SUMMER"));

    public Maybe<Order> Expensive(Order order) => order.WhereNot(o => o.Total < 100);

    public async Task<Result<Order>> Pay(int id)
        => await PayOnline(id)
            .RecoverWith(async o => await Task.FromResult(o.Total > 0), new LogicError("Nothing to pay"))
            .Map(() => new PaymentError("The payment failed") as Error)
            .IfSuccess(o => log($"Paid {o.Id}"))
            .IfFailure(e => log(e.Message));

    private Task<Result<Order>> PayOnline(int id) => Task.FromResult(Find(id));

    public string Describe(int id)
    {
        var order = Find(id);
        order.IfSuccess(o => log(o.Coupon ?? "no coupon")).Execute(() => log("done"));
        if (order.IsFailure) return order.Error.Message;

        var total = Result.Execute(() => order.Value.Total / orders.Count);
        return total.Match("computed", "failed");
    }

    public int CouponLength(Order order)
    {
        var coupon = Coupon(order);
        coupon.IfSome(c => log(c)).IfNone(() => log("none"));
        return coupon.IsSome ? coupon.Value!.Length : 0;
    }
}
