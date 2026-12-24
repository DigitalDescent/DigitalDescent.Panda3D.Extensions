using System.Numerics;
using LVector4f = Panda3D.Core.LVector4f;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVector4f"/>.
/// </summary>
public static class LVector4fExtensions
{
    /// <summary>
    /// Converts a <see cref="LVector4f"/> into a <see cref="Vector4"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector4 ToVector4(this LVector4f value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Converts a <see cref="Vector4"/> into a <see cref="LVector4f"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector4(LVector4f)"/>
    public static LVector4f ToLVector4f(this Vector4 value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Reads a <see cref="LVector4f"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVector4f"/> instance.</returns>
    public static LVector4f ReadLVector4f(this BinaryReader reader) => new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

    /// <summary>
    /// Writes a <see cref="LVector4f"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LVector4f value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
        writer.Write(value.W);
    }
}
