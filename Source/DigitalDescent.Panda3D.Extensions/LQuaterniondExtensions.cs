using System.Numerics;
using LQuaterniond = Panda3D.Core.LQuaterniond;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LQuaterniond"/>.
/// </summary>
public static class LQuaterniondExtensions
{
    /// <summary>
    /// Converts a <see cref="LQuaterniond"/> into a <see cref="Quaternion"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Quaternion ToQuaternion(this LQuaterniond value) => new((float)value.X, (float)value.Y, (float)value.Z, (float)value.W);

    /// <summary>
    /// Converts a <see cref="Quaternion"/> into a <see cref="LQuaterniond"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToQuaternion(LQuaterniond)"/>
    public static LQuaterniond ToLQuaterniond(this Quaternion value) => new((double)value.X, (double)value.Y, (double)value.Z, (double)value.W);

    /// <summary>
    /// Reads a <see cref="LQuaterniond"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LQuaterniond"/> instance.</returns>
    public static LQuaterniond ReadLQuaterniond(this BinaryReader reader) => new(reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble(), reader.ReadDouble());

    /// <summary>
    /// Writes a <see cref="LQuaterniond"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LQuaterniond value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
        writer.Write(value.W);
    }
}
