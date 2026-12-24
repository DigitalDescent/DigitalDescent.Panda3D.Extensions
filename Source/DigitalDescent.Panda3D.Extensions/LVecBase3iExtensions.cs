using System.Numerics;
using LVecBase3i = Panda3D.Core.LVecBase3i;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVecBase3i"/>.
/// </summary>
public static class LVecBase3iExtensions
{
    /// <summary>
    /// Converts a <see cref="LVecBase3i"/> into a <see cref="Vector3"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector3 ToVector3(this LVecBase3i value) => new(value.X, value.Y, value.Z);

    /// <summary>
    /// Converts a <see cref="Vector3"/> into a <see cref="LVecBase3i"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector3(LVecBase3i)"/>
    public static LVecBase3i ToLVecBase3i(this Vector3 value) => new((int)value.X, (int)value.Y, (int)value.Z);

    /// <summary>
    /// Reads a <see cref="LVecBase3i"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVecBase3i"/> instance.</returns>
    public static LVecBase3i ReadLVecBase3i(this BinaryReader reader) => new(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());

    /// <summary>
    /// Writes a <see cref="LVecBase3i"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LVecBase3i value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
    }
}
