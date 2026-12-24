using System.Numerics;
using LVecBase4i = Panda3D.Core.LVecBase4i;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVecBase4i"/>.
/// </summary>
public static class LVecBase4iExtensions
{
    /// <summary>
    /// Converts a <see cref="LVecBase4i"/> into a <see cref="Vector4"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector4 ToVector4(this LVecBase4i value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Converts a <see cref="Vector4"/> into a <see cref="LVecBase4i"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector4(LVecBase4i)"/>
    public static LVecBase4i ToLVecBase4i(this Vector4 value) => new((int)value.X, (int)value.Y, (int)value.Z, (int)value.W);

    /// <summary>
    /// Reads a <see cref="LVecBase4i"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVecBase4i"/> instance.</returns>
    public static LVecBase4i ReadLVecBase4i(this BinaryReader reader) => new(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());

    /// <summary>
    /// Writes a <see cref="LVecBase4i"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LVecBase4i value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
        writer.Write(value.W);
    }
}
