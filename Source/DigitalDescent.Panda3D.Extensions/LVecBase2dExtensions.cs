using System.Numerics;
using LVecBase2d = Panda3D.Core.LVecBase2d;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVecBase2d"/>.
/// </summary>
public static class LVecBase2dExtensions
{
    /// <summary>
    /// Converts a <see cref="LVecBase2d"/> into a <see cref="Vector2"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector2 ToVector2(this LVecBase2d value) => new((float)value.X, (float)value.Y);

    /// <summary>
    /// Converts a <see cref="Vector2"/> into a <see cref="LVecBase2d"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector2(LVecBase2d)"/>
    public static LVecBase2d ToLVecBase2d(this Vector2 value) => new(value.X, value.Y);

    /// <summary>
    /// Reads a <see cref="LVecBase2d"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVecBase2d"/> instance.</returns>
    public static LVecBase2d ReadLVecBase2d(this BinaryReader reader) => new(reader.ReadDouble(), reader.ReadDouble());

    /// <summary>
    /// Writes a <see cref="LVecBase2d"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LVecBase2d value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
    }
}
