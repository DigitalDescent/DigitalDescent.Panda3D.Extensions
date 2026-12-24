using System.Numerics;
using LVecBase3d = Panda3D.Core.LVecBase3d;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVecBase3d"/>.
/// </summary>
public static class LVecBase3dExtensions
{
    /// <summary>
    /// Converts a <see cref="LVecBase3d"/> into a <see cref="Vector3"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector3 ToVector3(this LVecBase3d value) => new((float)value.X, (float)value.Y, (float)value.Z);

    /// <summary>
    /// Converts a <see cref="Vector3"/> into a <see cref="LVecBase3d"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector3(LVecBase3d)"/>
    public static LVecBase3d ToLVecBase3d(this Vector3 value) => new(value.X, value.Y, value.Z);

    /// <summary>
    /// Reads a <see cref="LVecBase3d"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVecBase3d"/> instance.</returns>
    public static LVecBase3d ReadLVecBase3d(this BinaryReader reader) => new(reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble());

    /// <summary>
    /// Writes a <see cref="LVecBase3d"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LVecBase3d value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
    }
}
