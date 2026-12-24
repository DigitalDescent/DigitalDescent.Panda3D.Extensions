using System.Numerics;
using LVecBase2d = Panda3D.Core.LVecBase2d;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVecBase2dExtensionsTests
{
    [Test]
    public void ConvertsToSystemNumerics()
    {
        var vector = new LVecBase2d(1d, 2d).ToVector2();

        Assert.That(vector, Is.EqualTo(new Vector2(1f, 2f)));
    }
}
