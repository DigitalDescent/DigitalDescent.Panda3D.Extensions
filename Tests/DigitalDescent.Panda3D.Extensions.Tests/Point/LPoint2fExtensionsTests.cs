using System.Numerics;
using LPoint2f = Panda3D.Core.LPoint2f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Point;

[TestFixture]
public sealed class LPoint2fExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var point = new LPoint2f(1f, 2f).ToVector2();

        Assert.That(point, Is.EqualTo(new Vector2(1f, 2f)));
        Assert.That(new Vector2(1f, 2f).ToLPoint2f().X, Is.EqualTo(1f));
    }
}
