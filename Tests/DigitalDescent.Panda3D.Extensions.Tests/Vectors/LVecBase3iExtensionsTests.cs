using System.Numerics;
using LVecBase3i = Panda3D.Core.LVecBase3i;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVecBase3iExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var vector = new LVecBase3i(1, 2, 3).ToVector3();
        var converted = new Vector3(1f, 2f, 3f).ToLVecBase3i();

        Assert.That(vector, Is.EqualTo(new Vector3(1f, 2f, 3f)));
        Assert.That(converted.X, Is.EqualTo(1));
        Assert.That(converted.Y, Is.EqualTo(2));
        Assert.That(converted.Z, Is.EqualTo(3));
    }
}
