---
title: "Result class API reference"
description: "API reference for the Result class of Bogoware.Monads: Creates a Result<TValue>, and runs code that can throw."
sidebar:
  label: "Result"
  order: 99
---


Namespace: Bogoware.Monads

Creates a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/), and runs code that can throw.

```csharp
public static class Result
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Result](/Monads/api/bogowaremonadsresult/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Properties

### **Unit**

The success of an operation that returns nothing.

```csharp
public static Result<Unit> Unit { get; }
```

#### Property Value

[Result&lt;Unit&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

## Methods

### **Success&lt;TValue&gt;(TValue)**

Initializes a new successful instance of the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) with the given `value`.

```csharp
public static Result<TValue> Success<TValue>(TValue value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`value` TValue<br>

#### Returns

Result&lt;TValue&gt;<br>

### **Failure&lt;TValue&gt;(String)**

Initializes a new failed instance of the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) with a [LogicError](/Monads/api/bogowaremonadslogicerror/)
 with the message `errorMessage`.

```csharp
public static Result<TValue> Failure<TValue>(string errorMessage)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`errorMessage` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

#### Returns

Result&lt;TValue&gt;<br>

### **Failure&lt;TValue&gt;(Error)**

Initializes a new failed instance of the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) with the given `error`.

```csharp
public static Result<TValue> Failure<TValue>(Error error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Returns

Result&lt;TValue&gt;<br>

### **Ensure(Boolean, Func&lt;Error&gt;)**

If the `condition` is `true` then initializes a new successful instance
 of [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/), otherwise return a failed instance of [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)
 with the given `error`.

```csharp
public static Result<Unit> Ensure(bool condition, Func<Error> error)
```

#### Parameters

`condition` [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

`error` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Result&lt;Unit&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **Ensure(Func&lt;Boolean&gt;, Func&lt;Error&gt;)**

If the `predicate` evaluates to `true` then initializes a new successful instance
 of [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/), otherwise return a failed instance of [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)
 with the given `error`.

```csharp
public static Result<Unit> Ensure(Func<bool> predicate, Func<Error> error)
```

#### Parameters

`predicate` [Func&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

`error` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Result&lt;Unit&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **Ensure(Func&lt;Task&lt;Boolean&gt;&gt;, Func&lt;Error&gt;)**

If the `predicate` evaluates to `true` then initializes a new successful instance
 of [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/), otherwise return a failed instance of [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)
 with the given `error`.

```csharp
public static async Task<Result<Unit>> Ensure(Func<Task<bool>> predicate, Func<Error> error)
```

#### Parameters

`predicate` [Func&lt;Task&lt;Boolean&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

`error` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Bind&lt;TValue&gt;(Func&lt;Result&lt;TValue&gt;&gt;)**

Initializes a new instance of the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) with the value returned by `result`.

```csharp
public static Result<TValue> Bind<TValue>(Func<Result<TValue>> result)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Func&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

Result&lt;TValue&gt;<br>

### **Bind&lt;TValue&gt;(Func&lt;Task&lt;Result&lt;TValue&gt;&gt;&gt;)**

Initializes a new instance of the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) with the value returned by `result`.

```csharp
public static Task<Result<TValue>> Bind<TValue>(Func<Task<Result<TValue>>> result)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Func&lt;Task&lt;Result&lt;TValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **From&lt;T&gt;(T)**

Initializes a new instance of the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) with the value.

```csharp
public static Result<T> From<T>(T value)
```

#### Type Parameters

`T`<br>

#### Parameters

`value` T<br>

#### Returns

Result&lt;T&gt;<br>

### **Try(Action, CancellationToken)**

Runs the action, and turns an exception into a failure with a [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/).

```csharp
public static Result<Unit> Try(Action action, CancellationToken cancellationToken = null)
```

#### Parameters

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>
The action to run.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>
A token whose cancellation is not a failure: when it is cancelled, the
 [OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception) is thrown.

#### Returns

[Result&lt;Unit&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **Try(Func&lt;Task&gt;, CancellationToken)**

Runs the action, and turns an exception into a failure with a [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/).

```csharp
public static async Task<Result<Unit>> Try(Func<Task> action, CancellationToken cancellationToken = null)
```

#### Parameters

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>
The action to run.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>
A token whose cancellation is not a failure: when it is cancelled, the
 [OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception) is thrown.

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Try(Func&lt;ValueTask&gt;, CancellationToken)**

Runs the action, and turns an exception into a failure with a [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/).

```csharp
public static async Task<Result<Unit>> Try(Func<ValueTask> action, CancellationToken cancellationToken = null)
```

#### Parameters

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>
The action to run.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>
A token whose cancellation is not a failure: when it is cancelled, the
 [OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception) is thrown.

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Try&lt;TValue&gt;(Func&lt;TValue&gt;, CancellationToken)**

Runs the function, and turns an exception into a failure with a [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/).

```csharp
public static Result<TValue> Try<TValue>(Func<TValue> function, CancellationToken cancellationToken = null)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`function` Func&lt;TValue&gt;<br>
The function to run. A `null` result is a failure.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>
A token whose cancellation is not a failure: when it is cancelled, the
 [OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception) is thrown.

#### Returns

Result&lt;TValue&gt;<br>

### **Try&lt;TValue&gt;(Func&lt;Task&lt;TValue&gt;&gt;, CancellationToken)**

Runs the function, and turns an exception into a failure with a [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/).

```csharp
public static async Task<Result<TValue>> Try<TValue>(Func<Task<TValue>> function, CancellationToken cancellationToken = null)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`function` Func&lt;Task&lt;TValue&gt;&gt;<br>
The function to run. A `null` result is a failure.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>
A token whose cancellation is not a failure: when it is cancelled, the
 [OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception) is thrown.

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Try&lt;TValue&gt;(Func&lt;ValueTask&lt;TValue&gt;&gt;, CancellationToken)**

Runs the function, and turns an exception into a failure with a [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/).

```csharp
public static async Task<Result<TValue>> Try<TValue>(Func<ValueTask<TValue>> function, CancellationToken cancellationToken = null)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`function` Func&lt;ValueTask&lt;TValue&gt;&gt;<br>
The function to run. A `null` result is a failure.

`cancellationToken` [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)<br>
A token whose cancellation is not a failure: when it is cancelled, the
 [OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception) is thrown.

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>
