# Panda3D Extensions

Extensions for converting Panda3D vectors, points, quaternions, and matrices to and from .NET types. The package also provides binary reader and writer helpers and color conversions.

## Example

```csharp
using System.Numerics;
using DigitalDescent.Panda3D.Extensions;
using Panda3D.Core;

var pandaVector = new LVecBase3f(1f, 2f, 3f);
Vector3 vector = pandaVector.ToVector3();
LVecBase3f convertedBack = vector.ToLVecBase3f();
```

[Documentation](https://digitaldescent.github.io/Panda3D-Extensions/) | [Source code](https://github.com/DigitalDescent/DigitalDescent.Panda3D.Extensions)
