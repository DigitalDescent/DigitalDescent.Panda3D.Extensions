using System.Numerics;
using LQuaternionf = Panda3D.Core.LQuaternionf;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LQuaternionf"/>.
/// </summary>
public static class LQuaternionfExtensions
{
    /// <summary>
    /// Converts a <see cref="LQuaternionf"/> into a <see cref="Quaternion"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Quaternion ToQuaternion(this LQuaternionf value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Converts a <see cref="Quaternion"/> into a <see cref="LQuaternionf"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToQuaternion(LQuaternionf)"/>
    public static LQuaternionf ToLQuaternionf(this Quaternion value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Reads a <see cref="LQuaternionf"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LQuaternionf"/> instance.</returns>
    public static LQuaternionf ReadLQuaternionf(this BinaryReader reader) => new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

    /// <summary>
    /// Writes a <see cref="LQuaternionf"/> with a <see cref="BinaryWriter"/>.
    /// </summary>
    /// <param name="writer">Writer to write with.</param>
    /// <param name="value">Value to write.</param>
    public static void Write(this BinaryWriter writer, LQuaternionf value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
        writer.Write(value.W);
    }
}
