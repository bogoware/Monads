---
title: "ResultLinqExtensions class API reference"
description: "API reference for the ResultLinqExtensions class of Bogoware.Monads: The LINQ query syntax on a Result<TValue> and on a task of it: the result of a query is a…"
sidebar:
  label: "ResultLinqExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The LINQ query syntax on a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) and on a task of it: the result of a query is a
 [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) that keeps the first error, or a task of it if one of the sources is a task. There is no
 `where`, because a condition that fails needs an error: use `Ensure`.

```csharp
public static class ResultLinqExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [ResultLinqExtensions](/Monads/api/bogowaremonadsresultlinqextensions/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **Select&lt;TValue, TResult&gt;(Result&lt;TValue&gt;, Func&lt;TValue, TResult&gt;)**

The `select` of a query: the same as `Map`.

```csharp
public static Result<TResult> Select<TValue, TResult>(Result<TValue> result, Func<TValue, TResult> selector)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`selector` Func&lt;TValue, TResult&gt;<br>

#### Returns

Result&lt;TResult&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Result&lt;TValue&gt;, Func&lt;TValue, Result&lt;TNext&gt;&gt;, Func&lt;TValue, TNext, TResult&gt;)**

The second `from` of a query: the same as `Bind` followed by `Map`.

```csharp
public static Result<TResult> SelectMany<TValue, TNext, TResult>(Result<TValue> result, Func<TValue, Result<TNext>> selector, Func<TValue, TNext, TResult> resultSelector)
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`selector` Func&lt;TValue, Result&lt;TNext&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult&gt;<br>

#### Returns

Result&lt;TResult&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Result&lt;TValue&gt;, Func&lt;TValue, Task&lt;Result&lt;TNext&gt;&gt;&gt;, Func&lt;TValue, TNext, TResult&gt;)**

The second `from` of a query, when it is a task.

```csharp
public static Task<Result<TResult>> SelectMany<TValue, TNext, TResult>(Result<TValue> result, Func<TValue, Task<Result<TNext>>> selector, Func<TValue, TNext, TResult> resultSelector)
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`selector` Func&lt;TValue, Task&lt;Result&lt;TNext&gt;&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult&gt;<br>

#### Returns

Task&lt;Result&lt;TResult&gt;&gt;<br>

### **Select&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;)**

The `select` of a query: the same as `Map`.

```csharp
public static Task<Result<TResult>> Select<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, TResult> selector)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`selector` Func&lt;TValue, TResult&gt;<br>

#### Returns

Task&lt;Result&lt;TResult&gt;&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Result&lt;TNext&gt;&gt;, Func&lt;TValue, TNext, TResult&gt;)**

The second `from` of a query: the same as `Bind` followed by `Map`.

```csharp
public static Task<Result<TResult>> SelectMany<TValue, TNext, TResult>(Task<Result<TValue>> resultTask, Func<TValue, Result<TNext>> selector, Func<TValue, TNext, TResult> resultSelector)
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`selector` Func&lt;TValue, Result&lt;TNext&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult&gt;<br>

#### Returns

Task&lt;Result&lt;TResult&gt;&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Result&lt;TNext&gt;&gt;&gt;, Func&lt;TValue, TNext, TResult&gt;)**

The second `from` of a query, when it is a task.

```csharp
public static Task<Result<TResult>> SelectMany<TValue, TNext, TResult>(Task<Result<TValue>> resultTask, Func<TValue, Task<Result<TNext>>> selector, Func<TValue, TNext, TResult> resultSelector)
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`selector` Func&lt;TValue, Task&lt;Result&lt;TNext&gt;&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult&gt;<br>

#### Returns

Task&lt;Result&lt;TResult&gt;&gt;<br>
