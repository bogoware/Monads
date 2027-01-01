---
title: "MaybeMapAsyncExtensions class API reference"
description: "API reference for the MaybeMapAsyncExtensions class of Bogoware.Monads: The Map of a Task that returns a Maybe<TValue>, with the overloads of Maybe<TValue>…"
sidebar:
  label: "MaybeMapAsyncExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The `Map` of a [Task](https://docs.microsoft.com/en-us/dotnet/api/system.threading.tasks.task) that returns a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), with the overloads of
 [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/) and [MaybeMapExtensions](/Monads/api/bogowaremonadsmaybemapextensions/).

```csharp
public static class MaybeMapAsyncExtensions
```

Inheritance [Object](https://docs.microsoft.com/en-us/dotnet/api/system.object) → [MaybeMapAsyncExtensions](/Monads/api/bogowaremonadsmaybemapasyncextensions/)<br>
Attributes [ExtensionAttribute](https://docs.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TNewValue&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TNewValue&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, TNewValue&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, TNewValue> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, TNewValue&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<Task<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Nullable&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<Nullable<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;Nullable&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Nullable&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Nullable<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Nullable&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&lt;Nullable&lt;TNewValue&gt;&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<Task<Nullable<TNewValue>>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;Task&lt;Nullable&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&lt;Nullable&lt;TNewValue&gt;&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task<Nullable<TNewValue>>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`map` Func&lt;TValue, Task&lt;Nullable&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Action)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Action action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Action](https://docs.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Action&lt;TValue&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Action<TValue> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Action&lt;TValue&gt;<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;Task&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` [Func&lt;Task&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map&lt;TValue&gt;(Task&lt;Maybe&lt;TValue&gt;&gt;, Func&lt;TValue, Task&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static Task<Maybe<Unit>> Map<TValue>(Task<Maybe<TValue>> maybeTask, Func<TValue, Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybeTask` Task&lt;Maybe&lt;TValue&gt;&gt;<br>

`action` Func&lt;TValue, Task&gt;<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>
