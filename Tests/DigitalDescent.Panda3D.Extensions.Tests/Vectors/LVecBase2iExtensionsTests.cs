using System.Numerics;
using LVecBase2i = Panda3D.Core.LVecBase2i;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVecBase2iExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var vector = new LVecBase2i(1, 2).ToVector2();
        var converted = new Vector2(1f, 2f).ToLVecBase2i();

        Assert.That(vector, Is.EqualTo(new Vector2(1f, 2f)));
        Assert.That(converted.X, Is.EqualTo(1));
        Assert.That(converted.Y, Is.EqualTo(2));
    }
}
