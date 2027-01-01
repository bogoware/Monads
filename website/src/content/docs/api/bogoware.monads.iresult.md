---
title: "IResult interface API reference"
description: "API reference for the IResult interface of Bogoware.Monads: Any Result<TValue>, whatever the type of its value."
sidebar:
  label: "IResult"
  order: 99
---


Namespace: Bogoware.Monads

Any [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/), whatever the type of its value.

```csharp
public interface IResult
```

Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute)

## Properties

### **IsSuccess**

Tells if it is a success.

```csharp
bool IsSuccess { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **IsFailure**

Tells if it is a failure.

```csharp
bool IsFailure { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

## Methods

### **GetErrorOrThrow()**

Returns the error of a failure, otherwise throws a [ResultSuccessException](/Monads/api/bogowaremonadsresultsuccessexception/).

```csharp
Error GetErrorOrThrow()
```

#### Returns

[Error](/Monads/api/bogowaremonadserror/)<br>
