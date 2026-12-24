using System.Numerics;
using LVecBase4d = Panda3D.Core.LVecBase4d;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVecBase4dExtensionsTests
{
    [Test]
    public void ConvertsToSystemNumerics()
    {
        var vector = new LVecBase4d(1d, 2d, 3d, 4d).ToVector4();

        Assert.That(vector, Is.EqualTo(new Vector4(1f, 2f, 3f, 4f)));
    }
}
