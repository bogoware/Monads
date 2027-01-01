---
title: "MaybeLinqExtensions class API reference"
description: "API reference for the MaybeLinqExtensions class of Bogoware.Monads: The LINQ query syntax on a Maybe<TValue> and on a task of it: the result of a query is a…"
sidebar:
  label: "MaybeLinqExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The LINQ query syntax on a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/) and on a task of it: the result of a query is a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/),
 or a task of it if one of the sources is a task.

```csharp
public static class MaybeLinqExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [MaybeLinqExtensions](/Monads/api/bogowaremonadsmaybelinqextensions/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **Select&lt;TValue, TResult&gt;(Maybe&lt;TValue&gt;, Func&lt;TValue, TResult&gt;)**

The `select` of a query: the same as `Map`.

```csharp
public static Maybe<TResult> Select<TValue, TResult>(Maybe<TValue> maybe, Func<TValue, TResult> selector)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`selector` Func&lt;TValue, TResult&gt;<br>

#### Returns

Maybe&lt;TResult&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Maybe&lt;TValue&gt;, Func&lt;TValue, Maybe&lt;TNext&gt;&gt;, Func&lt;TValue, TNext, TResult&gt;)**

The second `from` of a query: the same as `Bind` followed by `Map`.

```csharp
public static Maybe<TResult> SelectMany<TValue, TNext, TResult>(Maybe<TValue> maybe, Func<TValue, Maybe<TNext>> selector, Func<TValue, TNext, TResult> resultSelector)
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`selector` Func&lt;TValue, Maybe&lt;TNext&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult&gt;<br>

#### Returns

Maybe&lt;TResult&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Maybe&lt;TValue&gt;, Func&lt;TValue, Task&lt;Maybe&lt;TNext&gt;&gt;&gt;, Func&lt;TValue, TNext, TResult&gt;)**

The second `from` of a query, when it is a task.

```csharp
public static Task<Maybe<TResult>> SelectMany<TValue, TNext, TResult>(Maybe<TValue> maybe, Func<TValue, Task<Maybe<TNext>>> selector, Func<TValue, TNext, TResult> resultSelector)
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`selector` Func&lt;TValue, Task&lt;Maybe&lt;TNext&gt;&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult&gt;<br>

#### Returns

Task&lt;Maybe&lt;TResult&gt;&gt;<br>

### **Select&lt;TValue, TResult&gt;(Maybe&lt;TValue&gt;, Func&lt;TValue, TResult?&gt;)**

The `select` of a query: the same as `Map`.

```csharp
public static Maybe<TResult> Select<TValue, TResult>(Maybe<TValue> maybe, Func<TValue, TResult?> selector) where TResult : struct
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`selector` Func&lt;TValue, TResult?&gt;<br>

#### Returns

Maybe&lt;TResult&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Maybe&lt;TValue&gt;, Func&lt;TValue, Maybe&lt;TNext&gt;&gt;, Func&lt;TValue, TNext, TResult?&gt;)**

The second `from` of a query: the same as `Bind` followed by `Map`.

```csharp
public static Maybe<TResult> SelectMany<TValue, TNext, TResult>(Maybe<TValue> maybe, Func<TValue, Maybe<TNext>> selector, Func<TValue, TNext, TResult?> resultSelector) where TResult : struct
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`selector` Func&lt;TValue, Maybe&lt;TNext&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult?&gt;<br>

#### Returns

Maybe&lt;TResult&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Maybe&lt;TValue&gt;, Func&lt;TValue, Task&lt;Maybe&lt;TNext&gt;&gt;&gt;, Func&lt;TValue, TNext, TResult?&gt;)**

The second `from` of a query, when it is a task.

