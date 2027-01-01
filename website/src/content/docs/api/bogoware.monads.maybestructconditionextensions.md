---
title: "MaybeStructConditionExtensions class API reference"
description: "API reference for the MaybeStructConditionExtensions class of Bogoware.Monads: Conditions on a value type that is not nullable. They cannot be in…"
sidebar:
  label: "MaybeStructConditionExtensions"
  order: 99
---


Namespace: Bogoware.Monads

Conditions on a value type that is not nullable. They cannot be in [MaybeConditionExtensions](/Monads/api/bogowaremonadsmaybeconditionextensions/),
 where their signature would differ from that of the reference types by the constraint alone.

```csharp
public static class MaybeStructConditionExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [MaybeStructConditionExtensions](/Monads/api/bogowaremonadsmaybestructconditionextensions/)<br>
Attributes [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **SomeIf&lt;TValue&gt;(TValue, Func&lt;TValue, Boolean&gt;)**

Returns `Some` if the value satisfies the predicate, otherwise `None`.

```csharp
public static Maybe<TValue> SomeIf<TValue>(TValue value, Func<TValue, bool> predicate) where TValue : struct
```

#### Type Parameters

`TValue`<br>

#### Parameters

`value` TValue<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **SomeUnless&lt;TValue&gt;(TValue, Func&lt;TValue, Boolean&gt;)**

Returns `Some` if the value does not satisfy the predicate, otherwise `None`.

```csharp
public static Maybe<TValue> SomeUnless<TValue>(TValue value, Func<TValue, bool> predicate) where TValue : struct
```

#### Type Parameters

`TValue`<br>

#### Parameters

`value` TValue<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

Maybe&lt;TValue&gt;<br>
