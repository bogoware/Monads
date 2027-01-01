---
title: "MaybeExtensions class API reference"
description: "API reference for the MaybeExtensions class of Bogoware.Monads: The operations of a Maybe<TValue> whose functions do not take its value."
sidebar:
  label: "MaybeExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The operations of a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/) whose functions do not take its value.

```csharp
public static class MaybeExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [MaybeExtensions](/Monads/api/bogowaremonadsmaybeextensions/)<br>
Attributes [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, TNewValue)**

Replaces the value with a new one; `null` becomes `None`.

```csharp
public static Maybe<TNewValue> Map<TValue, TNewValue>(Maybe<TValue> maybe, TNewValue value)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`value` TNewValue<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, TNewValue?)**

Replaces the value with a new one; `null` becomes `None`.

```csharp
public static Maybe<TNewValue> Map<TValue, TNewValue>(Maybe<TValue> maybe, TNewValue? value) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`value` TNewValue?<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;TNewValue&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Maybe<TNewValue> Map<TValue, TNewValue>(Maybe<TValue> maybe, Func<TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;TNewValue&gt;<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Maybe<TValue> maybe, Func<Task<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;ValueTask&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Maybe<TValue> maybe, Func<ValueTask<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;ValueTask&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;TNewValue?&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Maybe<TNewValue> Map<TValue, TNewValue>(Maybe<TValue> maybe, Func<TNewValue?> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;TNewValue?&gt;<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&lt;TNewValue?&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Maybe<TValue> maybe, Func<Task<TNewValue?>> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;Task&lt;TNewValue?&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;ValueTask&lt;TNewValue?&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Maybe<TValue> maybe, Func<ValueTask<TNewValue?>> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;ValueTask&lt;TNewValue?&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Maybe&lt;TValue&gt;, Action)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static Maybe<Unit> Map<TValue>(Maybe<TValue> maybe, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

[Maybe&lt;Unit&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

### **Map&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static async Task<Maybe<Unit>> Map<TValue>(Maybe<TValue> maybe, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;ValueTask&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static async Task<Maybe<Unit>> Map<TValue>(Maybe<TValue> maybe, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Bind&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Maybe&lt;TNewValue&gt;&gt;)**

Goes on with the operation that gives another [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), if there is a value.

```csharp
public static Maybe<TNewValue> Bind<TValue, TNewValue>(Maybe<TValue> maybe, Func<Maybe<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;Maybe&lt;TNewValue&gt;&gt;<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;)**

Goes on with the operation that gives another [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), if there is a value.

```csharp
public static Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(Maybe<TValue> maybe, Func<Task<Maybe<TNewValue>>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **OnSome&lt;TValue&gt;(Maybe&lt;TValue&gt;, Action)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static Maybe<TValue> OnSome<TValue>(Maybe<TValue> maybe, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **OnSome&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnSome<TValue>(Maybe<TValue> maybe, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnSome&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;ValueTask&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnSome<TValue>(Maybe<TValue> maybe, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnNone&lt;TValue&gt;(Maybe&lt;TValue&gt;, Action)**

Runs the action if there is no value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static Maybe<TValue> OnNone<TValue>(Maybe<TValue> maybe, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **OnNone&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&gt;)**

Runs the action if there is no value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnNone<TValue>(Maybe<TValue> maybe, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnNone&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;ValueTask&gt;)**

Runs the action if there is no value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnNone<TValue>(Maybe<TValue> maybe, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Maybe&lt;TValue&gt;, Action)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static Maybe<TValue> OnEither<TValue>(Maybe<TValue> maybe, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **OnEither&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnEither<TValue>(Maybe<TValue> maybe, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;ValueTask&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnEither<TValue>(Maybe<TValue> maybe, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **WithDefault&lt;TValue&gt;(Maybe&lt;TValue&gt;, TValue)**

Gives a default value to a `None`; a `Some` does not change.

```csharp
public static Maybe<TValue> WithDefault<TValue>(Maybe<TValue> maybe, TValue value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`value` TValue<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **WithDefault&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;TValue&gt;)**

Gives a default value to a `None`; a `Some` does not change.

```csharp
public static Maybe<TValue> WithDefault<TValue>(Maybe<TValue> maybe, Func<TValue> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`value` Func&lt;TValue&gt;<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **WithDefault&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&lt;TValue&gt;&gt;)**

Gives a default value to a `None`; a `Some` does not change.

```csharp
public static async Task<Maybe<TValue>> WithDefault<TValue>(Maybe<TValue> maybe, Func<Task<TValue>> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`value` Func&lt;Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **MapToResult&lt;TValue&gt;(Maybe&lt;TValue&gt;)**

Converts to a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/): a `None` becomes a failure with the error, by
 default a [MaybeNoneError](/Monads/api/bogowaremonadsmaybenoneerror/).

```csharp
public static Result<TValue> MapToResult<TValue>(Maybe<TValue> maybe)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

#### Returns

Result&lt;TValue&gt;<br>

### **MapToResult&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Error&gt;)**

Converts to a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/): a `None` becomes a failure with the error, by
 default a [MaybeNoneError](/Monads/api/bogowaremonadsmaybenoneerror/).

```csharp
public static Result<TValue> MapToResult<TValue>(Maybe<TValue> maybe, Func<Error> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`error` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Result&lt;TValue&gt;<br>

### **MapToResult&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&lt;Error&gt;&gt;)**

Converts to a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/): a `None` becomes a failure with the error, by
 default a [MaybeNoneError](/Monads/api/bogowaremonadsmaybenoneerror/).

```csharp
public static async Task<Result<TValue>> MapToResult<TValue>(Maybe<TValue> maybe, Func<Task<Error>> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`error` [Func&lt;Task&lt;Error&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>
