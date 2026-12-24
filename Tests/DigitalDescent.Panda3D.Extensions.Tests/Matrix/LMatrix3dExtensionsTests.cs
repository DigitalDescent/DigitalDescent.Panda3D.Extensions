using LMatrix3d = Panda3D.Core.LMatrix3d;

namespace DigitalDescent.Panda3D.Extensions.Tests.Matrix;

[TestFixture]
public sealed class LMatrix3dExtensionsTests
{
    [Test]
    public void RoundTripsThroughBinaryReaderAndWriter()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
            writer.Write(new LMatrix3d(1d, 2d, 3d, 4d, 5d, 6d, 7d, 8d, 9d));

        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        var matrix = reader.ReadLMatrix3d();

        Assert.That(matrix[0, 0], Is.EqualTo(1d));
        Assert.That(matrix[2, 2], Is.EqualTo(9d));
    }
}
