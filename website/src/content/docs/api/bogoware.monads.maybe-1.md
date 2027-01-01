---
title: "Maybe<TValue> struct API reference"
description: "API reference for the Maybe<TValue> struct of Bogoware.Monads: A value that may be missing: a union of TValue and None."
sidebar:
  label: "Maybe<TValue>"
  order: 99
---


Namespace: Bogoware.Monads

A value that may be missing: a union of `TValue` and [None](/Monads/api/bogowaremonadsnone/).

```csharp
public readonly struct Maybe<TValue>
```

## Type Parameters

`TValue`<br>

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/en-us/dotnet/api/system.valuetype) → [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>
Implements [IMaybe](/Monads/api/bogowaremonadsimaybe/), IEquatable&lt;Maybe&lt;TValue&gt;&gt;, IUnionMembers&lt;TValue&gt;, IJsonConverterSource<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [IsReadOnlyAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.isreadonlyattribute), UnionAttribute, [JsonConverterAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.serialization.jsonconverterattribute)

**Remarks:**

A `Maybe<None>` is not supported: its two cases would be the same type.

## Fields

### **None**

Returns the singleton instance of [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/) representing the none state.

```csharp
public static Maybe<TValue> None;
```

## Properties

### **IsSome**

Is `true` if the maybe is some, otherwise `false`.

```csharp
public bool IsSome { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **IsNone**

Is `true` if the maybe is none, otherwise `false`.

```csharp
public bool IsNone { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

## Constructors

### **Maybe(TValue)**

Initializes a new instance of the [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public Maybe(TValue value)
```

#### Parameters

`value` TValue<br>

### **Maybe(Maybe&lt;TValue&gt;)**

Initializes a new instance of the [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public Maybe(Maybe<TValue> maybe)
```

#### Parameters

`maybe` [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

## Methods

### **GetValueOrThrow()**

Returns the value if the maybe is some, otherwise throws a [MaybeNoneException](/Monads/api/bogowaremonadsmaybenoneexception/).
 This method is unsafe: prefer `Match`, `Map`, `OnSome` or `GetValue`, which say what
 happens on a `None`.

```csharp
public TValue GetValueOrThrow()
```

#### Returns

TValue<br>

#### Exceptions

[MaybeNoneException](/Monads/api/bogowaremonadsmaybenoneexception/)<br>
The maybe is none.

### **Map&lt;TNewValue&gt;(Func&lt;TValue, TNewValue&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public Maybe<TNewValue> Map<TNewValue>(Func<TValue, TNewValue> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, TNewValue&gt;<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Map&lt;TNewValue&gt;(Func&lt;TValue, Task&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue>> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, Task&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TNewValue&gt;(Func&lt;TValue, ValueTask&lt;TNewValue&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue>> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, ValueTask&lt;TNewValue&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TNewValue&gt;(Func&lt;TValue, TNewValue?&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public Maybe<TNewValue> Map<TNewValue>(Func<TValue, TNewValue?> map) where TNewValue : struct
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, TNewValue?&gt;<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Map&lt;TNewValue&gt;(Func&lt;TValue, Task&lt;TNewValue?&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, Task<TNewValue?>> map) where TNewValue : struct
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, Task&lt;TNewValue?&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map&lt;TNewValue&gt;(Func&lt;TValue, ValueTask&lt;TNewValue?&gt;&gt;)**

Maps the value to a new one; `null` becomes `None`.

```csharp
public async Task<Maybe<TNewValue>> Map<TNewValue>(Func<TValue, ValueTask<TNewValue?>> map) where TNewValue : struct
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, ValueTask&lt;TNewValue?&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Map(Action&lt;TValue&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public Maybe<Unit> Map(Action<TValue> action)
```

#### Parameters

`action` Action&lt;TValue&gt;<br>

#### Returns

[Maybe&lt;Unit&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

### **Map(Func&lt;TValue, Task&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public async Task<Maybe<Unit>> Map(Func<TValue, Task> action)
```

#### Parameters

`action` Func&lt;TValue, Task&gt;<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Map(Func&lt;TValue, ValueTask&gt;)**

Runs the action on `Some`, and returns `Some(Unit)`; `None` stays `None`.

```csharp
public async Task<Maybe<Unit>> Map(Func<TValue, ValueTask> action)
```

#### Parameters

`action` Func&lt;TValue, ValueTask&gt;<br>

#### Returns

[Task&lt;Maybe&lt;Unit&gt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **Bind&lt;TNewValue&gt;(Func&lt;TValue, Maybe&lt;TNewValue&gt;&gt;)**

Goes on with the operation that gives another [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), if there is a value.

```csharp
public Maybe<TNewValue> Bind<TNewValue>(Func<TValue, Maybe<TNewValue>> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, Maybe&lt;TNewValue&gt;&gt;<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Bind&lt;TNewValue&gt;(Func&lt;TValue, Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;)**

Goes on with the operation that gives another [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/), if there is a value.

```csharp
public Task<Maybe<TNewValue>> Bind<TNewValue>(Func<TValue, Task<Maybe<TNewValue>>> map)
```

#### Type Parameters

`TNewValue`<br>

#### Parameters

`map` Func&lt;TValue, Task&lt;Maybe&lt;TNewValue&gt;&gt;&gt;<br>

#### Returns

Task&lt;Maybe&lt;TNewValue&gt;&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, TResult&gt;, TResult)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public TResult Match<TResult>(Func<TValue, TResult> value, TResult none)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`value` Func&lt;TValue, TResult&gt;<br>

`none` TResult<br>

#### Returns

TResult<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, TResult&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public TResult Match<TResult>(Func<TValue, TResult> value, Func<TResult> none)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`value` Func&lt;TValue, TResult&gt;<br>

`none` Func&lt;TResult&gt;<br>

#### Returns

TResult<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, TResult&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, TResult> value, Func<Task<TResult>> none)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`value` Func&lt;TValue, TResult&gt;<br>

`none` Func&lt;Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, Task&lt;TResult&gt;&gt;, TResult)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> value, TResult none)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`value` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`none` TResult<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;TResult&gt;)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> value, Func<TResult> none)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`value` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`none` Func&lt;TResult&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **Match&lt;TResult&gt;(Func&lt;TValue, Task&lt;TResult&gt;&gt;, Func&lt;Task&lt;TResult&gt;&gt;)**

