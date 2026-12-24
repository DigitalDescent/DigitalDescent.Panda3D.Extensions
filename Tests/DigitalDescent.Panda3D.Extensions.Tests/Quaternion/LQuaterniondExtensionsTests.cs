using System.Numerics;
using LQuaterniond = Panda3D.Core.LQuaterniond;

namespace DigitalDescent.Panda3D.Extensions.Tests.Quaternion;

[TestFixture]
public sealed class LQuaterniondExtensionsTests
{
    [Test]
    public void ConvertsToSystemNumerics()
    {
        var quaternion = new LQuaterniond(1d, 2d, 3d, 4d).ToQuaternion();

        Assert.That(quaternion, Is.EqualTo(new Quaternion(1f, 2f, 3f, 4f)));
    }
}
