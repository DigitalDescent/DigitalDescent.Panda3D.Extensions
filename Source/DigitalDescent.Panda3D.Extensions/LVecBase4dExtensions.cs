using System.Numerics;
using LVecBase4d = Panda3D.Core.LVecBase4d;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVecBase4d"/>.
/// </summary>
public static class LVecBase4dExtensions
{
    /// <summary>
    /// Converts a <see cref="LVecBase4d"/> into a <see cref="Vector4"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector4 ToVector4(this LVecBase4d value) => new((float)value.X, (float)value.Y, (float)value.Z, (float)value.W);

    /// <summary>
    /// Converts a <see cref="Vector4"/> into a <see cref="LVecBase4d"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector4(LVecBase4d)"/>
    public static LVecBase4d ToLVecBase4d(this Vector4 value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Reads a <see cref="LVecBase4d"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVecBase4d"/> instance.</returns>
    public static LVecBase4d ReadLVecBase4d(this BinaryReader reader) => new(reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble());

    /// <summary>
    /// Writes a <see cref="LVecBase4d"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LVecBase4d value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
        writer.Write(value.W);
    }
}
