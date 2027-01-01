---
title: "ResultMapErrorAsyncExtensions class API reference"
description: "API reference for the ResultMapErrorAsyncExtensions class of Bogoware.Monads."
sidebar:
  label: "ResultMapErrorAsyncExtensions"
  order: 99
---


Namespace: Bogoware.Monads

```csharp
public static class ResultMapErrorAsyncExtensions
```

Inheritance [Object](https://docs.microsoft.com/en-us/dotnet/api/system.object) → [ResultMapErrorAsyncExtensions](/Monads/api/bogowaremonadsresultmaperrorasyncextensions/)<br>
Attributes [NullableContextAttribute](https://docs.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://docs.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [ExtensionAttribute](https://docs.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Error)**

```csharp
public static Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> result, Error newError)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Task&lt;Result&lt;TValue&gt;&gt;<br>

`newError` [Error](/Monads/api/bogowaremonadserror/)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error&gt;)**

```csharp
public static Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> result, Func<Error> functor)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Task&lt;Result&lt;TValue&gt;&gt;<br>

`functor` [Func&lt;Error&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&lt;Error&gt;&gt;)**

```csharp
public static Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> result, Func<Task<Error>> functor)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Task&lt;Result&lt;TValue&gt;&gt;<br>

`functor` [Func&lt;Task&lt;Error&gt;&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error, Error&gt;)**

```csharp
public static Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> result, Func<Error, Error> functor)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Task&lt;Result&lt;TValue&gt;&gt;<br>

`functor` [Func&lt;Error, Error&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **MapError&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error, Task&lt;Error&gt;&gt;)**

```csharp
public static Task<Result<TValue>> MapError<TValue>(Task<Result<TValue>> result, Func<Error, Task<Error>> functor)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Task&lt;Result&lt;TValue&gt;&gt;<br>

`functor` [Func&lt;Error, Task&lt;Error&gt;&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.func-2)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Error&gt;)**

#### Caution

Use MapError: it is the new name of the Map that changes the error.

---

The name that `MapError` had in version 11. It stays as an error because without it the call would bind to
 the `Map` of the value, and a success would become a success that contains an error.

```csharp
public static Task<Result<TValue>> Map<TValue>(Task<Result<TValue>> result, Func<Error> functor)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Task&lt;Result&lt;TValue&gt;&gt;<br>

`functor` [Func&lt;Error&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Task&lt;Result&lt;TValue&gt;&gt;, Func&lt;Task&lt;Error&gt;&gt;)**

#### Caution

Use MapError: it is the new name of the Map that changes the error.

---

```csharp
public static Task<Result<TValue>> Map<TValue>(Task<Result<TValue>> result, Func<Task<Error>> functor)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`result` Task&lt;Result&lt;TValue&gt;&gt;<br>

`functor` [Func&lt;Task&lt;Error&gt;&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

Task&lt;Result&lt;TValue&gt;&gt;<br>
