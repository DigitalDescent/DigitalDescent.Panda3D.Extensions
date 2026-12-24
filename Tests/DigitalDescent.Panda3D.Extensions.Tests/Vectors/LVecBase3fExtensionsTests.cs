using System.Numerics;
using LVecBase3f = Panda3D.Core.LVecBase3f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Vectors;

[TestFixture]
public sealed class LVecBase3fExtensionsTests
{
    [Test]
    public void ConvertsToAndFromSystemNumerics()
    {
        var vector = new LVecBase3f(1f, 2f, 3f).ToVector3();
        var converted = new Vector3(1f, 2f, 3f).ToLVecBase3f();

        Assert.That(vector, Is.EqualTo(new Vector3(1f, 2f, 3f)));
        Assert.That(converted.X, Is.EqualTo(1f));
        Assert.That(converted.Y, Is.EqualTo(2f));
        Assert.That(converted.Z, Is.EqualTo(3f));
    }

    [Test]
    public void RoundTripsThroughBinaryReaderAndWriter()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
            writer.Write(new LVecBase3f(3f, 4f, 5f));

        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        var vector = reader.ReadLVecBase3f();

        Assert.That(vector.X, Is.EqualTo(3f));
        Assert.That(vector.Y, Is.EqualTo(4f));
        Assert.That(vector.Z, Is.EqualTo(5f));
    }
}
