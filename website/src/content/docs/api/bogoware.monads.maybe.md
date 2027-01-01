---
title: "Maybe class API reference"
description: "API reference for the Maybe class of Bogoware.Monads: Creates a Maybe<TValue>."
sidebar:
  label: "Maybe"
  order: 99
---


Namespace: Bogoware.Monads

Creates a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static class Maybe
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Maybe](/Monads/api/bogowaremonadsmaybe/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Methods

### **From&lt;T&gt;(T)**

Gives the value, or a `None` if it is `null`.

```csharp
public static Maybe<T> From<T>(T value)
```

#### Type Parameters

`T`<br>

#### Parameters

`value` T<br>

#### Returns

Maybe&lt;T&gt;<br>

### **From&lt;T&gt;(T?)**

Lifts a nullable value type: `null` becomes `None`.

```csharp
public static Maybe<T> From<T>(T? value) where T : struct
```

#### Type Parameters

`T`<br>

#### Parameters

`value` T?<br>

#### Returns

Maybe&lt;T&gt;<br>

### **From&lt;T&gt;(Maybe&lt;T&gt;)**

Gives the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static Maybe<T> From<T>(Maybe<T> maybe)
```

#### Type Parameters

`T`<br>

#### Parameters

`maybe` Maybe&lt;T&gt;<br>

#### Returns

Maybe&lt;T&gt;<br>

### **Some&lt;T&gt;(T)**

Creates a `Some`. A `null` becomes `None`, as everywhere in the library.

```csharp
public static Maybe<T> Some<T>(T value)
```

#### Type Parameters

`T`<br>

#### Parameters

`value` T<br>

#### Returns

Maybe&lt;T&gt;<br>

### **Some&lt;T&gt;(T?)**

Gives the value, or a `None` if it is `null`.

```csharp
public static Maybe<T> Some<T>(T? value) where T : struct
```

#### Type Parameters

`T`<br>

#### Parameters

`value` T?<br>

#### Returns

Maybe&lt;T&gt;<br>

### **Some&lt;T&gt;(Maybe&lt;T&gt;)**

Gives the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), which has to have a value: a `None` throws a [MaybeNoneException](/Monads/api/bogowaremonadsmaybenoneexception/).

```csharp
public static Maybe<T> Some<T>(Maybe<T> maybe)
```

#### Type Parameters

`T`<br>

#### Parameters

`maybe` Maybe&lt;T&gt;<br>

#### Returns

Maybe&lt;T&gt;<br>

### **None&lt;T&gt;()**

Gives a `None`.

```csharp
public static Maybe<T> None<T>()
```

#### Type Parameters

`T`<br>

#### Returns

Maybe&lt;T&gt;<br>

### **None()**

Gives a `None` of [Unit](/Monads/api/bogowaremonadsunit/).

```csharp
public static Maybe<Unit> None()
```

#### Returns

[Maybe&lt;Unit&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>
