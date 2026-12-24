using System.Numerics;
using LVector4f = Panda3D.Core.LVector4f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVector4fExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var vector = new LVector4f(1f, 2f, 3f, 4f).ToVector4();

        Assert.That(vector, Is.EqualTo(new Vector4(1f, 2f, 3f, 4f)));
        Assert.That(new Vector4(1f, 2f, 3f, 4f).ToLVector4f().W, Is.EqualTo(4f));
    }
}
