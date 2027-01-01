using System.Runtime.CompilerServices;

namespace Bogoware.Monads.UnitTests.Boilerplate;

/// <summary>One way to call an operation: its result, now or in a task.</summary>
public readonly struct Form<T>
{
    private readonly Task<T> _result;

    private Form(Task<T> result) => _result = result;

    public static implicit operator Form<T>(T result) => new(Task.FromResult(result));

    public static implicit operator Form<T>(Task<T> result) => new(result);

    public TaskAwaiter<T> GetAwaiter() => _result.GetAwaiter();
}

public static class Forms
{
    /// <summary>Every form of an operation gives the same result.</summary>
    public static async Task AllGive<T>(T expected, params Form<T>[] forms)
    {
        for (var i = 0; i < forms.Length; i++)
            EqualityComparer<T>.Default.Equals(await forms[i], expected).Should()
                .BeTrue("form {0} gives {1}, and it should give {2}", i, await forms[i], expected);
    }

    /// <summary>A value that arrives later: a caller that does not await it does not have it.</summary>
    public static async Task<T> Later<T>(T value)
    {
        await Task.Yield();
        return value;
    }

    /// <summary>As <see cref="Later{T}"/>, in a <see cref="ValueTask{T}"/>.</summary>
    public static async ValueTask<T> LaterValue<T>(T value)
    {
        await Task.Yield();
        return value;
    }

    /// <summary>A function that the operation must not call.</summary>
    public static T Never<T>() => throw new InvalidOperationException("The operation called a function it must not call");
}

/// <summary>
/// Counts the actions that have finished, so an action that nobody awaits is not counted. An action that takes an argument
/// counts only if it is the expected one. The actions may finish at the same time.
/// </summary>
public sealed class Counter(object? expected = null)
{
    private int _count;

    public int Count => _count;

    public void Add() => Interlocked.Increment(ref _count);

    public void Add(object argument)
    {
        if (argument.Equals(expected)) Add();
    }

    public async Task AddLater()
    {
        await Task.Yield();
        Add();
    }

    public async Task AddLater(object argument)
    {
        await Task.Yield();
        Add(argument);
    }

    public async ValueTask AddLaterValue() => await AddLater();

    public async ValueTask AddLaterValue(object argument) => await AddLater(argument);
}
