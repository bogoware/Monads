---
title: "MaybeNoneError class API reference"
description: "API reference for the MaybeNoneError class of Bogoware.Monads: The error of a None that became a Result<TValue> without an error of its own."
sidebar:
  label: "MaybeNoneError"
  order: 99
---


Namespace: Bogoware.Monads

The error of a `None` that became a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) without an error of its own.

```csharp
public class MaybeNoneError : LogicError, System.IEquatable`1[[Bogoware.Monads.LogicError, Bogoware.Monads, Version=11.0.0.0, Culture=neutral, PublicKeyToken=null]]
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Error](/Monads/api/bogowaremonadserror/) → [LogicError](/Monads/api/bogowaremonadslogicerror/) → [MaybeNoneError](/Monads/api/bogowaremonadsmaybenoneerror/)<br>
Implements [IEquatable&lt;LogicError&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Fields

### **Default**

The error with the default message.

```csharp
public static MaybeNoneError Default;
```

## Properties

### **Message**

What went wrong, in words.

```csharp
public override string Message { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Constructors

### **MaybeNoneError(String)**

The error of a `None` that became a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) without an error of its own.

```csharp
public MaybeNoneError(string message)
```

#### Parameters

`message` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>