```csharp
public static Task<Maybe<TResult>> SelectMany<TValue, TNext, TResult>(Maybe<TValue> maybe, Func<TValue, Task<Maybe<TNext>>> selector, Func<TValue, TNext, TResult?> resultSelector) where TResult : struct
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`selector` Func&lt;TValue, Task&lt;Maybe&lt;TNext&gt;&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult?&gt;<br>

#### Returns

Task&lt;Maybe&lt;TResult&gt;&gt;<br>

### **Where&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;TValue, Boolean&gt;)**

The `where` of a query: keeps the value if it satisfies the predicate, otherwise gives
 `None`.

```csharp
public static Maybe<TValue> Where<TValue>(Maybe<TValue> maybe, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **Where&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;)**

Keeps the value if it satisfies the predicate, otherwise gives `None`.

```csharp
public static async Task<Maybe<TValue>> Where<TValue>(Maybe<TValue> maybe, Func<TValue, Task<bool>> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **Select&lt;TValue, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;)**

The `select` of a query: the same as `Map`.

```csharp
public static Task<Maybe<TResult>> Select<TValue, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, TResult> selector)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`selector` Func&lt;TValue, TResult&gt;<br>

#### Returns

Task&lt;Maybe&lt;TResult&gt;&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Maybe&lt;TNext&gt;&gt;, Func&lt;TValue, TNext, TResult&gt;)**

The second `from` of a query: the same as `Bind` followed by `Map`.

```csharp
public static Task<Maybe<TResult>> SelectMany<TValue, TNext, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, Maybe<TNext>> selector, Func<TValue, TNext, TResult> resultSelector)
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`selector` Func&lt;TValue, Maybe&lt;TNext&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult&gt;<br>

#### Returns

Task&lt;Maybe&lt;TResult&gt;&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Maybe&lt;TNext&gt;&gt;&gt;, Func&lt;TValue, TNext, TResult&gt;)**

The second `from` of a query, when it is a task.

```csharp
public static Task<Maybe<TResult>> SelectMany<TValue, TNext, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<Maybe<TNext>>> selector, Func<TValue, TNext, TResult> resultSelector)
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`selector` Func&lt;TValue, Task&lt;Maybe&lt;TNext&gt;&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult&gt;<br>

#### Returns

Task&lt;Maybe&lt;TResult&gt;&gt;<br>

### **Select&lt;TValue, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TResult?&gt;)**

The `select` of a query: the same as `Map`.

```csharp
public static Task<Maybe<TResult>> Select<TValue, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, TResult?> selector) where TResult : struct
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`selector` Func&lt;TValue, TResult?&gt;<br>

#### Returns

Task&lt;Maybe&lt;TResult&gt;&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Maybe&lt;TNext&gt;&gt;, Func&lt;TValue, TNext, TResult?&gt;)**

The second `from` of a query: the same as `Bind` followed by `Map`.

```csharp
public static Task<Maybe<TResult>> SelectMany<TValue, TNext, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, Maybe<TNext>> selector, Func<TValue, TNext, TResult?> resultSelector) where TResult : struct
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`selector` Func&lt;TValue, Maybe&lt;TNext&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult?&gt;<br>

#### Returns

Task&lt;Maybe&lt;TResult&gt;&gt;<br>

### **SelectMany&lt;TValue, TNext, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Maybe&lt;TNext&gt;&gt;&gt;, Func&lt;TValue, TNext, TResult?&gt;)**

The second `from` of a query, when it is a task.

```csharp
public static Task<Maybe<TResult>> SelectMany<TValue, TNext, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<Maybe<TNext>>> selector, Func<TValue, TNext, TResult?> resultSelector) where TResult : struct
```

#### Type Parameters

`TValue`<br>

`TNext`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`selector` Func&lt;TValue, Task&lt;Maybe&lt;TNext&gt;&gt;&gt;<br>

`resultSelector` Func&lt;TValue, TNext, TResult?&gt;<br>

#### Returns

Task&lt;Maybe&lt;TResult&gt;&gt;<br>

### **Where&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;)**

The `where` of a query: keeps the value if it satisfies the predicate, otherwise gives
 `None`.

```csharp
public static async Task<Maybe<TValue>> Where<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **Where&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;)**

Keeps the value if it satisfies the predicate, otherwise gives `None`.

```csharp
public static async Task<Maybe<TValue>> Where<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<bool>> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>
