namespace Bogoware.Monads;

/// <summary>
/// The absence of a value: the other case of <see cref="Maybe{T}"/>.
/// </summary>
/// <example>
/// <code>
/// Maybe&lt;string&gt; Find(int id) =&gt; id == 1 ? "book" : None.Instance;
///
/// var title = Find(2) switch { string found =&gt; found, None =&gt; "missing" };
/// </code>
/// </example>
public readonly record struct None
{
    /// <summary>The only value of this type.</summary>
    public static None Instance => default;

    /// <summary>Returns <c>None</c>.</summary>
    public override string ToString() => nameof(None);
}
