using System.Numerics;
using LPoint3f = Panda3D.Core.LPoint3f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Point;

[TestFixture]
public sealed class LPoint3fExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var point = new LPoint3f(1f, 2f, 3f).ToVector3();

        Assert.That(point, Is.EqualTo(new Vector3(1f, 2f, 3f)));
        Assert.That(new Vector3(1f, 2f, 3f).ToLPoint3f().Z, Is.EqualTo(3f));
    }
}
