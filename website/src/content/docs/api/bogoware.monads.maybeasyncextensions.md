---
title: "MaybeAsyncExtensions class API reference"
description: "API reference for the MaybeAsyncExtensions class of Bogoware.Monads: The operations of a Maybe<TValue> on a task of it."
sidebar:
  label: "MaybeAsyncExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The operations of a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/) on a task of it.

```csharp
public static class MaybeAsyncExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [MaybeAsyncExtensions](/Monads/api/bogowaremonadsmaybeasyncextensions/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **Bind&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Maybe&lt;TNewValue&gt;&gt;)**

Goes on with the operation that gives another [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), if there is a value.

```csharp
public static async Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<Maybe<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;Maybe&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Maybe&lt;TNewValue&gt;&gt;)**

Goes on with the operation that gives another [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), if there is a value.

```csharp
public static async Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Maybe<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Maybe&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;)**

Goes on with the operation that gives another [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), if there is a value.

```csharp
public static async Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<Task<Maybe<TNewValue>>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;)**

Goes on with the operation that gives another [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), if there is a value.

```csharp
public static async Task<Maybe<TNewValue>> Bind<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<Maybe<TNewValue>>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, TResult)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, TResult> value, TResult none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue, TResult&gt;<br>

`none` TResult<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, TResult> value, Func<TResult> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue, TResult&gt;<br>

`none` Func&lt;TResult&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, TResult> value, Func<Task<TResult>> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue, TResult&gt;<br>

`none` Func&lt;Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, TResult)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<TResult>> value, TResult none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`none` TResult<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<TResult>> value, Func<TResult> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`none` Func&lt;TResult&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<TResult>> value, Func<Task<TResult>> none)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`none` Func&lt;Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **OnSome&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Action)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnSome<TValue>(Task<Maybe<TValue>> maybeTask, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnSome&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnSome<TValue>(Task<Maybe<TValue>> maybeTask, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnSome&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;ValueTask&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnSome<TValue>(Task<Maybe<TValue>> maybeTask, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnSome&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Action&lt;TValue&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnSome<TValue>(Task<Maybe<TValue>> maybeTask, Action<TValue> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Action&lt;TValue&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnSome&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnSome<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Func&lt;TValue, Task&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnSome&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, ValueTask&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnSome<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Func&lt;TValue, ValueTask&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnNone&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Action)**

Runs the action if there is no value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnNone<TValue>(Task<Maybe<TValue>> maybeTask, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnNone&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&gt;)**

Runs the action if there is no value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnNone<TValue>(Task<Maybe<TValue>> maybeTask, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnNone&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;ValueTask&gt;)**

Runs the action if there is no value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnNone<TValue>(Task<Maybe<TValue>> maybeTask, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Action)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnEither<TValue>(Task<Maybe<TValue>> maybeTask, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnEither<TValue>(Task<Maybe<TValue>> maybeTask, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;ValueTask&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnEither<TValue>(Task<Maybe<TValue>> maybeTask, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Action&lt;Maybe&lt;TValue&gt;&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnEither<TValue>(Task<Maybe<TValue>> maybeTask, Action<Maybe<TValue>> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Action&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Maybe&lt;TValue&gt;, Task&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnEither<TValue>(Task<Maybe<TValue>> maybeTask, Func<Maybe<TValue>, Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Func&lt;Maybe&lt;TValue&gt;, Task&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Maybe&lt;TValue&gt;, ValueTask&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static async Task<Maybe<TValue>> OnEither<TValue>(Task<Maybe<TValue>> maybeTask, Func<Maybe<TValue>, ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Func&lt;Maybe&lt;TValue&gt;, ValueTask&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **GetValue&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, TValue)**

Returns the value, or the default one if there is none.

```csharp
public static async Task<TValue> GetValue<TValue>(Task<Maybe<TValue>> maybeTask, TValue defaultValue)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`defaultValue` TValue<br>

#### Returns

Task&lt;TValue&gt;<br>

### **GetValue&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue&gt;)**

Returns the value, or the default one if there is none.

