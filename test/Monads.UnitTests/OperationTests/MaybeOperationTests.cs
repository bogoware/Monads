namespace Bogoware.Monads.UnitTests.OperationTests;

/// <summary>One test for each operation on a <see cref="Maybe{T}"/>, with all the forms it has.</summary>
public class MaybeOperationTests
{
    private static readonly Maybe<string> _some = "abc";
    private static readonly Maybe<string> _none = None.Instance;
    private static readonly Maybe<Unit> _done = Unit.Instance;
    private static readonly LogicError _error = new("missing");

    private static Task<Maybe<string>> SomeTask => Forms.Later(_some);
    private static Task<Maybe<string>> NoneTask => Forms.Later(_none);

    [Fact]
    public async Task Map_changes_the_value()
    {
        await Forms.AllGive(Maybe.Some(3),
            _some.Map(s => s.Length), _some.Map(s => Forms.Later(s.Length)), _some.Map(s => Forms.LaterValue(s.Length)),
            _some.Map(s => (int?)s.Length), _some.Map(s => Forms.Later((int?)s.Length)), _some.Map(s => Forms.LaterValue((int?)s.Length)),
            _some.Map(() => 3), _some.Map(() => Forms.Later(3)), _some.Map(() => Forms.LaterValue(3)),
            _some.Map(() => (int?)3), _some.Map(() => Forms.Later((int?)3)), _some.Map(() => Forms.LaterValue((int?)3)),
            _some.Map(3), _some.Map((int?)3),
            SomeTask.Map(s => s.Length), SomeTask.Map(s => Forms.Later(s.Length)), SomeTask.Map(s => Forms.LaterValue(s.Length)),
            SomeTask.Map(s => (int?)s.Length), SomeTask.Map(s => Forms.Later((int?)s.Length)), SomeTask.Map(s => Forms.LaterValue((int?)s.Length)),
            SomeTask.Map(() => 3), SomeTask.Map(() => Forms.Later(3)), SomeTask.Map(() => Forms.LaterValue(3)),
            SomeTask.Map(() => (int?)3), SomeTask.Map(() => Forms.Later((int?)3)), SomeTask.Map(() => Forms.LaterValue((int?)3)),
            SomeTask.Map(3), SomeTask.Map((int?)3));
    }

    [Fact]
    public async Task Map_of_None_calls_nothing()
    {
        await Forms.AllGive(Maybe.None<int>(),
            _none.Map(_ => Forms.Never<int>()), _none.Map(_ => Forms.Never<Task<int>>()), _none.Map(_ => Forms.Never<ValueTask<int>>()),
            _none.Map(_ => Forms.Never<int?>()), _none.Map(_ => Forms.Never<Task<int?>>()), _none.Map(_ => Forms.Never<ValueTask<int?>>()),
            _none.Map(() => Forms.Never<int>()), _none.Map(() => Forms.Never<Task<int>>()), _none.Map(() => Forms.Never<ValueTask<int>>()),
            _none.Map(() => Forms.Never<int?>()), _none.Map(() => Forms.Never<Task<int?>>()), _none.Map(() => Forms.Never<ValueTask<int?>>()),
            _none.Map(3), _none.Map((int?)3),
            NoneTask.Map(_ => Forms.Never<int>()), NoneTask.Map(_ => Forms.Never<Task<int>>()), NoneTask.Map(_ => Forms.Never<ValueTask<int>>()),
            NoneTask.Map(_ => Forms.Never<int?>()), NoneTask.Map(_ => Forms.Never<Task<int?>>()), NoneTask.Map(_ => Forms.Never<ValueTask<int?>>()),
            NoneTask.Map(() => Forms.Never<int>()), NoneTask.Map(() => Forms.Never<Task<int>>()), NoneTask.Map(() => Forms.Never<ValueTask<int>>()),
            NoneTask.Map(() => Forms.Never<int?>()), NoneTask.Map(() => Forms.Never<Task<int?>>()), NoneTask.Map(() => Forms.Never<ValueTask<int?>>()),
            NoneTask.Map(3), NoneTask.Map((int?)3));
    }

    [Fact]
    public async Task Map_to_null_gives_None()
    {
        string? text = null;
        int? number = null;

        await Forms.AllGive(Maybe.None<string>(),
            _some.Map(_ => text), _some.Map(_ => Forms.Later(text)), _some.Map(_ => Forms.LaterValue(text)),
            _some.Map(() => text), _some.Map(() => Forms.Later(text)), _some.Map(text),
            SomeTask.Map(_ => text), SomeTask.Map(_ => Forms.Later(text)), SomeTask.Map(text));
        await Forms.AllGive(Maybe.None<int>(),
            _some.Map(_ => number), _some.Map(_ => Forms.Later(number)), _some.Map(_ => Forms.LaterValue(number)),
            _some.Map(() => number), _some.Map(() => Forms.Later(number)), _some.Map(number),
            SomeTask.Map(_ => number), SomeTask.Map(_ => Forms.Later(number)), SomeTask.Map(number));
    }

