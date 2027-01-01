using FsCheck;
using FsCheck.Fluent;

namespace Bogoware.Monads.UnitTests;

/// <summary>
/// The laws that let a chain be read, split and regrouped without changing its result, checked on random values and
/// functions. Half of the functions' results, more or less, are a <c>None</c> or a failure. On a <see cref="Maybe{T}"/> the
/// composition of two <c>Map</c>s holds for functions that do not give <c>null</c>, which becomes a <c>None</c>.
/// </summary>
public class MonadLawsTests
{
    private static Result<int> ToResult(int value)
        => value % 2 == 0 ? value : new LogicError($"odd {value}");

    private static Maybe<int> ToMaybe(int value) => value % 2 == 0 ? value : None.Instance;

    private static void Check(Func<int, Func<int, int>, Func<int, int>, bool> law)
        => Prop.ForAll(law).QuickCheckThrowOnFailure();

    private static bool Same<T>(Result<T> left, Result<T> right) => left == right;

    [Fact]
    public void Result_left_identity()
        => Check((x, f, _) => Same(Result.Success(x).Bind(v => ToResult(f(v))), ToResult(f(x))));

    [Fact]
    public void Result_right_identity() => Check((x, _, _) => Same(ToResult(x).Bind(Result.Success), ToResult(x)));

    [Fact]
    public void Result_associativity() => Check((x, f, g) => Same(
        ToResult(x).Bind(v => ToResult(f(v))).Bind(v => ToResult(g(v))),
        ToResult(x).Bind(v => ToResult(f(v)).Bind(w => ToResult(g(w))))));

    [Fact]
    public void Result_map_composes()
        => Check((x, f, g) => Same(ToResult(x).Map(f).Map(g), ToResult(x).Map(v => g(f(v)))));

    [Fact]
    public void Result_query_is_Bind_and_Map() => Check((x, f, g) => Same(
        from a in ToResult(x) from b in ToResult(f(a)) from c in ToResult(g(b)) select (a, b, c),
        ToResult(x).Bind(a => ToResult(f(a)).Bind(b => ToResult(g(b)).Map(c => (a, b, c))))));

    [Fact]
    public void Maybe_left_identity()
        => Check((x, f, _) => Maybe.Some(x).Bind(v => ToMaybe(f(v))) == ToMaybe(f(x)));

    [Fact]
    public void Maybe_right_identity() => Check((x, _, _) => ToMaybe(x).Bind(v => Maybe.Some(v)) == ToMaybe(x));

    [Fact]
    public void Maybe_associativity() => Check((x, f, g) =>
        ToMaybe(x).Bind(v => ToMaybe(f(v))).Bind(v => ToMaybe(g(v)))
        == ToMaybe(x).Bind(v => ToMaybe(f(v)).Bind(w => ToMaybe(g(w)))));

    [Fact]
    public void Maybe_map_composes()
        => Check((x, f, g) => ToMaybe(x).Map(f).Map(g) == ToMaybe(x).Map(v => g(f(v))));

    [Fact]
    public void Maybe_query_is_Bind_and_Map() => Check((x, f, g) =>
        (from a in ToMaybe(x) from b in ToMaybe(f(a)) where b > 0 from c in ToMaybe(g(b)) select (a, b, c))
        == ToMaybe(x).Bind(a => ToMaybe(f(a)).Bind(b => b > 0 ? ToMaybe(g(b)).Map(c => (a, b, c)) : Maybe.None<(int a, int b, int c)>())));
}
