using LMatrix3f = Panda3D.Core.LMatrix3f;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LMatrix3f"/>.
/// </summary>
public static class LMatrix3fExtensions
{
    /// <summary>
    /// Reads a <see cref="LMatrix3f"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LMatrix3f"/> instance.</returns>
    public static LMatrix3f ReadLMatrix3f(this BinaryReader reader)
    {
        var values = new float[9];
        for (var i = 0; i < values.Length; i++)
            values[i] = reader.ReadSingle();

        return new LMatrix3f(
            values[0], values[1], values[2],
            values[3], values[4], values[5],
            values[6], values[7], values[8]);
    }

    /// <summary>
    /// Writes a <see cref="LMatrix3f"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LMatrix3f value)
    {
        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
                writer.Write(value[row, column]);
        }
    }
}
