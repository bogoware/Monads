---
title: "MaybeNoneException class API reference"
description: "API reference for the MaybeNoneException class of Bogoware.Monads: Thrown when attempting to get the value of a Maybe<TValue> that is None."
sidebar:
  label: "MaybeNoneException"
  order: 99
---


Namespace: Bogoware.Monads

Thrown when attempting to get the value of a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/) that is `None`.

```csharp
public class MaybeNoneException : System.ArgumentNullException, System.Runtime.Serialization.ISerializable
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception) → [SystemException](https://learn.microsoft.com/en-us/dotnet/api/system.systemexception) → [ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception) → [ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception) → [MaybeNoneException](/Monads/api/bogowaremonadsmaybenoneexception/)<br>
Implements [ISerializable](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.serialization.iserializable)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Properties

### **Message**

```csharp
public override string Message { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

### **ParamName**

```csharp
public virtual string? ParamName { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

### **TargetSite**

```csharp
public MethodBase? TargetSite { get; }
```

#### Property Value

[MethodBase](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.methodbase)<br>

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

### **MaybeNoneException()**

```csharp
public MaybeNoneException()
```

### **MaybeNoneException(Exception)**

```csharp
public MaybeNoneException(Exception inner)
```

#### Parameters

`inner` [Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception)<br>

## Events

### **SerializeObjectState**

#### Caution

BinaryFormatter serialization is obsolete and should not be used. See https://aka.ms/binaryformatter for more information.

---

```csharp
protected event EventHandler<SafeSerializationEventArgs>? SerializeObjectState;
```
