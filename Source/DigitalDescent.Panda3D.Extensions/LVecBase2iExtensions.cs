using System.Numerics;
using LVecBase2i = Panda3D.Core.LVecBase2i;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVecBase2i"/>.
/// </summary>
public static class LVecBase2iExtensions
{
    /// <summary>
    /// Converts a <see cref="LVecBase2i"/> into a <see cref="Vector2"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector2 ToVector2(this LVecBase2i value) => new(value.X, value.Y);

    /// <summary>
    /// Converts a <see cref="Vector2"/> into a <see cref="LVecBase2i"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector2(LVecBase2i)"/>
    public static LVecBase2i ToLVecBase2i(this Vector2 value) => new((int)value.X, (int)value.Y);

    /// <summary>
    /// Reads a <see cref="LVecBase2i"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVecBase2i"/> instance.</returns>
    public static LVecBase2i ReadLVecBase2i(this BinaryReader reader) => new(reader.ReadInt32(), reader.ReadInt32());

    /// <summary>
    /// Writes a <see cref="LVecBase2i"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LVecBase2i value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
    }
}
