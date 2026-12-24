using System.Numerics;
using LVecBase2f = Panda3D.Core.LVecBase2f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVecBase2fExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var vector = new LVecBase2f(1f, 2f).ToVector2();
        var converted = new Vector2(1f, 2f).ToLVecBase2f();

        Assert.That(vector, Is.EqualTo(new Vector2(1f, 2f)));
        Assert.That(converted.X, Is.EqualTo(1f));
        Assert.That(converted.Y, Is.EqualTo(2f));
    }

    [Test]
    public void RoundTripsThroughBinaryReaderAndWriter()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
            writer.Write(new LVecBase2f(1f, 2f));

        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        var vector = reader.ReadLVecBase2f();

        Assert.That(vector.X, Is.EqualTo(1f));
        Assert.That(vector.Y, Is.EqualTo(2f));
    }
}
