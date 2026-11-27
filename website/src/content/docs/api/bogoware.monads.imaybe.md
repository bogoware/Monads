---
title: "IMaybe interface API reference"
description: "API reference for the IMaybe interface of Bogoware.Monads: Generic interface for Maybe<TValue>."
slug: "api/bogoware.monads.imaybe"
sidebar:
  label: "IMaybe"
  order: 99
---


Namespace: Bogoware.Monads

Generic interface for [Maybe&lt;TValue&gt;](/Monads/api/bogoware.monads.maybe-1/).

```csharp
public interface IMaybe
```

## Properties

### **IsSome**

```csharp
public abstract bool IsSome { get; }
```

#### Property Value

[Boolean](https://docs.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **IsNone**

```csharp
public abstract bool IsNone { get; }
```

#### Property Value

[Boolean](https://docs.microsoft.com/en-us/dotnet/api/system.boolean)<br>
