namespace Gx2Sharp;

public static class Gx2Formats
{
    public static uint HwFormat(this SurfaceFormat f) => (uint)f & 0x3F;
    public static bool IsSrgb(this SurfaceFormat f) => ((uint)f & 0x400) != 0;
    public static bool IsSnorm(this SurfaceFormat f) => ((uint)f & 0x300) == 0x200;
    public static bool IsUint(this SurfaceFormat f) => ((uint)f & 0x300) == 0x100;
    public static bool IsSint(this SurfaceFormat f) => ((uint)f & 0x300) == 0x300;
    public static bool IsFloat(this SurfaceFormat f) => ((uint)f & 0x800) != 0;
    public static bool IsBlockCompressed(this SurfaceFormat f) => f.HwFormat() is >= 0x31 and <= 0x35;
    public static uint BlockSize(this SurfaceFormat f) => f.IsBlockCompressed() ? 4u : 1u;
    public static uint BitsPerElement(this SurfaceFormat f) => AddrLib.BitsPerElement(f);
    public static uint BytesPerElement(this SurfaceFormat f) => AddrLib.BitsPerElement(f) / 8;

    public static int LinearSize(this SurfaceFormat f, uint width, uint height)
    {
        uint b = f.BlockSize();
        return (int)(((width + b - 1) / b) * ((height + b - 1) / b) * f.BytesPerElement());
    }

    public static string? BaseName(this SurfaceFormat f) => f.HwFormat() switch
    {
        0x01 => "R8",
        0x02 => "RG4",
        0x05 => "R16",
        0x06 => "R16F",
        0x07 => "RG8",
        0x08 => "Rgb565",
        0x0A => "Rgb5A1",
        0x0B => "Rgba4",
        0x0C => "A1Bgr5",
        0x0D => "R32",
        0x0E => "R32F",
        0x0F => "RG16",
        0x10 => "RG16F",
        0x11 => "D24S8",
        0x16 => "R11G11B10F",
        0x19 => "Rgb10A2",
        0x1A => "Rgba8",
        0x1B => "A2Bgr10",
        0x1C => "D32S8",
        0x1D => "RG32",
        0x1E => "RG32F",
        0x1F => "Rgba16",
        0x20 => "Rgba16F",
        0x22 => "Rgba32",
        0x23 => "Rgba32F",
        0x31 => "Bc1",
        0x32 => "Bc2",
        0x33 => "Bc3",
        0x34 => "Bc4",
        0x35 => "Bc5",
        _ => null
    };
}
