# Getting started

## Install

The projects target .NET 10. Add the extensions package to your Panda3D application:

```powershell
dotnet add package DigitalDescent.Panda3D.Extensions
```

## Convert vector primitives

```csharp
using System.Numerics;
using Panda3D.Core;

var pandaVector = new LVecBase3f(1f, 2f, 3f);
Vector3 vector = pandaVector.ToVector3();
LVecBase3f convertedBack = vector.ToLVecBase3f();
```

The package also provides binary reader/writer helpers:

```csharp
using var stream = new MemoryStream();
using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
{
    writer.Write(new LVecBase3f(1f, 2f, 3f));
}

stream.Position = 0;
using var reader = new BinaryReader(stream);
var value = reader.ReadLVecBase3f();
```
