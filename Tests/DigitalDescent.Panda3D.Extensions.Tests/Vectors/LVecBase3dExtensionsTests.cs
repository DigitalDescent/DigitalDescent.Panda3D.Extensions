using System.Numerics;
using LVecBase3d = Panda3D.Core.LVecBase3d;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVecBase3dExtensionsTests
{
    [Test]
    public void ConvertsToSystemNumerics()
    {
        var vector = new LVecBase3d(1d, 2d, 3d).ToVector3();

        Assert.That(vector, Is.EqualTo(new Vector3(1f, 2f, 3f)));
    }
}
