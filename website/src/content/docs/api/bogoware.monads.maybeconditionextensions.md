---
title: "MaybeConditionExtensions class API reference"
description: "API reference for the MaybeConditionExtensions class of Bogoware.Monads: Operations that lift an ordinary value, or the first one of a sequence, to a…"
sidebar:
  label: "MaybeConditionExtensions"
  order: 99
---


Namespace: Bogoware.Monads

Operations that lift an ordinary value, or the first one of a sequence, to a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/).

```csharp
public static class MaybeConditionExtensions
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [MaybeConditionExtensions](/Monads/api/bogowaremonadsmaybeconditionextensions/)<br>
Attributes [ExtensionAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.extensionattribute)

## Methods

### **SomeIf&lt;TValue&gt;(TValue, Func&lt;TValue, Boolean&gt;)**

Returns `Some` if the value is not `null` and satisfies the predicate, otherwise `None`.

```csharp
public static Maybe<TValue> SomeIf<TValue>(TValue value, Func<TValue, bool> predicate) where TValue : class
```

#### Type Parameters

`TValue`<br>

#### Parameters

`value` TValue<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **SomeUnless&lt;TValue&gt;(TValue, Func&lt;TValue, Boolean&gt;)**

Returns `Some` if the value is not `null` and does not satisfy the predicate, otherwise `None`.

```csharp
public static Maybe<TValue> SomeUnless<TValue>(TValue value, Func<TValue, bool> predicate) where TValue : class
```

#### Type Parameters

`TValue`<br>

#### Parameters

`value` TValue<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **SomeIf&lt;TValue&gt;(TValue?, Func&lt;TValue, Boolean&gt;)**

Returns `Some` if the value is not `null` and satisfies the predicate, otherwise `None`.

```csharp
public static Maybe<TValue> SomeIf<TValue>(TValue? value, Func<TValue, bool> predicate) where TValue : struct
```

#### Type Parameters

`TValue`<br>

#### Parameters

`value` TValue?<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **SomeUnless&lt;TValue&gt;(TValue?, Func&lt;TValue, Boolean&gt;)**

Returns `Some` if the value is not `null` and does not satisfy the predicate, otherwise `None`.

```csharp
public static Maybe<TValue> SomeUnless<TValue>(TValue? value, Func<TValue, bool> predicate) where TValue : struct
```

#### Type Parameters

`TValue`<br>

#### Parameters

`value` TValue?<br>

`predicate` Func&lt;TValue, Boolean&gt;<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **FirstOrNone&lt;TValue&gt;(IEnumerable&lt;TValue&gt;)**

Returns the first value of the sequence, `None` if the sequence is `null` or empty or starts with
 `null`. The sequence is read once and no further than its first value.

```csharp
public static Maybe<TValue> FirstOrNone<TValue>(IEnumerable<TValue>? values)
```

#### Type Parameters

`TValue`<br>

#### Parameters

`values` IEnumerable&lt;TValue&gt;?<br>

#### Returns

Maybe&lt;TValue&gt;<br>

### **FirstOrNone&lt;TValue&gt;(IEnumerable&lt;TValue?&gt;)**

Returns the first value of the sequence, `None` if the sequence is `null` or empty or starts with
 `null`. The sequence is read once and no further than its first value.

```csharp
public static Maybe<TValue> FirstOrNone<TValue>(IEnumerable<TValue?>? values) where TValue : struct
```

#### Type Parameters

`TValue`<br>

#### Parameters

`values` IEnumerable&lt;TValue?&gt;?<br>

#### Returns

Maybe&lt;TValue&gt;<br>
