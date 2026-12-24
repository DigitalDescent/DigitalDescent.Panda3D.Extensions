using LMatrix4f = Panda3D.Core.LMatrix4f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Matrix;

[TestFixture]
public sealed class LMatrix4fExtensionsTests
{
    [Test]
    public void RoundTripsThroughSystemNumerics()
    {
        var matrix = new LMatrix4f(
            1f, 2f, 3f, 4f,
            5f, 6f, 7f, 8f,
            9f, 10f, 11f, 12f,
            13f, 14f, 15f, 16f);

        var converted = matrix.ToMatrix4x4();
        var roundTrip = converted.ToLMatrix4f();

        Assert.That(roundTrip[0, 0], Is.EqualTo(converted.M11));
        Assert.That(roundTrip[1, 1], Is.EqualTo(converted.M22));
        Assert.That(roundTrip[2, 2], Is.EqualTo(converted.M33));
        Assert.That(roundTrip[3, 3], Is.EqualTo(converted.M44));
    }

    [Test]
    public void RoundTripsThroughBinaryReaderAndWriter()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
            writer.Write(new LMatrix4f(
                1f, 2f, 3f, 4f,
                5f, 6f, 7f, 8f,
                9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f));

        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        var matrix = reader.ReadLMatrix4f();

        Assert.That(matrix[0, 0], Is.EqualTo(1f));
        Assert.That(matrix[3, 3], Is.EqualTo(16f));
    }
}
