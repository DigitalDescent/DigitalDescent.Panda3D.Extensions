using System.Drawing;
using System.Numerics;
using LVecBase4f = Panda3D.Core.LVecBase4f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVecBase4fExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var vector = new LVecBase4f(1f, 2f, 3f, 4f).ToVector4();
        var converted = new Vector4(1f, 2f, 3f, 4f).ToLVecBase4f();

        Assert.That(vector, Is.EqualTo(new Vector4(1f, 2f, 3f, 4f)));
        Assert.That(converted.X, Is.EqualTo(1f));
        Assert.That(converted.Y, Is.EqualTo(2f));
        Assert.That(converted.Z, Is.EqualTo(3f));
        Assert.That(converted.W, Is.EqualTo(4f));
    }

    [Test]
    public void ConvertsToAndFromColor()
    {
        var color = new LVecBase4f(1f, 0.5f, 0.25f, 0f).ToColor();
        var vector = Color.FromArgb(32, 255, 128, 64).ToLColor();

        Assert.That(color.A, Is.EqualTo(0));
        Assert.That(color.R, Is.EqualTo(255));
        Assert.That(color.G, Is.EqualTo(127));
        Assert.That(color.B, Is.EqualTo(63));
        Assert.That(vector.X, Is.EqualTo(255f / 255f));
        Assert.That(vector.Y, Is.EqualTo(128f / 255f));
        Assert.That(vector.Z, Is.EqualTo(64f / 255f));
        Assert.That(vector.W, Is.EqualTo(32f / 255f));
    }

    [Test]
    public void RoundTripsThroughBinaryReaderAndWriter()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
            writer.Write(new LVecBase4f(6f, 7f, 8f, 9f));

        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        var vector = reader.ReadLVecBase4f();

        Assert.That(vector.X, Is.EqualTo(6f));
        Assert.That(vector.Y, Is.EqualTo(7f));
        Assert.That(vector.Z, Is.EqualTo(8f));
        Assert.That(vector.W, Is.EqualTo(9f));
    }
}