    [Fact]
    public async Task Map_with_an_action_runs_it_on_Some_only()
    {
        foreach (var (maybe, expected, runs) in new[] { (_some, _done, 12), (_none, Maybe.None(), 0) })
        {
            var counter = new Counter("abc");
            var task = Forms.Later(maybe);
            await Forms.AllGive(expected,
                maybe.Map(x => { counter.Add(x); }), maybe.Map(x => counter.AddLater(x)), maybe.Map(x => counter.AddLaterValue(x)),
                maybe.Map(() => { counter.Add(); }), maybe.Map(() => counter.AddLater()), maybe.Map(() => counter.AddLaterValue()),
                task.Map(x => { counter.Add(x); }), task.Map(x => counter.AddLater(x)), task.Map(x => counter.AddLaterValue(x)),
                task.Map(() => { counter.Add(); }), task.Map(() => counter.AddLater()), task.Map(() => counter.AddLaterValue()));
            counter.Count.Should().Be(runs);
        }
    }

    [Fact]
    public async Task Bind_goes_on_with_another_Maybe()
    {
        await Forms.AllGive(Maybe.Some(3),
            _some.Bind(s => Maybe.Some(s.Length)), _some.Bind(s => Forms.Later(Maybe.Some(s.Length))),
            _some.Bind(() => Maybe.Some(3)), _some.Bind(() => Forms.Later(Maybe.Some(3))),
            SomeTask.Bind(s => Maybe.Some(s.Length)), SomeTask.Bind(s => Forms.Later(Maybe.Some(s.Length))),
            SomeTask.Bind(() => Maybe.Some(3)), SomeTask.Bind(() => Forms.Later(Maybe.Some(3))));
        await Forms.AllGive(Maybe.None<int>(),
            _some.Bind(_ => Maybe.None<int>()), SomeTask.Bind(_ => Forms.Later(Maybe.None<int>())),
            _none.Bind(_ => Forms.Never<Maybe<int>>()), _none.Bind(_ => Forms.Never<Task<Maybe<int>>>()),
            _none.Bind(() => Forms.Never<Maybe<int>>()), _none.Bind(() => Forms.Never<Task<Maybe<int>>>()),
            NoneTask.Bind(_ => Forms.Never<Maybe<int>>()), NoneTask.Bind(_ => Forms.Never<Task<Maybe<int>>>()),
            NoneTask.Bind(() => Forms.Never<Maybe<int>>()), NoneTask.Bind(() => Forms.Never<Task<Maybe<int>>>()));
    }

    [Fact]
    public async Task Match_takes_the_case_of_the_Maybe()
    {
        foreach (var (maybe, expected) in new[] { (_some, 3), (_none, -1) })
        {
            var task = Forms.Later(maybe);
            await Forms.AllGive(expected,
                maybe.Match(s => s.Length, -1), maybe.Match(s => s.Length, () => -1), maybe.Match(s => s.Length, () => Forms.Later(-1)),
                maybe.Match(s => Forms.Later(s.Length), -1), maybe.Match(s => Forms.Later(s.Length), () => -1),
                maybe.Match(s => Forms.Later(s.Length), () => Forms.Later(-1)),
                task.Match(s => s.Length, -1), task.Match(s => s.Length, () => -1), task.Match(s => s.Length, () => Forms.Later(-1)),
                task.Match(s => Forms.Later(s.Length), -1), task.Match(s => Forms.Later(s.Length), () => -1),
                task.Match(s => Forms.Later(s.Length), () => Forms.Later(-1)));
        }
    }

    [Fact]
    public async Task GetValue_falls_back_on_None()
    {
        await Forms.AllGive("abc",
            _some.GetValue("x"), _some.GetValue(() => Forms.Never<string>()), _some.GetValue(() => Forms.Never<Task<string>>()),
            SomeTask.GetValue("x"), SomeTask.GetValue(() => Forms.Never<string>()), SomeTask.GetValue(() => Forms.Never<Task<string>>()));
        await Forms.AllGive("x",
            _none.GetValue("x"), _none.GetValue(() => "x"), _none.GetValue(() => Forms.Later("x")),
            NoneTask.GetValue("x"), NoneTask.GetValue(() => "x"), NoneTask.GetValue(() => Forms.Later("x")));
    }

