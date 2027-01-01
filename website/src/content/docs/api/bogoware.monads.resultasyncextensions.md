---
title: "ResultAsyncExtensions class API reference"
description: "API reference for the ResultAsyncExtensions class of Bogoware.Monads: The operations of a Result<TValue> on a task of it."
sidebar:
  label: "ResultAsyncExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The operations of a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) on a task of it.

```csharp
public static class ResultAsyncExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [ResultAsyncExtensions](/Monads/api/bogowaremonadsresultasyncextensions/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **Ensure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;, Error)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue>(Task<Result<TValue>> resultTask, Func<TValue, bool> predicate, Error error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;, Func&lt;Error&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue>(Task<Result<TValue>> resultTask, Func<TValue, bool> predicate, Func<Error> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue, TError&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;, Func&lt;Task&lt;TError&gt;&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue, TError>(Task<Result<TValue>> resultTask, Func<TValue, bool> predicate, Func<Task<TError>> error) where TError : Error
```

#### Type Parameters

`TValue`<br>

`TError`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` Func&lt;Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;, Func&lt;TValue, Error&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue>(Task<Result<TValue>> resultTask, Func<TValue, bool> predicate, Func<TValue, Error> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` Func&lt;TValue, Error&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue, TError&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;, Func&lt;TValue, Task&lt;TError&gt;&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue, TError>(Task<Result<TValue>> resultTask, Func<TValue, bool> predicate, Func<TValue, Task<TError>> error) where TError : Error
```

#### Type Parameters

`TValue`<br>

`TError`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

`error` Func&lt;TValue, Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Error)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue>(Task<Result<TValue>> resultTask, Func<TValue, Task<bool>> predicate, Error error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Func&lt;Error&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue>(Task<Result<TValue>> resultTask, Func<TValue, Task<bool>> predicate, Func<Error> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue, TError&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Func&lt;Task&lt;TError&gt;&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue, TError>(Task<Result<TValue>> resultTask, Func<TValue, Task<bool>> predicate, Func<Task<TError>> error) where TError : Error
```

#### Type Parameters

`TValue`<br>

`TError`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` Func&lt;Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Func&lt;TValue, Error&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue>(Task<Result<TValue>> resultTask, Func<TValue, Task<bool>> predicate, Func<TValue, Error> error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` Func&lt;TValue, Error&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Ensure&lt;TValue, TError&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;, Func&lt;TValue, Task&lt;TError&gt;&gt;)**

Turns a success into a failure with the error if its value does not satisfy the predicate. The error
 is created only then.

```csharp
public static async Task<Result<TValue>> Ensure<TValue, TError>(Task<Result<TValue>> resultTask, Func<TValue, Task<bool>> predicate, Func<TValue, Task<TError>> error) where TError : Error
```

#### Type Parameters

`TValue`<br>

`TError`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

`error` Func&lt;TValue, Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **RecoverWith&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, TValue)**

Turns a failure into a success with the value; a success does not change.

```csharp
public static async Task<Result<TValue>> RecoverWith<TValue>(Task<Result<TValue>> resultTask, TValue value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`value` TValue<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **RecoverWith&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue&gt;)**

Turns a failure into a success with the value; a success does not change.

```csharp
public static async Task<Result<TValue>> RecoverWith<TValue>(Task<Result<TValue>> resultTask, Func<TValue> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`value` Func&lt;TValue&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **RecoverWith&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&lt;TValue&gt;&gt;)**

Turns a failure into a success with the value; a success does not change.

```csharp
public static async Task<Result<TValue>> RecoverWith<TValue>(Task<Result<TValue>> resultTask, Func<Task<TValue>> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`value` Func&lt;Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **RecoverWith&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error, TValue&gt;)**

Turns a failure into a success with the value; a success does not change.

```csharp
public static async Task<Result<TValue>> RecoverWith<TValue>(Task<Result<TValue>> resultTask, Func<Error, TValue> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`value` Func&lt;Error, TValue&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **RecoverWith&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error, Task&lt;TValue&gt;&gt;)**

