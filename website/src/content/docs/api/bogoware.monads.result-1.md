---
title: "Result<TValue> struct API reference"
description: "API reference for the Result<TValue> struct of Bogoware.Monads: Represents the result of an operation that may fail."
sidebar:
  label: "Result<TValue>"
  order: 99
---


Namespace: Bogoware.Monads

Represents the result of an operation that may fail.

```csharp
public readonly struct Result<TValue>
```

## Type Parameters

`TValue`<br>

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/en-us/dotnet/api/system.valuetype) → [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>
Implements [IResult](/Monads/api/bogowaremonadsiresult/), IEquatable&lt;Result&lt;TValue&gt;&gt;, IUnionMembers&lt;TValue&gt;<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [IsReadOnlyAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.isreadonlyattribute), UnionAttribute, [JsonConverterAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.serialization.jsonconverterattribute)

**Remarks:**

A [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) whose value is an [Error](/Monads/api/bogowaremonadserror/) is not supported: nothing tells its two cases apart.

## Properties

### **IsSuccess**

Is `true` if the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) is successful, otherwise `false`.

```csharp
public bool IsSuccess { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **IsFailure**

Is `true` if the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) is failed, otherwise `false`.

```csharp
public bool IsFailure { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

## Constructors

### **Result(TValue)**

Initializes a successful instance of the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) with the given `value`.

```csharp
public Result(TValue value)
```

#### Parameters

`value` TValue<br>

#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
The value is `null`: an optional success is a `Result<Maybe<T>>`.

### **Result(Error)**

Initializes a failed instance of the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) with the given `error`.

```csharp
public Result(Error error)
```

#### Parameters

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
The error is `null`.

### **Result(Result&lt;TValue&gt;)**

Copies a result.

```csharp
public Result(Result<TValue> result)
```

#### Parameters

