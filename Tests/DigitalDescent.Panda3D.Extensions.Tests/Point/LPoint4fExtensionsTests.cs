using System.Numerics;
using LPoint4f = Panda3D.Core.LPoint4f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Point;

[TestFixture]
public sealed class LPoint4fExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var point = new LPoint4f(1f, 2f, 3f, 4f).ToVector4();

        Assert.That(point, Is.EqualTo(new Vector4(1f, 2f, 3f, 4f)));
        Assert.That(new Vector4(1f, 2f, 3f, 4f).ToLPoint4f().W, Is.EqualTo(4f));
    }
}
