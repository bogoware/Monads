---
title: "Error class API reference"
description: "API reference for the Error class of Bogoware.Monads: The error of a failed Result<TValue>. It is always a LogicError, a RuntimeError or an AggregateError, so…"
sidebar:
  label: "Error"
  order: 99
---


Namespace: Bogoware.Monads

The error of a failed [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/). It is always a [LogicError](/Monads/api/bogowaremonadslogicerror/), a
 [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/) or an [AggregateError](/Monads/api/bogowaremonadsaggregateerror/), so a `switch` that handles the three is complete.
 The errors of an application extend [LogicError](/Monads/api/bogowaremonadslogicerror/).

```csharp
public abstract class Error
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Error](/Monads/api/bogowaremonadserror/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), IsClosedTypeAttribute

## Properties

### **Message**

The error message.

```csharp
public abstract string Message { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Constructors

### **Error()**

```csharp
protected Error()
```
