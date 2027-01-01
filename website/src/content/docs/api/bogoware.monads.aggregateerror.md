---
title: "AggregateError class API reference"
description: "API reference for the AggregateError class of Bogoware.Monads: An error that aggregates multiple errors."
sidebar:
  label: "AggregateError"
  order: 99
---


Namespace: Bogoware.Monads

An error that aggregates multiple errors.

```csharp
public sealed class AggregateError : Error
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Error](/Monads/api/bogowaremonadserror/) → [AggregateError](/Monads/api/bogowaremonadsaggregateerror/)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [CollectionBuilderAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.collectionbuilderattribute)

## Properties

### **Errors**

The errors that were aggregated.

```csharp
public ReadOnlyCollection<Error> Errors { get; }
```

#### Property Value

[ReadOnlyCollection&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.readonlycollection-1)<br>

### **Message**

The error message.

```csharp
public override string Message { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Constructors

### **AggregateError(String, IEnumerable&lt;Error&gt;)**

Aggregates the errors under a message.

```csharp
public AggregateError(string message, IEnumerable<Error> errors)
```

#### Parameters

`message` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

`errors` [IEnumerable&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

### **AggregateError(IEnumerable&lt;Error&gt;)**

Aggregates the errors under a default message.

```csharp
public AggregateError(IEnumerable<Error> errors)
```

#### Parameters

`errors` [IEnumerable&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

## Methods

### **Create(ReadOnlySpan&lt;Error&gt;)**

Aggregates the errors under a default message. A collection expression calls it.

```csharp
public static AggregateError Create(ReadOnlySpan<Error> errors)
```

#### Parameters

`errors` [ReadOnlySpan&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.readonlyspan-1)<br>

#### Returns

[AggregateError](/Monads/api/bogowaremonadsaggregateerror/)<br>

### **Create(String, ReadOnlySpan&lt;Error&gt;)**

Aggregates the errors under a message. A collection expression that starts with `with(message)` calls it.

```csharp
public static AggregateError Create(string message, ReadOnlySpan<Error> errors)
```

#### Parameters

`message` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

`errors` [ReadOnlySpan&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.readonlyspan-1)<br>

#### Returns

[AggregateError](/Monads/api/bogowaremonadsaggregateerror/)<br>

### **GetEnumerator()**

Enumerates the errors.

```csharp
public IEnumerator<Error> GetEnumerator()
```

#### Returns

[IEnumerator&lt;Error&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerator-1)<br>
