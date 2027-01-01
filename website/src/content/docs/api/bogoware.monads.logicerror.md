---
title: "LogicError class API reference"
description: "API reference for the LogicError class of Bogoware.Monads: Represents a logic error, that is an error that is caused by a logical flaw in the application. A…"
sidebar:
  label: "LogicError"
  order: 99
---


Namespace: Bogoware.Monads

Represents a logic error, that is an error that is caused by a
 logical flaw in the application.
 A logic error is not caused by an external factor,
 such as a network error or a file system error.
 Logic errors are usually caused by invalid input or invalid state and should be
 treated programmatically.
 
 This class can be further inherited to model specific domain error needs.
 Two errors are equal if they have the same type and the same message: a derived class with
 other data has to override [LogicError.Equals(LogicError)](/Monads/api/bogowaremonadslogicerror/#equalslogicerror) to compare that too.

```csharp
public class LogicError : Error, System.IEquatable`1[[Bogoware.Monads.LogicError, Bogoware.Monads, Version=11.0.0.0, Culture=neutral, PublicKeyToken=null]]
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Error](/Monads/api/bogowaremonadserror/) → [LogicError](/Monads/api/bogowaremonadslogicerror/)<br>
Implements [IEquatable&lt;LogicError&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Properties

### **Message**

What went wrong, in words.

```csharp
public override string Message { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Constructors

### **LogicError(String)**

Creates an error with its message.

```csharp
public LogicError(string message)
```

#### Parameters

`message` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Methods

### **Equals(LogicError)**

Tells if the other error has the same type and the same message. Override it if yours has other data.

```csharp
public virtual bool Equals(LogicError? other)
```

#### Parameters

`other` [LogicError](/Monads/api/bogowaremonadslogicerror/)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **Equals(Object)**

```csharp
public override bool Equals(object? obj)
```

#### Parameters

`obj` [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **GetHashCode()**

```csharp
public override int GetHashCode()
```

#### Returns

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

### **Deconstruct(out String)**

Gives the message.

```csharp
public void Deconstruct(out string message)
```

#### Parameters

`out` `message` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

### **ToString()**

```csharp
public override string ToString()
```

#### Returns

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Operators

### **operator ==(LogicError, LogicError)**

```csharp
public static bool operator ==(LogicError? left, LogicError? right)
```

#### Parameters

`left` [LogicError](/Monads/api/bogowaremonadslogicerror/)?<br>

`right` [LogicError](/Monads/api/bogowaremonadslogicerror/)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **operator !=(LogicError, LogicError)**

```csharp
public static bool operator !=(LogicError? left, LogicError? right)
```

#### Parameters

`left` [LogicError](/Monads/api/bogowaremonadslogicerror/)?<br>

`right` [LogicError](/Monads/api/bogowaremonadslogicerror/)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **implicit operator LogicError(String)**

Turns a text into an error with that message.

```csharp
public static implicit operator LogicError(string message)
```

#### Parameters

`message` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

#### Returns

[LogicError](/Monads/api/bogowaremonadslogicerror/)<br>
