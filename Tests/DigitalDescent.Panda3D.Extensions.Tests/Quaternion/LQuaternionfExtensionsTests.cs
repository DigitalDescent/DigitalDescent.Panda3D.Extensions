using DigitalDescent.Panda3D.Extensions;
using System.Numerics;
using LQuaternionf = Panda3D.Core.LQuaternionf;

namespace DigitalDescent.Panda3D.Extensions.Tests.Quaternion;

[TestFixture]
public sealed class LQuaternionfExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var quaternion = new LQuaternionf(1f, 2f, 3f, 4f).ToQuaternion();
        var converted = new Quaternion(1f, 2f, 3f, 4f).ToLQuaternionf();

        Assert.That(quaternion, Is.EqualTo(new Quaternion(1f, 2f, 3f, 4f)));
        Assert.That(converted.X, Is.EqualTo(1f));
        Assert.That(converted.Y, Is.EqualTo(2f));
        Assert.That(converted.Z, Is.EqualTo(3f));
        Assert.That(converted.W, Is.EqualTo(4f));
    }
}
