---
title: "MaybeAsyncEnumerableExtensions class API reference"
description: "API reference for the MaybeAsyncEnumerableExtensions class of Bogoware.Monads: The operations of MaybeEnumerableExtensions on an asynchronous stream."
sidebar:
  label: "MaybeAsyncEnumerableExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The operations of [MaybeEnumerableExtensions](/Monads/api/bogowaremonadsmaybeenumerableextensions/) on an asynchronous stream.

```csharp
public static class MaybeAsyncEnumerableExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [MaybeAsyncEnumerableExtensions](/Monads/api/bogowaremonadsmaybeasyncenumerableextensions/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

**Remarks:**

The transformations are lazy, keep the order and read an element at a time. They take no cancellation token: give
 it once, at the end of the chain, with `WithCancellation`, and it reaches the source and the functions that
 accept a token. An asynchronous function is either one of the value that returns a [Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task), or one of the
 value and the token that returns a [ValueTask](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask); write an `async` lambda around any other. The predicates read the stream, so they take a token and stop at the element that decides.

## Methods

### **AllSome&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, CancellationToken)**

Determines if all the elements are `Some`s.

```csharp
public static Task<bool> AllSome<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, CancellationToken cancellationToken = null)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **AllNone&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, CancellationToken)**

Determines if all the elements are `None`s.

```csharp
public static Task<bool> AllNone<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, CancellationToken cancellationToken = null)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **AnySome&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, CancellationToken)**

Determines if any element is `Some`.

```csharp
public static Task<bool> AnySome<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, CancellationToken cancellationToken = null)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **AnyNone&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, CancellationToken)**

Determines if any element is `None`.

```csharp
public static Task<bool> AnyNone<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, CancellationToken cancellationToken = null)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **SelectValues&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;)**

Extracts the values, discarding the `None`s.

```csharp
public static IAsyncEnumerable<TValue> SelectValues<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

IAsyncEnumerable&lt;TValue&gt;<br>

### **MapEach&lt;TValue, TNewValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TNewValue&gt;)**

Maps each value; the `None`s keep their position, and `null` becomes `None`.

```csharp
public static IAsyncEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, TNewValue> functor)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`functor` Func&lt;TValue, TNewValue&gt;<br>
The function to apply to each value.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **MapEach&lt;TValue, TNewValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TNewValue&gt;&gt;)**

Maps each value; the `None`s keep their position, and `null` becomes `None`.

```csharp
public static IAsyncEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Task<TNewValue>> functor)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`functor` Func&lt;TValue, Task&lt;TNewValue&gt;&gt;<br>
The function to apply to each value, awaited before the next element is read.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **MapEach&lt;TValue, TNewValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, CancellationToken, ValueTask&lt;TNewValue&gt;&gt;)**

Maps each value; the `None`s keep their position, and `null` becomes `None`.

```csharp
public static IAsyncEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, CancellationToken, ValueTask<TNewValue>> functor)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`functor` Func&lt;TValue, CancellationToken, ValueTask&lt;TNewValue&gt;&gt;<br>
The function to apply to each value; it receives the token given to `WithCancellation`.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **MapEach&lt;TValue, TNewValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TNewValue?&gt;)**

Maps each value; the `None`s keep their position, and `null` becomes `None`.

```csharp
public static IAsyncEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, TNewValue?> functor) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`functor` Func&lt;TValue, TNewValue?&gt;<br>
The function to apply to each value.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **MapEach&lt;TValue, TNewValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TNewValue?&gt;&gt;)**

Maps each value; the `None`s keep their position, and `null` becomes `None`.

```csharp
public static IAsyncEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Task<TNewValue?>> functor) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`functor` Func&lt;TValue, Task&lt;TNewValue?&gt;&gt;<br>
The function to apply to each value, awaited before the next element is read.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **MapEach&lt;TValue, TNewValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, CancellationToken, ValueTask&lt;TNewValue?&gt;&gt;)**

Maps each value; the `None`s keep their position, and `null` becomes `None`.

```csharp
public static IAsyncEnumerable<Maybe<TNewValue>> MapEach<TValue, TNewValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, CancellationToken, ValueTask<TNewValue?>> functor) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`functor` Func&lt;TValue, CancellationToken, ValueTask&lt;TNewValue?&gt;&gt;<br>
The function to apply to each value; it receives the token given to `WithCancellation`.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **BindEach&lt;TValue, TNewValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Maybe&lt;TNewValue&gt;&gt;)**

