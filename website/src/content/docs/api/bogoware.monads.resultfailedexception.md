---
title: "ResultFailedException class API reference"
description: "API reference for the ResultFailedException class of Bogoware.Monads: Exception thrown when attempting to get the value of a Result<TValue> where…"
sidebar:
  label: "ResultFailedException"
  order: 99
---


Namespace: Bogoware.Monads

Exception thrown when attempting to get the value of a [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/)
 where [Result&lt;TValue&gt;.IsFailure](/Monads/api/bogowaremonadsresult-1/#isfailure) is `true`. The exception of a [RuntimeError](/Monads/api/bogowaremonadsruntimeerror/) is its
 inner exception.

```csharp
public class ResultFailedException : ResultInvalidOperationException, System.Runtime.Serialization.ISerializable
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception) → [SystemException](https://learn.microsoft.com/en-us/dotnet/api/system.systemexception) → [InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception) → [ResultInvalidOperationException](/Monads/api/bogowaremonadsresultinvalidoperationexception/) → [ResultFailedException](/Monads/api/bogowaremonadsresultfailedexception/)<br>
Implements [ISerializable](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.serialization.iserializable)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Properties

### **Error**

The error of the [Result&lt;TValue&gt;](/Monads/api/bogowaremonadsresult-1/) that failed.

```csharp
public Error Error { get; }
```

#### Property Value

[Error](/Monads/api/bogowaremonadserror/)<br>

### **TargetSite**

```csharp
public MethodBase? TargetSite { get; }
```

#### Property Value

[MethodBase](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.methodbase)<br>

### **Message**

```csharp
public virtual string Message { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

### **Data**

```csharp
public virtual IDictionary Data { get; }
```

#### Property Value

[IDictionary](https://learn.microsoft.com/en-us/dotnet/api/system.collections.idictionary)<br>

### **InnerException**

```csharp
public Exception? InnerException { get; }
```

#### Property Value

[Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception)<br>

### **HelpLink**

```csharp
public virtual string? HelpLink { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

### **Source**

```csharp
public virtual string? Source { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

### **HResult**

```csharp
public int HResult { get; set; }
```

#### Property Value

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

### **StackTrace**

```csharp
public virtual string? StackTrace { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Constructors

### **ResultFailedException(Error)**

```csharp
public ResultFailedException(Error error)
```

#### Parameters

`error` [Error](/Monads/api/bogowaremonadserror/)<br>

## Events

### **SerializeObjectState**

#### Caution

BinaryFormatter serialization is obsolete and should not be used. See https://aka.ms/binaryformatter for more information.

---

```csharp
protected event EventHandler<SafeSerializationEventArgs>? SerializeObjectState;
```
