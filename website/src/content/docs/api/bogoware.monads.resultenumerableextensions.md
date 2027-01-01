---
title: "ResultEnumerableExtensions class API reference"
description: "API reference for the ResultEnumerableExtensions class of Bogoware.Monads: The operations on a sequence of Result<TValue>s."
sidebar:
  label: "ResultEnumerableExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The operations on a sequence of [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)s.

```csharp
public static class ResultEnumerableExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [ResultEnumerableExtensions](/Monads/api/bogowaremonadsresultenumerableextensions/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **SelectValues&lt;TValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;)**

Takes the values out, and drops the failures.

```csharp
public static IEnumerable<TValue> SelectValues<TValue>(IEnumerable<Result<TValue>> results)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

IEnumerable&lt;TValue&gt;<br>

### **MapEach&lt;TValue, TNewValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TNewValue&gt;)**

Maps the values to new ones; a failure keeps its error.

```csharp
public static IEnumerable<Result<TNewValue>> MapEach<TValue, TNewValue>(IEnumerable<Result<TValue>> results, Func<TValue, TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, TNewValue&gt;<br>

#### Returns

IEnumerable&lt;Result&lt;TNewValue&gt;&gt;<br>

### **BindEach&lt;TValue, TNewValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Result&lt;TNewValue&gt;&gt;)**

Goes on from each value with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its error.

```csharp
public static IEnumerable<Result<TNewValue>> BindEach<TValue, TNewValue>(IEnumerable<Result<TValue>> results, Func<TValue, Result<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Result&lt;TNewValue&gt;&gt;<br>

#### Returns

IEnumerable&lt;Result&lt;TNewValue&gt;&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;Error, TResult&gt;)**

Gives the result of the first function on each value, and of the second one on each error.

```csharp
public static IEnumerable<TResult> MatchEach<TValue, TResult>(IEnumerable<Result<TValue>> results, Func<TValue, TResult> success, Func<Error, TResult> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;Error, TResult&gt;<br>

#### Returns

IEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, TResult)**

Gives the result of the function on each value, or the second argument for a failure.

```csharp
public static IEnumerable<TResult> MatchEach<TValue, TResult>(IEnumerable<Result<TValue>> results, Func<TValue, TResult> success, TResult failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, TResult&gt;<br>

`failure` TResult<br>

#### Returns

IEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on each value, and of the second one for a failure.

```csharp
public static IEnumerable<TResult> MatchEach<TValue, TResult>(IEnumerable<Result<TValue>> results, Func<TValue, TResult> success, Func<TResult> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;TResult&gt;<br>

#### Returns

IEnumerable&lt;TResult&gt;<br>

### **Where&lt;TValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;)**

Keeps the values that satisfy the predicate, and drops the failures.

```csharp
public static IEnumerable<Result<TValue>> Where<TValue>(IEnumerable<Result<TValue>> results, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

### **WhereNot&lt;TValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;)**

Keeps the values that do not satisfy the predicate, and drops the failures.

```csharp
public static IEnumerable<Result<TValue>> WhereNot<TValue>(IEnumerable<Result<TValue>> results, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

### **AggregateResults&lt;TValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;)**

Turns a sequence of results into the result of a sequence: a success with all the values, or a failure with an
 [AggregateError](/Monads/api/bogowaremonadsaggregateerror/) of all the errors. The sequence is read once, when the method is called.

```csharp
public static Result<IEnumerable<TValue>> AggregateResults<TValue>(IEnumerable<Result<TValue>> results)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

Result&lt;IEnumerable&lt;TValue&gt;&gt;<br>

### **AllSuccess(IEnumerable&lt;IResult&gt;)**

Tells if every element is a success.

```csharp
public static bool AllSuccess(IEnumerable<IResult> results)
```

#### Parameters

`results` [IEnumerable&lt;IResult&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AllFailure(IEnumerable&lt;IResult&gt;)**

Tells if every element is a failure.

```csharp
public static bool AllFailure(IEnumerable<IResult> results)
```

#### Parameters

`results` [IEnumerable&lt;IResult&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AnySuccess(IEnumerable&lt;IResult&gt;)**

Tells if at least one element is a success.

```csharp
public static bool AnySuccess(IEnumerable<IResult> results)
```

#### Parameters

`results` [IEnumerable&lt;IResult&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AnyFailure(IEnumerable&lt;IResult&gt;)**

Tells if at least one element is a failure.

```csharp
public static bool AnyFailure(IEnumerable<IResult> results)
```

#### Parameters

`results` [IEnumerable&lt;IResult&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AllSuccess&lt;TValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;)**

Tells if every element is a success.

```csharp
public static bool AllSuccess<TValue>(IEnumerable<Result<TValue>> results)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AllFailure&lt;TValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;)**

Tells if every element is a failure.

```csharp
public static bool AllFailure<TValue>(IEnumerable<Result<TValue>> results)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AnySuccess&lt;TValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;)**

Tells if at least one element is a success.

```csharp
public static bool AnySuccess<TValue>(IEnumerable<Result<TValue>> results)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **AnyFailure&lt;TValue&gt;(IEnumerable&lt;Result&lt;TValue&gt;&gt;)**

Tells if at least one element is a failure.

```csharp
public static bool AnyFailure<TValue>(IEnumerable<Result<TValue>> results)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`results` IEnumerable&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
