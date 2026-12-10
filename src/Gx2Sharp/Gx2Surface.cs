namespace Gx2Sharp;

public sealed class Gx2Surface
{
    public SurfaceDim Dim = SurfaceDim.Dim2D;
    public uint Width, Height, Depth = 1, MipCount = 1;
    public SurfaceFormat Format;
    public AaMode Aa;
    public SurfaceUse Use = SurfaceUse.Texture;
    public uint ImageSize, ImagePtr, MipSize, MipPtr;
    public TileMode TileMode;
    public uint Swizzle, MipSwizzle, Alignment, Pitch;
    public uint[] MipOffsets = new uint[13];
    public uint ViewFirstMip, ViewMipCount = 1, ViewFirstSlice, ViewSliceCount = 1;
    public byte[] CompSel = [0, 1, 2, 3];
    public uint[] Regs = new uint[5];
    public byte[] Data = [];
    public byte[] MipData = [];

    public bool IsVolume => Dim == SurfaceDim.Dim3D;
    public int ArrayLength => IsVolume ? 1 : (int)Math.Max(1, Depth);
    public int LevelWidth(int level) => (int)Math.Max(1, Width >> level);
    public int LevelHeight(int level) => (int)Math.Max(1, Height >> level);
    public int LevelDepth(int level) => IsVolume ? (int)Math.Max(1, Depth >> level) : 1;
    public int SliceCount(int level) => IsVolume ? LevelDepth(level) : ArrayLength;
    public int LevelSize(int level) => Format.LinearSize((uint)LevelWidth(level), (uint)LevelHeight(level));
    public uint LevelSwizzle(int level) => level > 0 && MipSwizzle != 0 ? MipSwizzle : Swizzle;

    public SurfaceInfo GetInfo(int level) => AddrLib.GetSurfaceInfo(Format, Width, Height, Math.Max(1, Depth), Dim, TileMode, Aa, level);

    public SurfaceLayout GetLayout(int level) =>
        SurfaceLayout.From(Format, (uint)LevelWidth(level), (uint)LevelHeight(level), GetInfo(level), LevelSwizzle(level), Use, Aa);

    public int LevelOffset(int level)
    {
        if (level == 0) return 0;
        if (level == 1) return (int)(MipOffsets[0] - GetInfo(0).SurfSize);
        return (int)MipOffsets[level - 1];
    }

    public bool HasLevel(int level) => level == 0 ? Data.Length > 0 : level < MipCount && MipData.Length > 0 && level - 1 < MipOffsets.Length;

    ReadOnlySpan<byte> LevelSource(int level)
    {
        if (level == 0) return Data;
        int off = LevelOffset(level);
        return (uint)off <= (uint)MipData.Length ? MipData.AsSpan(off) : [];
    }

    public void Deswizzle(int slice, int level, Span<byte> dst) => Gx2Swizzle.Deswizzle(LevelSource(level), dst, GetLayout(level), (uint)slice);

    public byte[] Deswizzle(int slice = 0, int level = 0)
    {
        var dst = new byte[LevelSize(level)];
        Deswizzle(slice, level, dst);
        return dst;
    }

    public void Encode(int slice, int level, ReadOnlySpan<byte> src)
    {
        var buf = level == 0 ? Data.AsSpan() : MipData.AsSpan(LevelOffset(level));
        Gx2Swizzle.Swizzle(src, buf, GetLayout(level), (uint)slice);
    }

    public static Gx2Surface Create(SurfaceFormat format, uint width, uint height, uint mipCount = 1, TileMode tileMode = TileMode.Default,
        uint swizzle = 0, SurfaceDim dim = SurfaceDim.Dim2D, uint depth = 1, AaMode aa = AaMode.X1, SurfaceUse use = SurfaceUse.Texture)
    {
        if (tileMode == TileMode.Default) tileMode = AddrLib.GetDefaultTileMode(dim, width, height, depth, format, aa, use);
        var s = new Gx2Surface
        {
            Dim = dim, Width = width, Height = height, Depth = depth, MipCount = Math.Max(1, mipCount), Format = format, Aa = aa, Use = use,
            TileMode = tileMode, Swizzle = swizzle, ViewMipCount = Math.Max(1, mipCount), ViewSliceCount = dim == SurfaceDim.Dim3D ? 1 : depth
        };
        s.ComputeLayout();
        s.Data = new byte[s.ImageSize];
        s.MipData = new byte[s.MipSize];
        return s;
    }

    public void ComputeLayout()
    {
        var info0 = GetInfo(0);
        ImageSize = info0.SurfSize;
        Alignment = info0.BaseAlign;
        Pitch = info0.Pitch;
        MipOffsets = new uint[13];
        bool macro = IsMacroTiled(info0.TileMode);
        uint swizzleLevel = MipCount, offset = ImageSize, mipStart = 0;
        for (int level = 1; level < MipCount; level++)
        {
            var info = GetInfo(level);
            if (macro && !IsMacroTiled(info.TileMode))
            {
                macro = false;
                swizzleLevel = (uint)level;
                if (level > 1) offset += Swizzle & 0xFFFF;
            }
            offset = Align(offset, info.BaseAlign);
            if (level == 1)
            {
                MipOffsets[0] = offset;
                mipStart = offset;
            }
            else MipOffsets[level - 1] = offset - mipStart;
            offset += info.SurfSize;
        }
        MipSize = MipCount > 1 ? offset - mipStart : 0;
        if (IsMacroTiled(info0.TileMode)) Swizzle = (Swizzle & 0xFFFF) | (swizzleLevel << 16);
    }

    static bool IsMacroTiled(TileMode m) => m is >= TileMode.Tiled2DThin1 and <= TileMode.Tiled3BThick;

    static uint Align(uint x, uint a) => a <= 1 ? x : (x + a - 1) / a * a;
}
