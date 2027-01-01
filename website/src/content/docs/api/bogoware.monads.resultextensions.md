---
title: "ResultExtensions class API reference"
description: "API reference for the ResultExtensions class of Bogoware.Monads: The operations of a Result<TValue> whose functions do not take its value."
sidebar:
  label: "ResultExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The operations of a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) whose functions do not take its value.

```csharp
public static class ResultExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [ResultExtensions](/Monads/api/bogowaremonadsresultextensions/)<br>
Attributes [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **Map&lt;TValue, TNewValue&gt;(Result&lt;TValue&gt;, TNewValue)**

Replaces the value of a success; a failure keeps its error.

```csharp
public static Result<TNewValue> Map<TValue, TNewValue>(Result<TValue> result, TNewValue value)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`value` TNewValue<br>

#### Returns

Result&lt;TNewValue&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Result&lt;TValue&gt;, Func&lt;TNewValue&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public static Result<TNewValue> Map<TValue, TNewValue>(Result<TValue> result, Func<TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`map` Func&lt;TNewValue&gt;<br>

#### Returns

Result&lt;TNewValue&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Result&lt;TValue&gt;, Func&lt;Task&lt;TNewValue&gt;&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(Result<TValue> result, Func<Task<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`map` Func&lt;Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Result&lt;TValue&gt;, Func&lt;ValueTask&lt;TNewValue&gt;&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(Result<TValue> result, Func<ValueTask<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`map` Func&lt;ValueTask&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Result&lt;TValue&gt;, Action)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its
 error.

```csharp
public static Result<Unit> Map<TValue>(Result<TValue> result, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

[Result&lt;Unit&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **Map&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;Task&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its
 error.

```csharp
public static async Task<Result<Unit>> Map<TValue>(Result<TValue> result, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;ValueTask&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its
 error.

```csharp
public static async Task<Result<Unit>> Map<TValue>(Result<TValue> result, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **MapToUnit&lt;TValue&gt;(Result&lt;TValue&gt;)**

Drops the value of a success, and keeps the error of a failure.

```csharp
public static Result<Unit> MapToUnit<TValue>(Result<TValue> result)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

#### Returns

[Result&lt;Unit&gt;](/Monads/api/bogowaremonadsresult-1/)<br>

### **Bind&lt;TValue, TNewValue&gt;(Result&lt;TValue&gt;, Result&lt;TNewValue&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its
 error.

```csharp
public static Result<TNewValue> Bind<TValue, TNewValue>(Result<TValue> result, Result<TNewValue> next)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`next` Result&lt;TNewValue&gt;<br>

#### Returns

Result&lt;TNewValue&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Result&lt;TValue&gt;, Func&lt;Result&lt;TNewValue&gt;&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its
 error.

```csharp
public static Result<TNewValue> Bind<TValue, TNewValue>(Result<TValue> result, Func<Result<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`map` Func&lt;Result&lt;TNewValue&gt;&gt;<br>

#### Returns

Result&lt;TNewValue&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Result&lt;TValue&gt;, Func&lt;Task&lt;Result&lt;TNewValue&gt;&gt;&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its
 error.

```csharp
public static Task<Result<TNewValue>> Bind<TValue, TNewValue>(Result<TValue> result, Func<Task<Result<TNewValue>>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`map` Func&lt;Task&lt;Result&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Result&lt;TValue&gt;, Error)**

Changes the error of a failure; a success does not change.

```csharp
public static Result<TValue> MapError<TValue>(Result<TValue> result, Error error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Returns

Result&lt;TValue&gt;<br>

### **MapError&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;Error&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public static Result<TValue> MapError<TValue>(Result<TValue> result, Func<Error> map)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`map` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Result&lt;TValue&gt;<br>

### **MapError&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;Task&lt;Error&gt;&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public static async Task<Result<TValue>> MapError<TValue>(Result<TValue> result, Func<Task<Error>> map)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`map` [Func&lt;Task&lt;Error&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue, TError&gt;(Result&lt;TValue&gt;, Func&lt;Task&lt;TError&gt;&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public static async Task<Result<TValue>> MapError<TValue, TError>(Result<TValue> result, Func<Task<TError>> map) where TError : Error
```

#### Type Parameters

`TValue`<br>

`TError`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`map` Func&lt;Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;TValue, Boolean&gt;, Func&lt;Error&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static Result<TValue> Ensure<TValue>(Result<TValue> result, Func<TValue, bool> predicate, Func<Error> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Result&lt;TValue&gt;<br>

### **Ensure&lt;TValue, TError&gt;(Result&lt;TValue&gt;, Func&lt;TValue, Boolean&gt;, Func&lt;Task&lt;TError&gt;&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue, TError>(Result<TValue> result, Func<TValue, bool> predicate, Func<Task<TError>> error) where TError : Error
```

#### Type Parameters

`TValue`<br>

`TError`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` Func&lt;Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Func&lt;Error&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue>(Result<TValue> result, Func<TValue, Task<bool>> predicate, Func<Error> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue, TError&gt;(Result&lt;TValue&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Func&lt;Task&lt;TError&gt;&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue, TError>(Result<TValue> result, Func<TValue, Task<bool>> predicate, Func<Task<TError>> error) where TError : Error
```

#### Type Parameters

`TValue`<br>

`TError`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` Func&lt;Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **RecoverWith&lt;TValue&gt;(Result&lt;TValue&gt;, TValue)**

Turns a failure into a success with the value; a success does not change.

```csharp
public static Result<TValue> RecoverWith<TValue>(Result<TValue> result, TValue value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`value` TValue<br>

#### Returns

Result&lt;TValue&gt;<br>

### **RecoverWith&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;TValue&gt;)**

Turns a failure into a success with the value; a success does not change.

```csharp
public static Result<TValue> RecoverWith<TValue>(Result<TValue> result, Func<TValue> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`value` Func&lt;TValue&gt;<br>

#### Returns

Result&lt;TValue&gt;<br>

### **RecoverWith&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;Task&lt;TValue&gt;&gt;)**

Turns a failure into a success with the value; a success does not change.

```csharp
public static async Task<Result<TValue>> RecoverWith<TValue>(Result<TValue> result, Func<Task<TValue>> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`value` Func&lt;Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnSuccess&lt;TValue&gt;(Result&lt;TValue&gt;, Action)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static Result<TValue> OnSuccess<TValue>(Result<TValue> result, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Result&lt;TValue&gt;<br>

### **OnSuccess&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;Task&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnSuccess<TValue>(Result<TValue> result, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnSuccess&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;ValueTask&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnSuccess<TValue>(Result<TValue> result, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure&lt;TValue&gt;(Result&lt;TValue&gt;, Action)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static Result<TValue> OnFailure<TValue>(Result<TValue> result, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Result&lt;TValue&gt;<br>

### **OnFailure&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;Task&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnFailure<TValue>(Result<TValue> result, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;ValueTask&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnFailure<TValue>(Result<TValue> result, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Result&lt;TValue&gt;, Action)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static Result<TValue> OnEither<TValue>(Result<TValue> result, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Result&lt;TValue&gt;<br>

### **OnEither&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;Task&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnEither<TValue>(Result<TValue> result, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Result&lt;TValue&gt;, Func&lt;ValueTask&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnEither<TValue>(Result<TValue> result, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **ThrowIfFailure&lt;TValue&gt;(Result&lt;TValue&gt;)**

Throws a [ResultFailedException](/Monads/api/bogowaremonadsresultfailedexception/) on a failure. The exception of a [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/) is its inner exception.

```csharp
public static void ThrowIfFailure<TValue>(Result<TValue> result)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Result&lt;TValue&gt;<br>
