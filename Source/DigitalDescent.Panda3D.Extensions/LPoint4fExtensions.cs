using System.Numerics;
using LPoint4f = Panda3D.Core.LPoint4f;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LPoint4f"/>.
/// </summary>
public static class LPoint4fExtensions
{
    /// <summary>
    /// Converts a <see cref="LPoint4f"/> into a <see cref="Vector4"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector4 ToVector4(this LPoint4f value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Converts a <see cref="Vector4"/> into a <see cref="LPoint4f"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector4(LPoint4f)"/>
    public static LPoint4f ToLPoint4f(this Vector4 value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Reads a <see cref="LPoint4f"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LPoint4f"/> instance.</returns>
    public static LPoint4f ReadLPoint4f(this BinaryReader reader) => new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

    /// <summary>
    /// Writes a <see cref="LPoint4f"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LPoint4f value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
        writer.Write(value.W);
    }
}