    [Fact]
    public void GetValue_refuses_a_null_default()
    {
        _some.Invoking(m => m.GetValue((string)null!)).Should().Throw<ArgumentNullException>();
        _some.Invoking(m => m.GetValue((Func<string>)null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task GetValueOrThrow_throws_on_None()
    {
        await Forms.AllGive("abc", _some.GetValueOrThrow(), SomeTask.GetValueOrThrow());
        _none.Invoking(m => m.GetValueOrThrow()).Should().Throw<MaybeNoneException>();
        await NoneTask.Invoking(m => m.GetValueOrThrow()).Should().ThrowAsync<MaybeNoneException>();
    }

    [Fact]
    public async Task Where_keeps_the_value_that_satisfies_the_predicate()
    {
        await Forms.AllGive(_some,
            _some.Where(s => s == "abc"), _some.Where(s => Forms.Later(s == "abc")),
            SomeTask.Where(s => s == "abc"), SomeTask.Where(s => Forms.Later(s == "abc")));
        await Forms.AllGive(_none,
            _some.Where(s => s == ""), _some.Where(s => Forms.Later(s == "")),
            SomeTask.Where(s => s == ""), SomeTask.Where(s => Forms.Later(s == "")),
            _none.Where(_ => Forms.Never<bool>()), _none.Where(_ => Forms.Never<Task<bool>>()),
            NoneTask.Where(_ => Forms.Never<bool>()), NoneTask.Where(_ => Forms.Never<Task<bool>>()));
    }

    [Fact]
    public void Function_for_None_is_called_when_the_result_is_an_object()
    {
        _none.Match(s => (object)s, () => "none").Should().Be("none");
        new[] { _some, _none }.MatchEach(s => (object)s, () => "none").Should().Equal("abc", "none");
    }

    [Fact]
    public async Task WithDefault_gives_a_value_to_None()
    {
        await Forms.AllGive(_some,
            _some.WithDefault("x"), _some.WithDefault(() => Forms.Never<string>()), _some.WithDefault(() => Forms.Never<Task<string>>()),
            SomeTask.WithDefault("x"), SomeTask.WithDefault(() => Forms.Never<string>()), SomeTask.WithDefault(() => Forms.Never<Task<string>>()));
        await Forms.AllGive(Maybe.Some("x"),
            _none.WithDefault("x"), _none.WithDefault(() => "x"), _none.WithDefault(() => Forms.Later("x")),
            NoneTask.WithDefault("x"), NoneTask.WithDefault(() => "x"), NoneTask.WithDefault(() => Forms.Later("x")));
    }

    [Fact]
    public async Task Satisfy_is_false_on_None()
    {
        await Forms.AllGive(true,
            _some.Satisfy(s => s == "abc"), _some.Satisfy(s => Forms.Later(s == "abc")),
            SomeTask.Satisfy(s => s == "abc"), SomeTask.Satisfy(s => Forms.Later(s == "abc")));
        await Forms.AllGive(false,
            _some.Satisfy(s => s == ""), SomeTask.Satisfy(s => Forms.Later(s == "")),
            _none.Satisfy(_ => Forms.Never<bool>()), _none.Satisfy(_ => Forms.Never<Task<bool>>()),
            NoneTask.Satisfy(_ => Forms.Never<bool>()), NoneTask.Satisfy(_ => Forms.Never<Task<bool>>()));
    }

    [Fact]
    public async Task MapToResult_turns_None_into_a_failure()
    {
        await Forms.AllGive(Result.Success("abc"),
            _some.MapToResult(), _some.MapToResult(() => Forms.Never<Error>()), _some.MapToResult(() => Forms.Never<Task<Error>>()),
            SomeTask.MapToResult(), SomeTask.MapToResult(() => Forms.Never<Error>()), SomeTask.MapToResult(() => Forms.Never<Task<Error>>()));
        await Forms.AllGive(Result.Failure<string>(_error),
            _none.MapToResult(() => _error), _none.MapToResult(() => Forms.Later<Error>(_error)),
            NoneTask.MapToResult(() => _error), NoneTask.MapToResult(() => Forms.Later<Error>(_error)));
        await Forms.AllGive(Result.Failure<string>(MaybeNoneError.Default), _none.MapToResult(), NoneTask.MapToResult());
    }

    [Fact]
    public async Task Side_effects_run_on_their_case_and_return_the_same_Maybe()
    {
        foreach (var maybe in new[] { _some, _none })
        {
            Counter some = new("abc"), none = new(), either = new(maybe);
            var task = Forms.Later(maybe);
            await Forms.AllGive(maybe,
                maybe.OnSome(x => some.Add(x)), maybe.OnSome(x => some.AddLater(x)), maybe.OnSome(x => some.AddLaterValue(x)),
                maybe.OnSome(() => some.Add()), maybe.OnSome(() => some.AddLater()), maybe.OnSome(() => some.AddLaterValue()),
                task.OnSome(x => some.Add(x)), task.OnSome(x => some.AddLater(x)), task.OnSome(x => some.AddLaterValue(x)),
                task.OnSome(() => some.Add()), task.OnSome(() => some.AddLater()), task.OnSome(() => some.AddLaterValue()),
                maybe.OnNone(() => none.Add()), maybe.OnNone(() => none.AddLater()), maybe.OnNone(() => none.AddLaterValue()),
                task.OnNone(() => none.Add()), task.OnNone(() => none.AddLater()), task.OnNone(() => none.AddLaterValue()),
                maybe.OnEither(x => either.Add(x)), maybe.OnEither(x => either.AddLater(x)), maybe.OnEither(x => either.AddLaterValue(x)),
                maybe.OnEither(() => either.Add()), maybe.OnEither(() => either.AddLater()), maybe.OnEither(() => either.AddLaterValue()),
                task.OnEither(x => either.Add(x)), task.OnEither(x => either.AddLater(x)), task.OnEither(x => either.AddLaterValue(x)),
                task.OnEither(() => either.Add()), task.OnEither(() => either.AddLater()), task.OnEither(() => either.AddLaterValue()));
            (some.Count, none.Count, either.Count).Should().Be(maybe.IsSome ? (12, 0, 12) : (0, 6, 12));
        }
    }

    [Fact]
    public async Task Query_is_the_chain_of_Bind_and_Map()
    {
        Maybe<int> two = 2;
        var twoTask = Forms.Later(two);

        await Forms.AllGive(Maybe.Some("abc2"),
            from s in _some from n in two select s + n, from s in _some from n in twoTask select s + n,
            from s in SomeTask from n in two select s + n, from s in SomeTask from n in twoTask select s + n,
            from s in SomeTask let t = s + 2 where t.Length == 4 select t);
        await Forms.AllGive(Maybe.Some(5),
            from s in _some from n in two select (int?)(s.Length + n), from s in _some from n in twoTask select (int?)(s.Length + n),
            from s in SomeTask from n in two select (int?)(s.Length + n), from s in SomeTask from n in twoTask select (int?)(s.Length + n),
            from s in _some select (int?)5, from s in SomeTask select (int?)5);
        await Forms.AllGive(Maybe.None<string>(),
            from s in _none from n in two select s + n, from s in NoneTask from n in twoTask select s + n,
            from s in _some where s == "" select s, from s in SomeTask where s == "" select s);
    }

    [Fact]
    public void Conditions_lift_a_value()
    {
        string? text = null;
        int? number = null;

        "abc".SomeIf(s => s.Length == 3).Should().Be(_some);
        "abc".SomeIf(s => s.Length == 0).Should().Be(_none);
        text.SomeIf(_ => Forms.Never<bool>()).Should().Be(_none);
        "abc".SomeUnless(s => s.Length == 0).Should().Be(_some);
        "abc".SomeUnless(s => s.Length == 3).Should().Be(_none);
        text.SomeUnless(_ => Forms.Never<bool>()).Should().Be(_none);

        5.SomeIf(n => n > 0).Should().Be(Maybe.Some(5));
        5.SomeIf(n => n < 0).Should().Be(Maybe.None<int>());
        5.SomeUnless(n => n < 0).Should().Be(Maybe.Some(5));
        5.SomeUnless(n => n > 0).Should().Be(Maybe.None<int>());
        ((int?)5).SomeIf(n => n > 0).Should().Be(Maybe.Some(5));
        ((int?)5).SomeUnless(n => n > 0).Should().Be(Maybe.None<int>());
        number.SomeIf(_ => Forms.Never<bool>()).Should().Be(Maybe.None<int>());
        number.SomeUnless(_ => Forms.Never<bool>()).Should().Be(Maybe.None<int>());
    }

    [Fact]
    public void FirstOrNone_reads_the_first_value_only()
    {
        static IEnumerable<int> Source()
        {
            yield return 1;
            Forms.Never<int>();
        }

        Source().FirstOrNone().Should().Be(Maybe.Some(1));
        new[] { "abc", "x" }.FirstOrNone().Should().Be(_some);
        Array.Empty<string>().FirstOrNone().Should().Be(_none);
        new[] { null, "abc" }.FirstOrNone().Should().Be(_none);
        ((string[]?)null).FirstOrNone().Should().Be(_none);
        new int?[] { null, 1 }.FirstOrNone().Should().Be(Maybe.None<int>());
        new int?[] { 1 }.FirstOrNone().Should().Be(Maybe.Some(1));
        Array.Empty<int?>().FirstOrNone().Should().Be(Maybe.None<int>());
        ((int?[]?)null).FirstOrNone().Should().Be(Maybe.None<int>());
    }

    [Fact]
    public void Exception_of_a_function_is_not_caught()
        => _some.Invoking(m => m.Map(_ => Forms.Never<int>())).Should().Throw<InvalidOperationException>();
}
