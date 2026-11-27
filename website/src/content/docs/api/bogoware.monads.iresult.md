---
title: "IResult interface API reference"
description: "API reference for the IResult interface of Bogoware.Monads. Members, signatures and parameters."
slug: "api/bogoware.monads.iresult"
sidebar:
  label: "IResult"
  order: 99
---


Namespace: Bogoware.Monads

```csharp
public interface IResult
```

Attributes [NullableContextAttribute](https://docs.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute)

## Properties

### **IsSuccess**

```csharp
public abstract bool IsSuccess { get; }
```

#### Property Value

[Boolean](https://docs.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **IsFailure**

```csharp
public abstract bool IsFailure { get; }
```

#### Property Value

[Boolean](https://docs.microsoft.com/en-us/dotnet/api/system.boolean)<br>

## Methods

### **GetErrorOrThrow()**

```csharp
Error GetErrorOrThrow()
```

#### Returns

[Error](/Monads/api/bogoware.monads.error/)<br>
