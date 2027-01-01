---
title: "MaybeMapExtensions class API reference"
description: "API reference for the MaybeMapExtensions class of Bogoware.Monads: The Map of a Maybe<TValue> that does not use its value. Each function that returns a value…"
sidebar:
  label: "MaybeMapExtensions"
  order: 99
---


Namespace: Bogoware.Monads

The `Map` of a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/) that does not use its value. Each function that returns a value has a
 second overload for the nullable value types, so that an `int?` gives a `Maybe<int>`.

```csharp
public static class MaybeMapExtensions
```

Inheritance [Object](https://docs.microsoft.com/en-us/dotnet/api/system.object) → [MaybeMapExtensions](/Monads/api/bogowaremonadsmaybemapextensions/)<br>
Attributes [ExtensionAttribute](https://docs.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, TNewValue)**

Maps the value to a new one; `null` becomes `None`.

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
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Maybe<TValue> maybe, Func<Task<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Nullable&lt;TNewValue&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Maybe<TNewValue> Map<TValue, TNewValue>(Maybe<TValue> maybe, Nullable<TNewValue> value)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`value` Nullable&lt;TNewValue&gt;<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Nullable&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Maybe<TNewValue> Map<TValue, TNewValue>(Maybe<TValue> maybe, Func<Nullable<TNewValue>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;Nullable&lt;TNewValue&gt;&gt;<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Map&lt;TValue, TNewValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&lt;Nullable&lt;TNewValue&gt;&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public static Task<Maybe<TNewValue>> Map<TValue, TNewValue>(Maybe<TValue> maybe, Func<Task<Nullable<TNewValue>>> map)
```

#### Type Parameters

`TValue`<br>

`TNewValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`map` Func&lt;Task&lt;Nullable&lt;TNewValue&gt;&gt;&gt;<br>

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

`action` [Action](https://docs.microsoft.com/en-us/dotnet/api/system.action)<br>

#### Returns

[Maybe&lt;Unit&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

### **Map&lt;TValue&gt;(Maybe&lt;TValue&gt;, Func&lt;Task&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public static Task<Maybe<Unit>> Map<TValue>(Maybe<TValue> maybe, Func<Task> action)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`maybe` Maybe&lt;TValue&gt;<br>

`action` [Func&lt;Task&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.func-1)<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://docs.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>