Binds each value; the `None`s keep their position.

```csharp
public static IAsyncEnumerable<Maybe<TNewValue>> BindEach<TValue, TNewValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Maybe<TNewValue>> functor)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`functor` Func&lt;TValue, Maybe&lt;TNewValue&gt;&gt;<br>
The function to apply to each value.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **BindEach&lt;TValue, TNewValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;)**

Binds each value; the `None`s keep their position.

```csharp
public static IAsyncEnumerable<Maybe<TNewValue>> BindEach<TValue, TNewValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Task<Maybe<TNewValue>>> functor)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`functor` Func&lt;TValue, Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;<br>
The function to apply to each value, awaited before the next element is read.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **BindEach&lt;TValue, TNewValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, CancellationToken, ValueTask&lt;Maybe&lt;TNewValue&gt;&gt;&gt;)**

Binds each value; the `None`s keep their position.

```csharp
public static IAsyncEnumerable<Maybe<TNewValue>> BindEach<TValue, TNewValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, CancellationToken, ValueTask<Maybe<TNewValue>>> functor)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`functor` Func&lt;TValue, CancellationToken, ValueTask&lt;Maybe&lt;TNewValue&gt;&gt;&gt;<br>
The function to apply to each value; it receives the token given to `WithCancellation`.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, TResult)**

Maps each value, and replaces each `None` with `none`.

```csharp
public static IAsyncEnumerable<TResult> MatchEach<TValue, TResult>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, TResult> mapSuccesses, TResult none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`mapSuccesses` Func&lt;TValue, TResult&gt;<br>
The function to apply to each value.

`none` TResult<br>
The result for a `None`.

#### Returns

IAsyncEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, TResult)**

Maps each value, and replaces each `None` with `none`.

```csharp
public static IAsyncEnumerable<TResult> MatchEach<TValue, TResult>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Task<TResult>> mapSuccesses, TResult none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`mapSuccesses` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>
The function to apply to each value, awaited before the next element is read.

`none` TResult<br>
The result for a `None`.

#### Returns

IAsyncEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, CancellationToken, ValueTask&lt;TResult&gt;&gt;, TResult)**

Maps each value, and replaces each `None` with `none`.

```csharp
public static IAsyncEnumerable<TResult> MatchEach<TValue, TResult>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, CancellationToken, ValueTask<TResult>> mapSuccesses, TResult none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`mapSuccesses` Func&lt;TValue, CancellationToken, ValueTask&lt;TResult&gt;&gt;<br>

`none` TResult<br>

#### Returns

IAsyncEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;TResult&gt;)**

Maps each value, and replaces each `None` with the result of `none`.

```csharp
public static IAsyncEnumerable<TResult> MatchEach<TValue, TResult>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, TResult> mapSuccesses, Func<TResult> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`mapSuccesses` Func&lt;TValue, TResult&gt;<br>
The function to apply to each value.

`none` Func&lt;TResult&gt;<br>
The function to call for each `None`.

#### Returns

IAsyncEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;TResult&gt;)**

Maps each value, and replaces each `None` with the result of `none`.

```csharp
public static IAsyncEnumerable<TResult> MatchEach<TValue, TResult>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Task<TResult>> mapSuccesses, Func<TResult> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`mapSuccesses` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>
The function to apply to each value, awaited before the next element is read.

`none` Func&lt;TResult&gt;<br>
The function to call for each `None`.

#### Returns

IAsyncEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, CancellationToken, ValueTask&lt;TResult&gt;&gt;, Func&lt;TResult&gt;)**

Maps each value, and replaces each `None` with the result of `none`.

```csharp
public static IAsyncEnumerable<TResult> MatchEach<TValue, TResult>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, CancellationToken, ValueTask<TResult>> mapSuccesses, Func<TResult> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`mapSuccesses` Func&lt;TValue, CancellationToken, ValueTask&lt;TResult&gt;&gt;<br>

`none` Func&lt;TResult&gt;<br>

#### Returns

IAsyncEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Maps each value, and replaces each `None` with the result of `none`.

```csharp
public static IAsyncEnumerable<TResult> MatchEach<TValue, TResult>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Task<TResult>> mapSuccesses, Func<Task<TResult>> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`mapSuccesses` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>
The function to apply to each value, awaited before the next element is read.

`none` Func&lt;Task&lt;TResult&gt;&gt;<br>
The function to call for each `None`, awaited before the next element is read.