```csharp
public static async Task<TValue> GetValue<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue> defaultValue)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`defaultValue` Func&lt;TValue&gt;<br>

#### Returns

Task&lt;TValue&gt;<br>

### **GetValue&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&lt;TValue&gt;&gt;)**

Returns the value, or the default one if there is none.

```csharp
public static async Task<TValue> GetValue<TValue>(Task<Maybe<TValue>> maybeTask, Func<Task<TValue>> defaultValue)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`defaultValue` Func&lt;Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;TValue&gt;<br>

### **GetValueOrThrow&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;)**

Returns the value, otherwise throws a [MaybeNoneException](/Monads/api/bogowaremonadsmaybenoneexception/). Prefer `Match` or `GetValue`, which say what happens on a `None`.

```csharp
public static async Task<TValue> GetValueOrThrow<TValue>(Task<Maybe<TValue>> maybeTask)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;TValue&gt;<br>

### **Satisfy&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;)**

Tells if there is a value and it satisfies the predicate.

```csharp
public static async Task<bool> Satisfy<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Satisfy&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;)**

Tells if there is a value and it satisfies the predicate.

```csharp
public static async Task<bool> Satisfy<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<bool>> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **WithDefault&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, TValue)**

Gives a default value to a `None`; a `Some` does not change.

```csharp
public static async Task<Maybe<TValue>> WithDefault<TValue>(Task<Maybe<TValue>> maybeTask, TValue value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` TValue<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **WithDefault&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue&gt;)**

Gives a default value to a `None`; a `Some` does not change.

```csharp
public static async Task<Maybe<TValue>> WithDefault<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **WithDefault&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&lt;TValue&gt;&gt;)**

Gives a default value to a `None`; a `Some` does not change.

```csharp
public static async Task<Maybe<TValue>> WithDefault<TValue>(Task<Maybe<TValue>> maybeTask, Func<Task<TValue>> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` Func&lt;Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **MapToResult&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;)**

Converts to a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/): a `None` becomes a failure with the error, by
 default a [MaybeNoneError](/Monads/api/bogowaremonadsmaybenoneerror/).

```csharp
public static async Task<Result<TValue>> MapToResult<TValue>(Task<Maybe<TValue>> maybeTask)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapToResult&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Error&gt;)**

Converts to a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/): a `None` becomes a failure with the error, by
 default a [MaybeNoneError](/Monads/api/bogowaremonadsmaybenoneerror/).

```csharp
public static async Task<Result<TValue>> MapToResult<TValue>(Task<Maybe<TValue>> maybeTask, Func<Error> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`error` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapToResult&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&lt;Error&gt;&gt;)**

Converts to a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/): a `None` becomes a failure with the error, by
 default a [MaybeNoneError](/Monads/api/bogowaremonadsmaybenoneerror/).

```csharp
public static async Task<Result<TValue>> MapToResult<TValue>(Task<Maybe<TValue>> maybeTask, Func<Task<Error>> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`error` [Func&lt;Task&lt;Error&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, TNewValue)**

Replaces the value with a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, TNewValue value)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` TNewValue<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, TNewValue?)**

Replaces the value with a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, TNewValue? value) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`value` TNewValue?<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TNewValue&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TNewValue&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<Task<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;ValueTask&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<ValueTask<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;ValueTask&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TNewValue?&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TNewValue?> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TNewValue?&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&lt;TNewValue?&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<Task<TNewValue?>> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;Task&lt;TNewValue?&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;ValueTask&lt;TNewValue?&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<ValueTask<TNewValue?>> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;ValueTask&lt;TNewValue?&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Action)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static async Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static async Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;ValueTask&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static async Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TNewValue&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, TNewValue&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, ValueTask&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, ValueTask<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, ValueTask&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TNewValue?&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, TNewValue?> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, TNewValue?&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TNewValue?&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<TNewValue?>> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Task&lt;TNewValue?&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, ValueTask&lt;TNewValue?&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static async Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, ValueTask<TNewValue?>> map) where TNewValue : struct
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, ValueTask&lt;TNewValue?&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Action&lt;TValue&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static async Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Action<TValue> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Action&lt;TValue&gt;<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static async Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Func&lt;TValue, Task&gt;<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, ValueTask&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static async Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Func&lt;TValue, ValueTask&gt;<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>
