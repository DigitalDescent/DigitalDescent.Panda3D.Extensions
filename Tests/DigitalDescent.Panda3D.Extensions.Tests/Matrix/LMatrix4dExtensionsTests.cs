using LMatrix4d = Panda3D.Core.LMatrix4d;

namespace DigitalDescent.Panda3D.Extensions.Tests.Matrix;

[TestFixture]
public sealed class LMatrix4dExtensionsTests
{
    [Test]
    public void RoundTripsThroughBinaryReaderAndWriter()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
            writer.Write(new LMatrix4d(
                1d, 2d, 3d, 4d,
                5d, 6d, 7d, 8d,
                9d, 10d, 11d, 12d,
                13d, 14d, 15d, 16d));

        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        var matrix = reader.ReadLMatrix4d();

        Assert.That(matrix[0, 0], Is.EqualTo(1d));
        Assert.That(matrix[3, 3], Is.EqualTo(16d));
    }
}
