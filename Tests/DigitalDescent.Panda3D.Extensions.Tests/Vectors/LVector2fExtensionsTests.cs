using System.Numerics;
using LVector2f = Panda3D.Core.LVector2f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVector2fExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var vector = new LVector2f(1f, 2f).ToVector2();

        Assert.That(vector, Is.EqualTo(new Vector2(1f, 2f)));
        Assert.That(new Vector2(1f, 2f).ToLVector2f().X, Is.EqualTo(1f));
    }
}