`result` [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

## Methods

### **GetValueOrThrow()**

Returns the value of a success, otherwise throws a [ResultFailedException](/Monads/api/bogowaremonadsresultfailedexception/).
 This method is unsafe: prefer a `switch`, `Match` or `GetValue`, which say what happens on a failure.

```csharp
public TValue GetValueOrThrow()
```

#### Returns

TValue<br>

#### Exceptions

[ResultFailedException](/Monads/api/bogowaremonadsresultfailedexception/)<br>
The result is a failure.

### **GetErrorOrThrow()**

Returns the error of a failure, otherwise throws a [ResultSuccessException](/Monads/api/bogowaremonadsresultsuccessexception/).
 This method is unsafe: prefer a `switch` or `Match`, which say what happens on a success.

```csharp
public Error GetErrorOrThrow()
```

#### Returns

[Error](/Monads/api/bogowaremonadserror/)<br>

#### Exceptions

[ResultSuccessException](/Monads/api/bogowaremonadsresultsuccessexception/)<br>
The result is a success.

### **Map&lt;TNewValue&gt;(Func&lt;TValue, TNewValue&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public Result<TNewValue> Map<TNewValue>(Func<TValue, TNewValue> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, TNewValue&gt;<br>

#### Returns

Result&lt;TNewValue&gt;<br>

### **Map&lt;TNewValue&gt;(Func&lt;TValue, Task&lt;TNewValue&gt;&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public async Task<Result<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue>> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TNewValue&gt;(Func&lt;TValue, ValueTask&lt;TNewValue&gt;&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public async Task<Result<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue>> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, ValueTask&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map(Action&lt;TValue&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its error.

```csharp
public Result<Unit> Map(Action<TValue> action)
```

#### Parameters

`action` Action&lt;TValue&gt;<br>

#### Returns

[Result&lt;Unit&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **Map(Func&lt;TValue, Task&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its error.

```csharp
public async Task<Result<Unit>> Map(Func<TValue, Task> action)
```

#### Parameters

`action` Func&lt;TValue, Task&gt;<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map(Func&lt;TValue, ValueTask&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its error.

```csharp
public async Task<Result<Unit>> Map(Func<TValue, ValueTask> action)
```

#### Parameters

`action` Func&lt;TValue, ValueTask&gt;<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Bind&lt;TNewValue&gt;(Func&lt;TValue, Result&lt;TNewValue&gt;&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its error.

```csharp
public Result<TNewValue> Bind<TNewValue>(Func<TValue, Result<TNewValue>> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, Result&lt;TNewValue&gt;&gt;<br>

#### Returns

Result&lt;TNewValue&gt;<br>

### **Bind&lt;TNewValue&gt;(Func&lt;TValue, Task&lt;Result&lt;TNewValue&gt;&gt;&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its error.

```csharp
public Task<Result<TNewValue>> Bind<TNewValue>(Func<TValue, Task<Result<TNewValue>>> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, Task&lt;Result&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **MapError(Func&lt;Error, Error&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public Result<TValue> MapError(Func<Error, Error> map)
```

#### Parameters

`map` [Func&lt;Error, Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

[Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **MapError(Func&lt;Error, Task&lt;Error&gt;&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public async Task<Result<TValue>> MapError(Func<Error, Task<Error>> map)
```

#### Parameters

`map` [Func&lt;Error, Task&lt;Error&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TError&gt;(Func&lt;Error, Task&lt;TError&gt;&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public async Task<Result<TValue>> MapError<TError>(Func<Error, Task<TError>> map) where TError : Error
```

#### Type Parameters

`TError`<br>

#### Parameters

`map` Func&lt;Error, Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure(Func&lt;TValue, Boolean&gt;, Error)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
 created only then.

```csharp
public Result<TValue> Ensure(Func<TValue, bool> predicate, Error error)
```

#### Parameters

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Returns

[Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **Ensure(Func&lt;TValue, Boolean&gt;, Func&lt;TValue, Error&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
 created only then.

```csharp
public Result<TValue> Ensure(Func<TValue, bool> predicate, Func<TValue, Error> error)
```

#### Parameters

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` Func&lt;TValue, Error&gt;<br>

#### Returns

[Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **Ensure&lt;TError&gt;(Func&lt;TValue, Boolean&gt;, Func&lt;TValue, Task&lt;TError&gt;&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
 created only then.

```csharp
public async Task<Result<TValue>> Ensure<TError>(Func<TValue, bool> predicate, Func<TValue, Task<TError>> error) where TError : Error
```

#### Type Parameters

`TError`<br>

#### Parameters

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` Func&lt;TValue, Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure(Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Error)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
 created only then.

```csharp
public async Task<Result<TValue>> Ensure(Func<TValue, Task<bool>> predicate, Error error)
```

#### Parameters

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure(Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Func&lt;TValue, Error&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
 created only then.

```csharp
public async Task<Result<TValue>> Ensure(Func<TValue, Task<bool>> predicate, Func<TValue, Error> error)
```

#### Parameters

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` Func&lt;TValue, Error&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TError&gt;(Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Func&lt;TValue, Task&lt;TError&gt;&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error is
 created only then.

```csharp
public async Task<Result<TValue>> Ensure<TError>(Func<TValue, Task<bool>> predicate, Func<TValue, Task<TError>> error) where TError : Error
```

#### Type Parameters

`TError`<br>

#### Parameters

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` Func&lt;TValue, Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **RecoverWith(Func&lt;Error, TValue&gt;)**

Turns a failure into a success with the value; a success does not change.

```csharp
public Result<TValue> RecoverWith(Func<Error, TValue> value)
```

#### Parameters

`value` Func&lt;Error, TValue&gt;<br>

#### Returns

[Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **RecoverWith(Func&lt;Error, Task&lt;TValue&gt;&gt;)**

Turns a failure into a success with the value; a success does not change.

```csharp
public async Task<Result<TValue>> RecoverWith(Func<Error, Task<TValue>> value)
```

#### Parameters

`value` Func&lt;Error, Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, TResult&gt;, TResult)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public TResult Match<TResult>(Func<TValue, TResult> success, TResult failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, TResult&gt;<br>

`failure` TResult<br>

#### Returns

TResult<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, TResult&gt;, Func&lt;Error, TResult&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public TResult Match<TResult>(Func<TValue, TResult> success, Func<Error, TResult> failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;Error, TResult&gt;<br>

#### Returns

TResult<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, TResult&gt;, Func&lt;Error, Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, TResult> success, Func<Error, Task<TResult>> failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;Error, Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, Task&lt;TResult&gt;&gt;, TResult)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, TResult failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` TResult<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;Error, TResult&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Error, TResult> failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` Func&lt;Error, TResult&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;Error, Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Error, Task<TResult>> failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` Func&lt;Error, Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, TResult&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public TResult Match<TResult>(Func<TValue, TResult> success, Func<TResult> failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;TResult&gt;<br>

#### Returns

TResult<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, TResult&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, TResult> success, Func<Task<TResult>> failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<TResult> failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` Func&lt;TResult&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a failure.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> success, Func<Task<TResult>> failure)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` Func&lt;Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **GetValue(TValue)**

Returns the value of a success, or the default one on a failure.

```csharp
public TValue GetValue(TValue defaultValue)
```

#### Parameters

`defaultValue` TValue<br>

#### Returns

TValue<br>

### **GetValue(Func&lt;TValue&gt;)**

Returns the value of a success, or the default one on a failure.

```csharp
public TValue GetValue(Func<TValue> defaultValue)
```

#### Parameters

`defaultValue` Func&lt;TValue&gt;<br>

#### Returns

TValue<br>

### **GetValue(Func&lt;Task&lt;TValue&gt;&gt;)**

Returns the value of a success, or the default one on a failure.

```csharp
public async Task<TValue> GetValue(Func<Task<TValue>> defaultValue)
```

#### Parameters

`defaultValue` Func&lt;Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;TValue&gt;<br>

### **Satisfy(Func&lt;TValue, Boolean&gt;)**

Tells if it is a success and its value satisfies the predicate.

```csharp
public bool Satisfy(Func<TValue, bool> predicate)
```

#### Parameters

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **Satisfy(Func&lt;TValue, Task&lt;Boolean&gt;&gt;)**

Tells if it is a success and its value satisfies the predicate.

```csharp
public Task<bool> Satisfy(Func<TValue, Task<bool>> predicate)
```

#### Parameters

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **OnSuccess(Action&lt;TValue&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public Result<TValue> OnSuccess(Action<TValue> action)
```

#### Parameters

`action` Action&lt;TValue&gt;<br>

#### Returns

[Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **OnSuccess(Func&lt;TValue, Task&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public async Task<Result<TValue>> OnSuccess(Func<TValue, Task> action)
```

#### Parameters

`action` Func&lt;TValue, Task&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnSuccess(Func&lt;TValue, ValueTask&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public async Task<Result<TValue>> OnSuccess(Func<TValue, ValueTask> action)
```

#### Parameters

`action` Func&lt;TValue, ValueTask&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure(Action&lt;Error&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public Result<TValue> OnFailure(Action<Error> action)
```

#### Parameters

`action` [Action&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1)<br>

#### Returns

[Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **OnFailure(Func&lt;Error, Task&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public async Task<Result<TValue>> OnFailure(Func<Error, Task> action)
```

#### Parameters

`action` [Func&lt;Error, Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure(Func&lt;Error, ValueTask&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public async Task<Result<TValue>> OnFailure(Func<Error, ValueTask> action)
```

#### Parameters

`action` [Func&lt;Error, ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither(Action&lt;Result&lt;TValue&gt;&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public Result<TValue> OnEither(Action<Result<TValue>> action)
```

#### Parameters

`action` Action&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

[Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **OnEither(Func&lt;Result&lt;TValue&gt;, Task&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public async Task<Result<TValue>> OnEither(Func<Result<TValue>, Task> action)
```

#### Parameters

`action` Func&lt;Result&lt;TValue&gt;, Task&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither(Func&lt;Result&lt;TValue&gt;, ValueTask&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public async Task<Result<TValue>> OnEither(Func<Result<TValue>, ValueTask> action)
```

#### Parameters

`action` Func&lt;Result&lt;TValue&gt;, ValueTask&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Equals(Result&lt;TValue&gt;)**

```csharp
public new bool Equals(Result<TValue> other)
```

#### Parameters

`other` [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **Equals(Object)**

```csharp
public override bool Equals(object? obj)
```

#### Parameters

`obj` [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **GetHashCode()**

```csharp
public override int GetHashCode()
```

#### Returns

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

### **ToString()**

```csharp
public override string ToString()
```

#### Returns

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Operators

### **implicit operator Result&lt;TValue&gt;(TValue)**

Turns a value into a success. A `null` throws an [ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception).

```csharp
public static implicit operator Result<TValue>(TValue value)
```

#### Parameters

`value` TValue<br>

#### Returns

[Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **implicit operator Result&lt;TValue&gt;(Error)**

Turns an error into a failure.

```csharp
public static implicit operator Result<TValue>(Error error)
```

#### Parameters

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Returns

[Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **operator ==(Result&lt;TValue&gt;, Result&lt;TValue&gt;)**

```csharp
public static bool operator ==(Result<TValue> left, Result<TValue> right)
```

#### Parameters

`left` [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

`right` [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **operator !=(Result&lt;TValue&gt;, Result&lt;TValue&gt;)**

```csharp
public static bool operator !=(Result<TValue> left, Result<TValue> right)
```

#### Parameters

`left` [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

`right` [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