Turns a failure into a success with the value; a success does not change.

```csharp
public static async Task<Result<TValue>> RecoverWith<TValue>(Task<Result<TValue>> resultTask, Func<Error, Task<TValue>> value)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`value` Func&lt;Error, Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, TResult)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, TResult> success, TResult failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, TResult&gt;<br>

`failure` TResult<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, TResult> success, Func<TResult> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;TResult&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, TResult> success, Func<Task<TResult>> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;Error, TResult&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, TResult> success, Func<Error, TResult> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;Error, TResult&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TResult&gt;, Func&lt;Error, Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, TResult> success, Func<Error, Task<TResult>> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, TResult&gt;<br>

`failure` Func&lt;Error, Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, TResult)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, Task<TResult>> success, TResult failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` TResult<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, Task<TResult>> success, Func<TResult> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` Func&lt;TResult&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, Task<TResult>> success, Func<Task<TResult>> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` Func&lt;Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;Error, TResult&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, Task<TResult>> success, Func<Error, TResult> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` Func&lt;Error, TResult&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TValue, TResult&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;Error, Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value of a success, or the second argument on a
 failure.

```csharp
public static async Task<TResult> Match<TValue, TResult>(Task<Result<TValue>> resultTask, Func<TValue, Task<TResult>> success, Func<Error, Task<TResult>> failure)
```

#### Type Parameters

`TValue`<br>

`TResult`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`success` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`failure` Func&lt;Error, Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **GetValue&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, TValue)**

Returns the value of a success, or the default one on a failure.

```csharp
public static async Task<TValue> GetValue<TValue>(Task<Result<TValue>> resultTask, TValue defaultValue)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`defaultValue` TValue<br>

#### Returns

Task&lt;TValue&gt;<br>

### **GetValue&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue&gt;)**

Returns the value of a success, or the default one on a failure.

```csharp
public static async Task<TValue> GetValue<TValue>(Task<Result<TValue>> resultTask, Func<TValue> defaultValue)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`defaultValue` Func&lt;TValue&gt;<br>

#### Returns

Task&lt;TValue&gt;<br>

### **GetValue&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&lt;TValue&gt;&gt;)**

Returns the value of a success, or the default one on a failure.

```csharp
public static async Task<TValue> GetValue<TValue>(Task<Result<TValue>> resultTask, Func<Task<TValue>> defaultValue)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`defaultValue` Func&lt;Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;TValue&gt;<br>

### **GetValueOrThrow&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;)**

Returns the value of a success, otherwise throws a [ResultFailedException](/Monads/api/bogowaremonadsresultfailedexception/). Prefer `Match` or `GetValue`, which say what happens on a failure.

```csharp
public static async Task<TValue> GetValueOrThrow<TValue>(Task<Result<TValue>> resultTask)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;TValue&gt;<br>

### **GetErrorOrThrow&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;)**

Returns the error of a failure, otherwise throws a [ResultSuccessException](/Monads/api/bogowaremonadsresultsuccessexception/). Prefer `Match`, which says what happens on a success.

```csharp
public static async Task<Error> GetErrorOrThrow<TValue>(Task<Result<TValue>> resultTask)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

[Task&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Satisfy&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Boolean&gt;)**

Tells if it is a success and its value satisfies the predicate.

