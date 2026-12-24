using System.Numerics;
using LMatrix4d = Panda3D.Core.LMatrix4d;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LMatrix4d"/>.
/// </summary>
public static class LMatrix4dExtensions
{
    /// <summary>
    /// Converts a <see cref="LMatrix4d"/> into a <see cref="Matrix4x4"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Matrix4x4 ToMatrix4x4(this LMatrix4d value) => new(
        (float)value[0, 0], (float)value[0, 1], (float)value[0, 2], (float)value[0, 3],
        (float)value[1, 0], (float)value[1, 1], (float)value[1, 2], (float)value[1, 3],
        (float)value[2, 0], (float)value[2, 1], (float)value[2, 2], (float)value[2, 3],
        (float)value[3, 0], (float)value[3, 1], (float)value[3, 2], (float)value[3, 3]);

    /// <summary>
    /// Converts a <see cref="Matrix4x4"/> into a <see cref="LMatrix4d"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToMatrix4x4(LMatrix4d)"/>
    public static LMatrix4d ToLMatrix4d(this Matrix4x4 value) => new(
        value.M11, value.M12, value.M13, value.M14,
        value.M21, value.M22, value.M23, value.M24,
        value.M31, value.M32, value.M33, value.M34,
        value.M41, value.M42, value.M43, value.M44);

    /// <summary>
    /// Reads a <see cref="LMatrix4d"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LMatrix4d"/> instance.</returns>
    public static LMatrix4d ReadLMatrix4d(this BinaryReader reader)
    {
        var values = new double[16];
        for (var i = 0; i < values.Length; i++)
            values[i] = reader.ReadDouble();

        return new LMatrix4d(
            values[0], values[1], values[2], values[3],
            values[4], values[5], values[6], values[7],
            values[8], values[9], values[10], values[11],
            values[12], values[13], values[14], values[15]);
    }

    /// <summary>
    /// Writes a <see cref="LMatrix4d"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LMatrix4d value)
    {
        for (var row = 0; row < 4; row++)
        {
            for (var column = 0; column < 4; column++)
                writer.Write(value[row, column]);
        }
    }
}
