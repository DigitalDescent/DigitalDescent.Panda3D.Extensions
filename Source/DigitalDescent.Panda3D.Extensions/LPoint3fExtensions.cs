using System.Numerics;
using LPoint3f = Panda3D.Core.LPoint3f;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LPoint3f"/>.
/// </summary>
public static class LPoint3fExtensions
{
    /// <summary>
    /// Converts a <see cref="LPoint3f"/> into a <see cref="Vector3"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector3 ToVector3(this LPoint3f value) => new(value.X, value.Y, value.Z);

    /// <summary>
    /// Converts a <see cref="Vector3"/> into a <see cref="LPoint3f"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector3(LPoint3f)"/>
    public static LPoint3f ToLPoint3f(this Vector3 value) => new(value.X, value.Y, value.Z);

    /// <summary>
    /// Reads a <see cref="LPoint3f"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LPoint3f"/> instance.</returns>
    public static LPoint3f ReadLPoint3f(this BinaryReader reader) => new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

    /// <summary>
    /// Writes a <see cref="LPoint3f"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LPoint3f value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
    }
}