```csharp
public static async Task<bool> Satisfy<TValue>(Task<Result<TValue>> resultTask, Func<TValue, bool> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Satisfy&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Boolean&gt;&gt;)**

Tells if it is a success and its value satisfies the predicate.

```csharp
public static async Task<bool> Satisfy<TValue>(Task<Result<TValue>> resultTask, Func<TValue, Task<bool>> predicate)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **OnSuccess&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Action)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnSuccess<TValue>(Task<Result<TValue>> resultTask, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnSuccess&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnSuccess<TValue>(Task<Result<TValue>> resultTask, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnSuccess&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;ValueTask&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnSuccess<TValue>(Task<Result<TValue>> resultTask, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnSuccess&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Action&lt;TValue&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnSuccess<TValue>(Task<Result<TValue>> resultTask, Action<TValue> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` Action&lt;TValue&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnSuccess&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnSuccess<TValue>(Task<Result<TValue>> resultTask, Func<TValue, Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` Func&lt;TValue, Task&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnSuccess&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, ValueTask&gt;)**

Runs the action on a success, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnSuccess<TValue>(Task<Result<TValue>> resultTask, Func<TValue, ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` Func&lt;TValue, ValueTask&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Action)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnFailure<TValue>(Task<Result<TValue>> resultTask, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnFailure<TValue>(Task<Result<TValue>> resultTask, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;ValueTask&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnFailure<TValue>(Task<Result<TValue>> resultTask, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Action&lt;Error&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnFailure<TValue>(Task<Result<TValue>> resultTask, Action<Error> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Action&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error, Task&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnFailure<TValue>(Task<Result<TValue>> resultTask, Func<Error, Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Error, Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnFailure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error, ValueTask&gt;)**

Runs the action on a failure, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnFailure<TValue>(Task<Result<TValue>> resultTask, Func<Error, ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Error, ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Action)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnEither<TValue>(Task<Result<TValue>> resultTask, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnEither<TValue>(Task<Result<TValue>> resultTask, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;ValueTask&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnEither<TValue>(Task<Result<TValue>> resultTask, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Action&lt;Result&lt;TValue&gt;&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnEither<TValue>(Task<Result<TValue>> resultTask, Action<Result<TValue>> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` Action&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Result&lt;TValue&gt;, Task&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnEither<TValue>(Task<Result<TValue>> resultTask, Func<Result<TValue>, Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` Func&lt;Result&lt;TValue&gt;, Task&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **OnEither&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Result&lt;TValue&gt;, ValueTask&gt;)**

Runs the action in both cases, and returns the same [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/).

```csharp
public static async Task<Result<TValue>> OnEither<TValue>(Task<Result<TValue>> resultTask, Func<Result<TValue>, ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` Func&lt;Result&lt;TValue&gt;, ValueTask&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **ThrowIfFailure&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;)**

Throws a [ResultFailedException](/Monads/api/bogowaremonadsresultfailedexception/) on a failure. The exception of a [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/) is its inner exception.

```csharp
public static async Task ThrowIfFailure<TValue>(Task<Result<TValue>> resultTask)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

[Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task)<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, TNewValue)**

Replaces the value of a success; a failure keeps its error.

```csharp
public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(Task<Result<TValue>> resultTask, TNewValue value)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`value` TNewValue<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TNewValue&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;TNewValue&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&lt;TNewValue&gt;&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<Task<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;ValueTask&lt;TNewValue&gt;&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<ValueTask<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;ValueTask&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Action)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its
 error.

```csharp
public static async Task<Result<Unit>> Map<TValue>(Task<Result<TValue>> resultTask, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its
 error.

```csharp
public static async Task<Result<Unit>> Map<TValue>(Task<Result<TValue>> resultTask, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Task&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;ValueTask&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its
 error.

```csharp
public static async Task<Result<Unit>> Map<TValue>(Task<Result<TValue>> resultTask, Func<ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` [Func&lt;ValueTask&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, TNewValue&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<TValue, TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, TNewValue&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TNewValue&gt;&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<TValue, Task<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, ValueTask&lt;TNewValue&gt;&gt;)**

Maps the value of a success to a new one; a failure keeps its error.

```csharp
public static async Task<Result<TNewValue>> Map<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<TValue, ValueTask<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, ValueTask&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Action&lt;TValue&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its
 error.

```csharp
public static async Task<Result<Unit>> Map<TValue>(Task<Result<TValue>> resultTask, Action<TValue> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` Action&lt;TValue&gt;<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its
 error.

```csharp
public static async Task<Result<Unit>> Map<TValue>(Task<Result<TValue>> resultTask, Func<TValue, Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` Func&lt;TValue, Task&gt;<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, ValueTask&gt;)**

Runs the action on a success, and returns a success of [Unit](/Monads/api/bogowaremonadsunit/); a failure keeps its
 error.

```csharp
public static async Task<Result<Unit>> Map<TValue>(Task<Result<TValue>> resultTask, Func<TValue, ValueTask> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`action` Func&lt;TValue, ValueTask&gt;<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **MapToUnit&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;)**

Drops the value of a success, and keeps the error of a failure.

```csharp
public static async Task<Result<Unit>> MapToUnit<TValue>(Task<Result<TValue>> resultTask)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

#### Returns

[Task&lt;Result&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Bind&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Result&lt;TNewValue&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its
 error.

```csharp
public static async Task<Result<TNewValue>> Bind<TValue, TNewValue>(Task<Result<TValue>> resultTask, Result<TNewValue> next)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`next` Result&lt;TNewValue&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Result&lt;TNewValue&gt;&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its
 error.

```csharp
public static async Task<Result<TNewValue>> Bind<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<Result<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;Result&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&lt;Result&lt;TNewValue&gt;&gt;&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its
 error.

```csharp
public static async Task<Result<TNewValue>> Bind<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<Task<Result<TNewValue>>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;Task&lt;Result&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Result&lt;TNewValue&gt;&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its
 error.

```csharp
public static async Task<Result<TNewValue>> Bind<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<TValue, Result<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Result&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **Bind&lt;TValue, TNewValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Result&lt;TNewValue&gt;&gt;&gt;)**

Goes on with the operation that gives another [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/); a failure keeps its
 error.

```csharp
public static async Task<Result<TNewValue>> Bind<TValue, TNewValue>(Task<Result<TValue>> resultTask, Func<TValue, Task<Result<TNewValue>>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Task&lt;Result&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TNewValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Error)**

Changes the error of a failure; a success does not change.

```csharp
public static async Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> resultTask, Error error)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public static async Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> resultTask, Func<Error> map)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&lt;Error&gt;&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public static async Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> resultTask, Func<Task<Error>> map)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` [Func&lt;Task&lt;Error&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue, TError&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&lt;TError&gt;&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public static async Task<Result<TValue>> MapError<TValue, TError>(Task<Result<TValue>> resultTask, Func<Task<TError>> map) where TError : Error
```

#### Type Parameters

`TValue`<br>

`TError`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error, Error&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public static async Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> resultTask, Func<Error, Error> map)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` [Func&lt;Error, Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error, Task&lt;Error&gt;&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public static async Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> resultTask, Func<Error, Task<Error>> map)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` [Func&lt;Error, Task&lt;Error&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue, TError&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error, Task&lt;TError&gt;&gt;)**

Changes the error of a failure; a success does not change.

```csharp
public static async Task<Result<TValue>> MapError<TValue, TError>(Task<Result<TValue>> resultTask, Func<Error, Task<TError>> map) where TError : Error
```

#### Type Parameters

`TValue`<br>

`TError`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` Func&lt;Error, Task&lt;TError&gt;&gt;<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error&gt;)**

#### Caution

Use MapError: it is the new name of the Map that changes the error.

---

The name that `MapError` had in version 11. It stays as an error because without it the call would bind to
 the `Map` of the value, and a success would become a success that contains an error.

```csharp
public static Task<Result<TValue>> Map<TValue>(Task<Result<TValue>> resultTask, Func<Error> map)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` [Func&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&lt;Error&gt;&gt;)**

#### Caution

Use MapError: it is the new name of the Map that changes the error.

---

The name that `MapError` had in version 11.

```csharp
public static Task<Result<TValue>> Map<TValue>(Task<Result<TValue>> resultTask, Func<Task<Error>> map)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`resultTask` Task&lt;Result&lt;TValue&gt;&gt;<br>

`map` [Func&lt;Task&lt;Error&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>
