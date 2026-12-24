using System.Numerics;
using LVecBase4i = Panda3D.Core.LVecBase4i;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVecBase4iExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var vector = new LVecBase4i(1, 2, 3, 4).ToVector4();
        var converted = new Vector4(1f, 2f, 3f, 4f).ToLVecBase4i();

        Assert.That(vector, Is.EqualTo(new Vector4(1f, 2f, 3f, 4f)));
        Assert.That(converted.X, Is.EqualTo(1));
        Assert.That(converted.Y, Is.EqualTo(2));
        Assert.That(converted.Z, Is.EqualTo(3));
        Assert.That(converted.W, Is.EqualTo(4));
    }
}
