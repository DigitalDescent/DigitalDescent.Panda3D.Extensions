using System.Numerics;
using LVector3f = Panda3D.Core.LVector3f;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVector3f"/>.
/// </summary>
public static class LVector3fExtensions
{
    /// <summary>
    /// Converts a <see cref="LVector3f"/> into a <see cref="Vector3"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Vector3 ToVector3(this LVector3f value) => new(value.X, value.Y, value.Z);

    /// <summary>
    /// Converts a <see cref="Vector3"/> into a <see cref="LVector3f"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToVector3(LVector3f)"/>
    public static LVector3f ToLVector3f(this Vector3 value) => new(value.X, value.Y, value.Z);

    /// <summary>
    /// Reads a <see cref="LVector3f"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVector3f"/> instance.</returns>
    public static LVector3f ReadLVector3f(this BinaryReader reader) => new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

    /// <summary>
    /// Writes a <see cref="LVector3f"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LVector3f value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
    }
}
