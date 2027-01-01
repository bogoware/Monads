---
title: "MaybeEnumerableExtensions class API reference"
description: "API reference for the MaybeEnumerableExtensions class of Bogoware.Monads: The operations on a sequence of Maybe<TValue>s."
sidebar:
  label: "MaybeEnumerableExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The operations on a sequence of [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)s.

```csharp
public static class MaybeEnumerableExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [MaybeEnumerableExtensions](/Monads/api/bogowaremonadsmaybeenumerableextensions/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **SelectValues&lt;TValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;)**

Takes the values out, and drops the `None`s.

```csharp
public static IEnumerable<TValue> SelectValues<TValue>(IEnumerable<Maybe<TValue>> maybes)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

IEnumerable&lt;TValue&gt;<br>

### **MapEach&lt;TValue, TNewValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TNewValue&gt;)**

Maps the values to new ones; `null` becomes `None`.

```csharp
public static IEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(IEnumerable<Maybe<TValue>> maybes, Func<TValue, TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, TNewValue&gt;<br>

#### Returns

IEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **MapEach&lt;TValue, TNewValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TNewValue?&gt;)**

Maps the values to new ones; `null` becomes `None`.

```csharp
public static IEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(IEnumerable<Maybe<TValue>> maybes, Func<TValue, TNewValue?> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, TNewValue?&gt;<br>

#### Returns

IEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **BindEach&lt;TValue, TNewValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Maybe&lt;TNewValue&gt;&gt;)**

Goes on from each value with the operation that gives another [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/); a `None` stays so.

```csharp
public static IEnumerable<Maybe<TNewValue>> BindEach<TValue, TNewValue>(IEnumerable<Maybe<TValue>> maybes, Func<TValue, Maybe<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Maybe&lt;TNewValue&gt;&gt;<br>

#### Returns

IEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, TResult)**

Gives the result of the function on each value, or the second argument where there is none.

```csharp
public static IEnumerable<TResult> MatchEach<TValue, TResult>(IEnumerable<Maybe<TValue>> maybes, Func<TValue, TResult> value, TResult none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue, TResult&gt;<br>

`none` TResult<br>

#### Returns

IEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on each value, and of the second one where there is none.

```csharp
public static IEnumerable<TResult> MatchEach<TValue, TResult>(IEnumerable<Maybe<TValue>> maybes, Func<TValue, TResult> value, Func<TResult> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue, TResult&gt;<br>

`none` Func&lt;TResult&gt;<br>

#### Returns

IEnumerable&lt;TResult&gt;<br>

### **Where&lt;TValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;)**

Keeps the values that satisfy the predicate, and drops the `None`s.

```csharp
public static IEnumerable<Maybe<TValue>> Where<TValue>(IEnumerable<Maybe<TValue>> maybes, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

### **WhereNot&lt;TValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;)**

Keeps the values that do not satisfy the predicate, and drops the `None`s.

```csharp
public static IEnumerable<Maybe<TValue>> WhereNot<TValue>(IEnumerable<Maybe<TValue>> maybes, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

### **AllSome(IEnumerable&lt;IMaybe&gt;)**

Tells if every element has a value.

```csharp
public static bool AllSome(IEnumerable<IMaybe> maybes)
```

#### Parameters

`maybes` [IEnumerable&lt;IMaybe&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AllNone(IEnumerable&lt;IMaybe&gt;)**

Tells if no element has a value.

```csharp
public static bool AllNone(IEnumerable<IMaybe> maybes)
```

#### Parameters

`maybes` [IEnumerable&lt;IMaybe&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AnySome(IEnumerable&lt;IMaybe&gt;)**

Tells if at least one element has a value.

```csharp
public static bool AnySome(IEnumerable<IMaybe> maybes)
```

#### Parameters

`maybes` [IEnumerable&lt;IMaybe&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AnyNone(IEnumerable&lt;IMaybe&gt;)**

Tells if at least one element has no value.

```csharp
public static bool AnyNone(IEnumerable<IMaybe> maybes)
```

#### Parameters

`maybes` [IEnumerable&lt;IMaybe&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AllSome&lt;TValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;)**

Tells if every element has a value.

```csharp
public static bool AllSome<TValue>(IEnumerable<Maybe<TValue>> maybes)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AllNone&lt;TValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;)**

Tells if no element has a value.

```csharp
public static bool AllNone<TValue>(IEnumerable<Maybe<TValue>> maybes)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AnySome&lt;TValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;)**

Tells if at least one element has a value.

```csharp
public static bool AnySome<TValue>(IEnumerable<Maybe<TValue>> maybes)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AnyNone&lt;TValue&gt;(IEnumerable&lt;Maybe&lt;TValue&gt;&gt;)**

Tells if at least one element has no value.

```csharp
public static bool AnyNone<TValue>(IEnumerable<Maybe<TValue>> maybes)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
