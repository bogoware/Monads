---
title: "Unit class API reference"
description: "API reference for the Unit class of Bogoware.Monads: The Unit type is used to represent the absence of a specific value."
sidebar:
  label: "Unit"
  order: 99
---


Namespace: Bogoware.Monads

The Unit type is used to represent the absence of a specific value

```csharp
public sealed class Unit : System.IEquatable`1[[Bogoware.Monads.Unit, Bogoware.Monads, Version=11.0.0.0, Culture=neutral, PublicKeyToken=null]]
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Unit](/Monads/api/bogowaremonadsunit/)<br>
Implements [IEquatable&lt;Unit&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Fields

### **Instance**

The only value of this type.

```csharp
public static Unit Instance;
```

## Methods

### **Equals(Object)**

```csharp
public override bool Equals(object? obj)
```

#### Parameters

`obj` [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **Equals(Unit)**

```csharp
public bool Equals(Unit? other)
```

#### Parameters

`other` [Unit](/Monads/api/bogowaremonadsunit/)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **GetHashCode()**

```csharp
public override int GetHashCode()
```

#### Returns

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

### **ToString()**

```csharp
public override string ToString()
```

#### Returns

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Operators

### **operator ==(Unit, Unit)**

```csharp
public static bool operator ==(Unit? left, Unit? right)
```

#### Parameters

`left` [Unit](/Monads/api/bogowaremonadsunit/)?<br>

`right` [Unit](/Monads/api/bogowaremonadsunit/)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **operator !=(Unit, Unit)**

```csharp
public static bool operator !=(Unit? left, Unit? right)
```

#### Parameters

`left` [Unit](/Monads/api/bogowaremonadsunit/)?<br>

`right` [Unit](/Monads/api/bogowaremonadsunit/)?<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
