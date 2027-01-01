// ReSharper disable UnusedMember.Global
namespace Bogoware.Monads;

internal static class TypeHelper
{
    public static string GetFriendlyTypeName(this Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        if (type.IsArray)
            return $"{type.GetElementType()!.GetFriendlyTypeName()}[{new string(',', type.GetArrayRank() - 1)}]";

        // A type nested in a generic one is generic too, but has no arity in its name and lists the outer arguments
        var arityIndex = type.Name.IndexOf('`');
        if (arityIndex < 0) return type.Name;

        var arity = int.Parse(type.Name[(arityIndex + 1)..]);
        var arguments = type.GetGenericArguments();
        var ownArguments = arguments.Skip(arguments.Length - arity).Select(t => t.GetFriendlyTypeName());
        return $"{type.Name[..arityIndex]}<{string.Join(",", ownArguments)}>";
    }

    public static string GetFriendlyTypeName(this object @object)
    {
        return @object.GetType().GetFriendlyTypeName();
    }
}
