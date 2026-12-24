using System.Drawing;
using System.Numerics;
using LVecBase4f = Panda3D.Core.LVecBase4f;

namespace DigitalDescent.Panda3D.Extensions;

/// <summary>
/// Static extension methods for <see cref="LVecBase4f"/>.
/// </summary>
public static class LVecBase4fExtensions
{
    /// <summary>
    /// Converts a <see cref="LVecBase4f"/> into a <see cref="Color"/> instance.
    /// </summary>
    /// <param name="value">Value to convert.</param>
    /// <returns>Converted value.</returns>
    public static Color ToColor(this LVecBase4f value) => Color.FromArgb((int)(value.W * 255), (int)(value.X * 255), (int)(value.Y * 255), (int)(value.Z * 255));

    /// <summary>
    /// Converts a <see cref="Color"/> into a <see cref="LVecBase4f"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToColor(LVecBase4f)"/>
    public static LVecBase4f ToLColor(this Color value) => new(value.R / 255f, value.G / 255f, value.B / 255f, value.A / 255f);

    /// <summary>
    /// Converts a <see cref="LVecBase4f"/> into a <see cref="Vector4"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToColor(LVecBase4f)"/>
    public static Vector4 ToVector4(this LVecBase4f value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Converts a <see cref="Vector4"/> into a <see cref="LVecBase4f"/> instance.
    /// </summary>
    /// <inheritdoc cref="ToColor(LVecBase4f)"/>
    public static LVecBase4f ToLVecBase4f(this Vector4 value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Reads a <see cref="LVecBase4f"/> from a <see cref="BinaryReader"/> instance.
    /// </summary>
    /// <param name="reader">Reader to read from.</param>
    /// <returns>Read <see cref="LVecBase4f"/> instance.</returns>
    public static LVecBase4f ReadLVecBase4f(this BinaryReader reader)
    {
        var x = reader.ReadSingle();
        var y = reader.ReadSingle();
        var z = reader.ReadSingle();
        var w = reader.ReadSingle();

        return new LVecBase4f(x, y, z, w);
    }

    /// <inheritdoc cref="ReadLVecBase4f(BinaryReader)"/>
    public static LVecBase4f ReadLColor(this BinaryReader reader) => ReadLVecBase4f(reader);

    /// <summary>
    /// Writes a <see cref="LVecBase4f"/> with a <see cref="BinaryWriter"/>
    /// </summary>
    /// <param name="writer">Writer to write with</param>
    /// <param name="value">Value to write</param>
    public static void Write(this BinaryWriter writer, LVecBase4f value)
    {
        writer.Write(value.X);
        writer.Write(value.Y);
        writer.Write(value.Z);
        writer.Write(value.W);
    }
}
