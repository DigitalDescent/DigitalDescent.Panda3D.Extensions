using LMatrix3f = Panda3D.Core.LMatrix3f;

namespace DigitalDescent.Panda3D.Extensions.Tests.Matrix;

[TestFixture]
public sealed class LMatrix3fExtensionsTests
{
    [Test]
    public void RoundTripsThroughBinaryReaderAndWriter()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
            writer.Write(new LMatrix3f(1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f));

        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        var matrix = reader.ReadLMatrix3f();

        Assert.That(matrix[0, 0], Is.EqualTo(1f));
        Assert.That(matrix[2, 2], Is.EqualTo(9f));
    }
}
