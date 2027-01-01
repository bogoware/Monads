---
title: "RuntimeError class API reference"
description: "API reference for the RuntimeError class of Bogoware.Monads: Runtime errors are errors that depends on external factors and are to be considered as…"
sidebar:
  label: "RuntimeError"
  order: 99
---


Namespace: Bogoware.Monads

Runtime errors are errors that depends on external factors
 and are to be considered as exceptional.
 For example: network errors, file system errors, etc.

```csharp
public sealed class RuntimeError : Error
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Error](/Monads/api/bogowaremonadserror/) → [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Properties

### **Exception**

The exception that was thrown.

```csharp
public Exception Exception { get; }
```

#### Property Value

[Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception)<br>

### **Message**

The message of the exception.

```csharp
public override string Message { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Constructors

### **RuntimeError(Exception)**

Creates an error that holds the exception.

```csharp
public RuntimeError(Exception exception)
```

#### Parameters

`exception` [Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception)<br>
