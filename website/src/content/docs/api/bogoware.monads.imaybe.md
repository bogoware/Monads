---
title: "IMaybe interface API reference"
description: "API reference for the IMaybe interface of Bogoware.Monads: What a Maybe<TValue> says without its type of value."
sidebar:
  label: "IMaybe"
  order: 99
---


Namespace: Bogoware.Monads

What a [Maybe&lt;TValue&gt;](/Monads/api/bogowaremonadsmaybe-1/) says without its type of value.

```csharp
public interface IMaybe
```

## Properties

### **IsSome**

Tells if there is a value.

```csharp
bool IsSome { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **IsNone**

Tells if there is no value.

```csharp
bool IsNone { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