#### Returns

IAsyncEnumerable&lt;TResult&gt;<br>

### **MatchEach&lt;TValue, TResult&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, CancellationToken, ValueTask&lt;TResult&gt;&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Maps each value, and replaces each `None` with the result of `none`.

```csharp
public static IAsyncEnumerable<TResult> MatchEach<TValue, TResult>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, CancellationToken, ValueTask<TResult>> mapSuccesses, Func<Task<TResult>> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`mapSuccesses` Func&lt;TValue, CancellationToken, ValueTask&lt;TResult&gt;&gt;<br>

`none` Func&lt;Task&lt;TResult&gt;&gt;<br>

#### Returns

IAsyncEnumerable&lt;TResult&gt;<br>

### **Where&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;)**

Keeps the values that satisfy the predicate, discarding the `None`s.

```csharp
public static IAsyncEnumerable<Maybe<TValue>> Where<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>
The condition on the value.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

### **Where&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;)**

Keeps the values that satisfy the predicate, discarding the `None`s.

```csharp
public static IAsyncEnumerable<Maybe<TValue>> Where<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Task<bool>> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>
The condition on the value, awaited before the next element is read.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

### **Where&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, CancellationToken, ValueTask&lt;Boolean&gt;&gt;)**

Keeps the values that satisfy the predicate, discarding the `None`s.

```csharp
public static IAsyncEnumerable<Maybe<TValue>> Where<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, CancellationToken, ValueTask<bool>> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, CancellationToken, ValueTask&lt;Boolean&gt;&gt;<br>
The condition on the value; it receives the token given to `WithCancellation`.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

### **WhereNot&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;)**

Keeps the values that do not satisfy the predicate, discarding the `None`s.

```csharp
public static IAsyncEnumerable<Maybe<TValue>> WhereNot<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>
The condition on the value.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

### **WhereNot&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;)**

Keeps the values that do not satisfy the predicate, discarding the `None`s.

```csharp
public static IAsyncEnumerable<Maybe<TValue>> WhereNot<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, Task<bool>> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>
The condition on the value, awaited before the next element is read.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

### **WhereNot&lt;TValue&gt;(IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, CancellationToken, ValueTask&lt;Boolean&gt;&gt;)**

Keeps the values that do not satisfy the predicate, discarding the `None`s.

```csharp
public static IAsyncEnumerable<Maybe<TValue>> WhereNot<TValue>(IAsyncEnumerable<Maybe<TValue>> maybes, Func<TValue, CancellationToken, ValueTask<bool>> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybes` IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, CancellationToken, ValueTask&lt;Boolean&gt;&gt;<br>
The condition on the value; it receives the token given to `WithCancellation`.

#### Returns

IAsyncEnumerable&lt;Maybe&lt;TValue&gt;&gt;<br>

### **AllSome(IAsyncEnumerable&lt;IMaybe&gt;, CancellationToken)**

Determines if all the elements are `Some`s.

```csharp
public static Task<bool> AllSome(IAsyncEnumerable<IMaybe> maybes, CancellationToken cancellationToken = null)
```

#### Parameters

`maybes` [IAsyncEnumerable&lt;IMaybe&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iasyncenumerable-1)<br>

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **AllNone(IAsyncEnumerable&lt;IMaybe&gt;, CancellationToken)**

Determines if all the elements are `None`s.

```csharp
public static Task<bool> AllNone(IAsyncEnumerable<IMaybe> maybes, CancellationToken cancellationToken = null)
```

#### Parameters

`maybes` [IAsyncEnumerable&lt;IMaybe&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iasyncenumerable-1)<br>

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **AnySome(IAsyncEnumerable&lt;IMaybe&gt;, CancellationToken)**

Determines if any element is `Some`.

```csharp
public static Task<bool> AnySome(IAsyncEnumerable<IMaybe> maybes, CancellationToken cancellationToken = null)
```

#### Parameters

`maybes` [IAsyncEnumerable&lt;IMaybe&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iasyncenumerable-1)<br>

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **AnyNone(IAsyncEnumerable&lt;IMaybe&gt;, CancellationToken)**

Determines if any element is `None`.

```csharp
public static Task<bool> AnyNone(IAsyncEnumerable<IMaybe> maybes, CancellationToken cancellationToken = null)
```

#### Parameters

`maybes` [IAsyncEnumerable&lt;IMaybe&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iasyncenumerable-1)<br>

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>
