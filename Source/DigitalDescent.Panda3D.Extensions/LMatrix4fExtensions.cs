using System.Numerics;
using LMatrix4f = Panda3D.Core.LMatrix4f;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LMatrix4f"/>.
/// </summary>
public static class LMatrix4fExtensions
{
    /// <summary>
    /// Converts a <see cref="LMatrix4f"/> into a <see cref="Matrix4x4"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Matrix4x4 ToMatrix4x4(this LMatrix4f value) => new(
        value[0, 0], value[0, 1], value[0, 2], value[0, 3],
        value[1, 0], value[1, 1], value[1, 2], value[1, 3],
        value[2, 0], value[2, 1], value[2, 2], value[2, 3],
        value[3, 0], value[3, 1], value[3, 2], value[3, 3]);

    /// <summary>
    /// Converts a <see cref="Matrix4x4"/> into a <see cref="LMatrix4f"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToMatrix4x4(LMatrix4f)"/>
    public static LMatrix4f ToLMatrix4f(this Matrix4x4 value) => new(
        value.M11, value.M12, value.M13, value.M14,
        value.M21, value.M22, value.M23, value.M24,
        value.M31, value.M32, value.M33, value.M34,
        value.M41, value.M42, value.M43, value.M44);

    /// <summary>
    /// Reads a <see cref="LMatrix4f"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LMatrix4f"/> instance.</returns>
    public static LMatrix4f ReadLMatrix4f(this BinaryReader reader)
    {
        var values = new float[16];
        for (var i = 0; i < values.Length; i++)
            values[i] = reader.ReadSingle();

        return new LMatrix4f(
            values[0], values[1], values[2], values[3],
            values[4], values[5], values[6], values[7],
            values[8], values[9], values[10], values[11],
            values[12], values[13], values[14], values[15]);
    }

    /// <summary>
    /// Writes a <see cref="LMatrix4f"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LMatrix4f value)
    {
        for (var row = 0; row < 4; row++)
        {
            for (var column = 0; column < 4; column++)
                writer.Write(value[row, column]);
        }
    }
}