Gives the result of the first function on the value, or the second argument if there is none.

```csharp
public Task<TResult> Match<TResult>(Func<TValue, Task<TResult>> value, Func<Task<TResult>> none)
```

#### Type Parameters

`TResult`<br>

#### Parameters

`value` Func&lt;TValue, Task&lt;TResult&gt;&gt;<br>

`none` Func&lt;Task&lt;TResult&gt;&gt;<br>

#### Returns

Task&lt;TResult&gt;<br>

### **OnSome(Action&lt;TValue&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public Maybe<TValue> OnSome(Action<TValue> action)
```

#### Parameters

`action` Action&lt;TValue&gt;<br>

#### Returns

[Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

### **OnSome(Func&lt;TValue, Task&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public async Task<Maybe<TValue>> OnSome(Func<TValue, Task> action)
```

#### Parameters

`action` Func&lt;TValue, Task&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnSome(Func&lt;TValue, ValueTask&gt;)**

Runs the action if there is a value, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public async Task<Maybe<TValue>> OnSome(Func<TValue, ValueTask> action)
```

#### Parameters

`action` Func&lt;TValue, ValueTask&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither(Action&lt;Maybe&lt;TValue&gt;&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public Maybe<TValue> OnEither(Action<Maybe<TValue>> action)
```

#### Parameters

`action` Action&lt;Maybe&lt;TValue&gt;&gt;<br>

#### Returns

[Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

### **OnEither(Func&lt;Maybe&lt;TValue&gt;, Task&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public async Task<Maybe<TValue>> OnEither(Func<Maybe<TValue>, Task> action)
```

#### Parameters

`action` Func&lt;Maybe&lt;TValue&gt;, Task&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **OnEither(Func&lt;Maybe&lt;TValue&gt;, ValueTask&gt;)**

Runs the action in both cases, and returns the same [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public async Task<Maybe<TValue>> OnEither(Func<Maybe<TValue>, ValueTask> action)
```

#### Parameters

`action` Func&lt;Maybe&lt;TValue&gt;, ValueTask&gt;<br>

#### Returns

Task&lt;Maybe&lt;TValue&gt;&gt;<br>

### **GetValue(TValue)**

Returns the value, or the default one if there is none.

```csharp
public TValue GetValue(TValue defaultValue)
```

#### Parameters

`defaultValue` TValue<br>

#### Returns

TValue<br>

### **GetValue(Func&lt;TValue&gt;)**

Returns the value, or the default one if there is none.

```csharp
public TValue GetValue(Func<TValue> defaultValue)
```

#### Parameters

`defaultValue` Func&lt;TValue&gt;<br>

#### Returns

TValue<br>

### **GetValue(Func&lt;Task&lt;TValue&gt;&gt;)**

Returns the value, or the default one if there is none.

```csharp
public async Task<TValue> GetValue(Func<Task<TValue>> defaultValue)
```

#### Parameters

`defaultValue` Func&lt;Task&lt;TValue&gt;&gt;<br>

#### Returns

Task&lt;TValue&gt;<br>

### **Satisfy(Func&lt;TValue, Boolean&gt;)**

Tells if there is a value and it satisfies the predicate.

```csharp
public bool Satisfy(Func<TValue, bool> predicate)
```

#### Parameters

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **Satisfy(Func&lt;TValue, Task&lt;Boolean&gt;&gt;)**

Tells if there is a value and it satisfies the predicate.

```csharp
public Task<bool> Satisfy(Func<TValue, Task<bool>> predicate)
```

#### Parameters

`predicate` Func&lt;TValue, Task&lt;Boolean&gt;&gt;<br>

#### Returns

[Task&lt;Boolean&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1)<br>

### **OfType&lt;TNewValue&gt;()**

Returns the value as a `TNewValue` if it is one, be it a derived type, a base type
 or an interface of the value, otherwise `None`.

```csharp
public Maybe<TNewValue> OfType<TNewValue>()
```

#### Type Parameters

`TNewValue`<br>

#### Returns

Maybe&lt;TNewValue&gt;<br>

### **Equals(Object)**

```csharp
public override bool Equals(object? obj)
```

#### Parameters

`obj` [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **Equals(Maybe&lt;TValue&gt;)**

```csharp
public new bool Equals(Maybe<TValue> other)
```

#### Parameters

`other` [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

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

### **operator ==(Maybe&lt;TValue&gt;, Maybe&lt;TValue&gt;)**

```csharp
public static bool operator ==(Maybe<TValue> left, Maybe<TValue> right)
```

#### Parameters

`left` [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

`right` [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **operator !=(Maybe&lt;TValue&gt;, Maybe&lt;TValue&gt;)**

```csharp
public static bool operator !=(Maybe<TValue> left, Maybe<TValue> right)
```

#### Parameters

`left` [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

`right` [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **implicit operator Maybe&lt;TValue&gt;(TValue)**

Turns a value into a `Some`, and `null` into a `None`.

```csharp
public static implicit operator Maybe<TValue>(TValue value)
```

#### Parameters

`value` TValue<br>

#### Returns

[Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>

### **implicit operator Maybe&lt;TValue&gt;(None)**

Turns [None](/Monads/api/bogowaremonadsnone/) into the `None` of this type.

```csharp
public static implicit operator Maybe<TValue>(None none)
```

#### Parameters

`none` [None](/Monads/api/bogowaremonadsnone/)<br>

#### Returns

[Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/)<br>
