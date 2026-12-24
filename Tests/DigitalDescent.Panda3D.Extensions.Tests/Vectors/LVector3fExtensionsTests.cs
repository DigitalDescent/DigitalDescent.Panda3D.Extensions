using System.Numerics;
using LVector3f = Panda3D.Core.LVector3f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVector3fExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var vector = new LVector3f(1f, 2f, 3f).ToVector3();

        Assert.That(vector, Is.EqualTo(new Vector3(1f, 2f, 3f)));
        Assert.That(new Vector3(1f, 2f, 3f).ToLVector3f().Z, Is.EqualTo(3f));
    }
}
