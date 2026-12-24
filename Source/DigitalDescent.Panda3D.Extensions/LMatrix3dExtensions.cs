using LMatrix3d = Panda3D.Core.LMatrix3d;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LMatrix3d"/>.
/// </summary>
public static class LMatrix3dExtensions
{
    /// <summary>
    /// Reads a <see cref="LMatrix3d"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LMatrix3d"/> instance.</returns>
    public static LMatrix3d ReadLMatrix3d(this BinaryReader reader)
    {
        var values = new double[9];
        for (var i = 0; i < values.Length; i++)
            values[i] = reader.ReadDouble();

        return new LMatrix3d(
            values[0], values[1], values[2],
            values[3], values[4], values[5],
            values[6], values[7], values[8]);
    }

    /// <summary>
    /// Writes a <see cref="LMatrix3d"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LMatrix3d value)
    {
        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
                writer.Write(value[row, column]);
        }
    }
}
