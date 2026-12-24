using System.Numerics;
using LVecBase2f = Panda3D.Core.LVecBase2f;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVecBase2f"/>.
/// </summary>
public static class LVecBase2fExtensions
{
    /// <summary>
    /// Converts a <see cref="LVecBase2f"/> into a <see cref="Vector2"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector2 ToVector2(this LVecBase2f value) => new(value.X, value.Y);

    /// <summary>
    /// Converts a <see cref="Vector2"/> into a <see cref="LVecBase2f"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector2(LVecBase2f)"/>
    public static LVecBase2f ToLVecBase2f(this Vector2 value) => new(value.X, value.Y);

    /// <summary>
    /// Reads a <see cref="LVecBase2f"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVecBase2f"/> instance.</returns>
    public static LVecBase2f ReadLVecBase2f(this BinaryReader reader) => new(reader.ReadSingle(), reader.ReadSingle());

    /// <summary>
    /// Writes a <see cref="LVecBase2f"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LVecBase2f value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
    }
}
