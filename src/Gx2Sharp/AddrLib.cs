namespace Gx2Sharp;

public readonly record struct SurfaceInfo(
    uint Bpp, uint Pitch, uint Height, uint Depth, uint SurfSize, uint SliceSize, TileMode TileMode,
    uint BaseAlign, uint PitchAlign, uint HeightAlign, uint DepthAlign, uint PixelPitch, uint PixelHeight);

public static class AddrLib
{
    static ReadOnlySpan<byte> HwInfo =>
    [
        0x00, 0x00, 0x00, 0x01, 0x08, 0x03, 0x00, 0x01, 0x08, 0x01, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
        0x00, 0x00, 0x00, 0x01, 0x10, 0x07, 0x00, 0x00, 0x10, 0x03, 0x00, 0x01, 0x10, 0x03, 0x00, 0x01,
        0x10, 0x0B, 0x00, 0x01, 0x10, 0x01, 0x00, 0x01, 0x10, 0x03, 0x00, 0x01, 0x10, 0x03, 0x00, 0x01,
        0x10, 0x03, 0x00, 0x01, 0x20, 0x03, 0x00, 0x00, 0x20, 0x07, 0x00, 0x00, 0x20, 0x03, 0x00, 0x00,
        0x20, 0x03, 0x00, 0x01, 0x20, 0x05, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x20, 0x03, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x20, 0x03, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
        0x00, 0x00, 0x00, 0x01, 0x20, 0x0B, 0x00, 0x01, 0x20, 0x0B, 0x00, 0x01, 0x20, 0x0B, 0x00, 0x01,
        0x40, 0x05, 0x00, 0x00, 0x40, 0x03, 0x00, 0x00, 0x40, 0x03, 0x00, 0x00, 0x40, 0x03, 0x00, 0x00,
        0x40, 0x03, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x80, 0x03, 0x00, 0x00, 0x80, 0x03, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, 0x10, 0x01, 0x00, 0x00,
        0x10, 0x01, 0x00, 0x00, 0x20, 0x01, 0x00, 0x00, 0x20, 0x01, 0x00, 0x00, 0x20, 0x01, 0x00, 0x00,
        0x00, 0x01, 0x00, 0x01, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x60, 0x01, 0x00, 0x00,
        0x60, 0x01, 0x00, 0x00, 0x40, 0x01, 0x00, 0x01, 0x80, 0x01, 0x00, 0x01, 0x80, 0x01, 0x00, 0x01,
        0x40, 0x01, 0x00, 0x01, 0x80, 0x01, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
    ];

    static ReadOnlySpan<byte> ExInfo =>
    [
        0x00, 0x01, 0x01, 0x03, 0x08, 0x01, 0x01, 0x03, 0x08, 0x01, 0x01, 0x03, 0x08, 0x01, 0x01, 0x03,
        0x00, 0x01, 0x01, 0x03, 0x10, 0x01, 0x01, 0x03, 0x10, 0x01, 0x01, 0x03, 0x10, 0x01, 0x01, 0x03,
        0x10, 0x01, 0x01, 0x03, 0x10, 0x01, 0x01, 0x03, 0x10, 0x01, 0x01, 0x03, 0x10, 0x01, 0x01, 0x03,
        0x10, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03,
        0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03,
        0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03,
        0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03,
        0x40, 0x01, 0x01, 0x03, 0x40, 0x01, 0x01, 0x03, 0x40, 0x01, 0x01, 0x03, 0x40, 0x01, 0x01, 0x03,
        0x40, 0x01, 0x01, 0x03, 0x00, 0x01, 0x01, 0x03, 0x80, 0x01, 0x01, 0x03, 0x80, 0x01, 0x01, 0x03,
        0x00, 0x01, 0x01, 0x03, 0x01, 0x08, 0x01, 0x05, 0x01, 0x08, 0x01, 0x06, 0x10, 0x01, 0x01, 0x07,
        0x10, 0x01, 0x01, 0x08, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03, 0x20, 0x01, 0x01, 0x03,
        0x18, 0x03, 0x01, 0x04, 0x30, 0x03, 0x01, 0x04, 0x30, 0x03, 0x01, 0x04, 0x60, 0x03, 0x01, 0x04,
        0x60, 0x03, 0x01, 0x04, 0x40, 0x04, 0x04, 0x09, 0x80, 0x04, 0x04, 0x0A, 0x80, 0x04, 0x04, 0x0B,
        0x40, 0x04, 0x04, 0x0C, 0x40, 0x04, 0x04, 0x0D, 0x40, 0x04, 0x04, 0x0D, 0x40, 0x04, 0x04, 0x0D,
        0x00, 0x01, 0x01, 0x03, 0x00, 0x01, 0x01, 0x03, 0x00, 0x01, 0x01, 0x03, 0x00, 0x01, 0x01, 0x03,
        0x00, 0x01, 0x01, 0x03, 0x00, 0x01, 0x01, 0x03, 0x40, 0x01, 0x01, 0x03, 0x00, 0x01, 0x01, 0x03,
    ];

    const uint FlagCube = 1 << 4, FlagVolume = 1 << 5, FlagNoBankSwap = 1 << 6, FlagLinearRgb = 1 << 9, FlagPow2Pad = 1 << 12, FlagDepth = 1 << 1, FlagPitch32 = 1 << 13;

    struct In
    {
        public uint TileMode, Format, Bpp, NumSamples, Width, Height, NumSlices, MipLevel, Flags;
    }

    struct Out
    {
        public uint Pitch, Height, Depth, SurfSize, TileMode, BaseAlign, PitchAlign, HeightAlign, DepthAlign, PixelPitch, PixelHeight;
    }

    public static uint BitsPerElement(SurfaceFormat f) => HwInfo[(int)(f.HwFormat() * 4)];

    public static SurfaceInfo GetSurfaceInfo(SurfaceFormat format, uint width, uint height, uint depth, SurfaceDim dim, TileMode tileMode, AaMode aa = AaMode.X1, int level = 0)
    {
        uint hw = format.HwFormat();
        uint numSamples = 1u << (int)aa;
        if (tileMode == TileMode.LinearSpecial)
        {
            uint blk = format.IsBlockCompressed() ? 4u : 1u;
            uint bpp = HwInfo[(int)hw * 4];
            uint w = ~(blk - 1) & (Math.Max(1, width >> level) + blk - 1);
            var (h, d) = dim switch
            {
                SurfaceDim.Dim1D => (1u, 1u),
                SurfaceDim.Dim3D => (Math.Max(1, height >> level), Math.Max(1, depth >> level)),
                SurfaceDim.DimCube => (Math.Max(1, height >> level), Math.Max(6, depth)),
                SurfaceDim.Dim1DArray => (1u, depth),
                SurfaceDim.Dim2DArray or SurfaceDim.Dim2DMsaaArray => (Math.Max(1, height >> level), depth),
                _ => (Math.Max(1, height >> level), 1u)
            };
            uint pixelHeight = ~(blk - 1) & (h + blk - 1);
            h = pixelHeight / blk;
            uint pitch = w / blk;
            uint size = bpp * numSamples * d * h * pitch >> 3;
            return new SurfaceInfo(bpp, pitch, h, d, size, dim == SurfaceDim.Dim3D ? size : size / Math.Max(1, d), TileMode.LinearSpecial, 1, 1, 1, 1, w, pixelHeight);
        }

        var i = new In
        {
            TileMode = (uint)tileMode & 0xF, Format = hw, Bpp = HwInfo[(int)hw * 4], NumSamples = numSamples,
            Width = Math.Max(1, width >> level), MipLevel = (uint)level
        };
        switch (dim)
        {
            case SurfaceDim.Dim1D: i.Height = 1; i.NumSlices = 1; break;
            case SurfaceDim.Dim3D: i.Height = Math.Max(1, height >> level); i.NumSlices = Math.Max(1, depth >> level); i.Flags |= FlagVolume; break;
            case SurfaceDim.DimCube: i.Height = Math.Max(1, height >> level); i.NumSlices = Math.Max(6, depth); i.Flags |= FlagCube; break;
            case SurfaceDim.Dim1DArray: i.Height = 1; i.NumSlices = depth; break;
            case SurfaceDim.Dim2DArray or SurfaceDim.Dim2DMsaaArray: i.Height = Math.Max(1, height >> level); i.NumSlices = depth; break;
            default: i.Height = Math.Max(1, height >> level); i.NumSlices = 1; break;
        }
        if (level == 0) i.Flags |= FlagPow2Pad;

        if (i.Bpp > 0x80) throw new NotSupportedException($"Unsupported surface format 0x{(uint)format:X}.");
        ComputeMipLevel(ref i);
        uint w0 = i.Width, h0 = i.Height, bpp0 = i.Bpp, expandX = 1, expandY = 1, elemMode = 0;
        if (i.Format != 0)
        {
            int e = (int)i.Format * 4;
            bpp0 = ExInfo[e]; expandX = ExInfo[e + 1]; expandY = ExInfo[e + 2]; elemMode = ExInfo[e + 3];
            if (elemMode == 4 && expandX == 3 && i.TileMode == 1) i.Flags |= FlagLinearRgb;
            AdjustSurfaceInfo(ref i, elemMode, expandX, expandY, bpp0, w0, h0);
        }
        else if (i.Bpp != 0)
        {
            i.Width = Math.Max(1, i.Width);
            i.Height = Math.Max(1, i.Height);
        }
        else throw new NotSupportedException($"Unsupported surface format 0x{(uint)format:X}.");

        var o = ComputeSurfaceInfoEx(ref i);
        o.PixelPitch = o.Pitch;
        o.PixelHeight = o.Height;
        if (i.Format != 0 && ((i.Flags & FlagLinearRgb) == 0 || i.MipLevel == 0))
            RestoreSurfaceInfo(ref o, elemMode, expandX, expandY);

        uint sliceSize = (i.Flags & FlagVolume) != 0 ? o.SurfSize : o.SurfSize / o.Depth;
        return new SurfaceInfo(i.Bpp, o.Pitch, o.Height, o.Depth, o.SurfSize, sliceSize, o.TileMode == 0 ? TileMode.LinearSpecial : (TileMode)o.TileMode,
            o.BaseAlign, o.PitchAlign, o.HeightAlign, o.DepthAlign, o.PixelPitch, o.PixelHeight);
    }

    public static TileMode GetDefaultTileMode(SurfaceDim dim, uint width, uint height, uint depth, SurfaceFormat format, AaMode aa, SurfaceUse use)
    {
        if (dim == SurfaceDim.Dim1D && aa == AaMode.X1 && (use & SurfaceUse.DepthBuffer) == 0) return TileMode.LinearAligned;
        var tm = dim != SurfaceDim.Dim3D || (use & SurfaceUse.ColorBuffer) != 0 ? TileMode.Tiled2DThin1 : TileMode.Tiled2DThick;
        var info = GetSurfaceInfo(format, width, height, depth, dim, tm, aa);
        if (width < info.PitchAlign && height < info.HeightAlign)
            tm = tm == TileMode.Tiled2DThick ? TileMode.Tiled1DThick : TileMode.Tiled1DThin1;
        return tm;
    }

    static uint NextPow2(uint dim)
    {
        if (dim >= 0x7FFFFFFF) return 0x80000000;
        uint n = 1;
        while (n < dim) n <<= 1;
        return n;
    }

    static uint PowTwoAlign(uint x, uint align) => ~(align - 1) & (x + align - 1);

    internal static uint Thickness(uint tileMode) => tileMode switch
    {
        3 or 7 or 11 or 13 or 15 => 4,
        16 or 17 => 8,
        _ => 1
    };

    internal static bool IsThickMacroTiled(uint tileMode) => tileMode is 7 or 11 or 13 or 15;
    internal static bool IsBankSwapped(uint tileMode) => tileMode is 8 or 9 or 10 or 11 or 14 or 15;
    internal static uint MacroTileAspectRatio(uint tileMode) => tileMode switch { 5 or 9 => 2, 6 or 10 => 4, _ => 1 };
    internal static uint Rotation(uint tileMode) => tileMode switch { >= 4 and <= 11 => 2, >= 12 and <= 15 => 1, _ => 0 };
    static uint ToNonBankSwapped(uint tileMode) => tileMode switch { 8 => 4, 9 => 5, 10 => 6, 11 => 7, 14 => 12, 15 => 13, _ => tileMode };

    static void ComputeMipLevel(ref In i)
    {
        bool bc = i.Format is >= 49 and <= 55;
        if (bc && (i.MipLevel == 0 || (i.Flags & FlagPow2Pad) != 0))
        {
            i.Width = PowTwoAlign(i.Width, 4);
            i.Height = PowTwoAlign(i.Height, 4);
        }
        if (bc)
        {
            if (i.MipLevel != 0)
            {
                uint w = i.Width, h = i.Height, s = i.NumSlices;
                if ((i.Flags & FlagPow2Pad) != 0)
                {
                    w = Math.Max(1, w >> (int)i.MipLevel);
                    h = Math.Max(1, h >> (int)i.MipLevel);
                    if ((i.Flags & FlagCube) == 0) s >>= (int)i.MipLevel;
                    s = Math.Max(1, s);
                }
                i.Width = NextPow2(w);
                i.Height = NextPow2(h);
                i.NumSlices = s;
            }
            return;
        }
        if (i.MipLevel != 0 && (i.Flags & FlagPow2Pad) != 0)
        {
            uint w = Math.Max(1, i.Width >> (int)i.MipLevel), h = Math.Max(1, i.Height >> (int)i.MipLevel), s = Math.Max(1, i.NumSlices);
            if ((i.Flags & FlagCube) == 0) s = Math.Max(1, s >> (int)i.MipLevel);
            if (i.Format != 47 && i.Format != 48)
            {
                w = NextPow2(w);
                h = NextPow2(h);
                s = NextPow2(s);
            }
            i.Width = w;
            i.Height = h;
            i.NumSlices = s;
        }
    }

    static void AdjustSurfaceInfo(ref In i, uint elemMode, uint expandX, uint expandY, uint bpp, uint width, uint height)
    {
        bool bcn = elemMode is >= 9 and <= 13 && bpp != 0;
        if (width != 0 && height != 0 && (expandX > 1 || expandY > 1))
        {
            uint w, h;
            if (elemMode == 4) { w = expandX * width; h = expandY * height; }
            else if (bcn) { w = width / expandX; h = height / expandY; }
            else { w = (width + expandX - 1) / expandX; h = (height + expandY - 1) / expandY; }
            i.Width = Math.Max(1, w);
            i.Height = Math.Max(1, h);
        }
        if (bpp != 0)
            i.Bpp = elemMode switch
            {
                4 => bpp / expandX / expandY,
                5 or 6 => expandY * expandX * bpp,
                9 or 12 => 64,
                10 or 11 or 13 => 128,
                _ => bpp
            };
    }

    static void RestoreSurfaceInfo(ref Out o, uint elemMode, uint expandX, uint expandY)
    {
        if (o.PixelPitch == 0 || o.PixelHeight == 0) return;
        uint w = o.PixelPitch, h = o.PixelHeight;
        if (expandX > 1 || expandY > 1)
        {
            if (elemMode == 4) { w /= expandX; h /= expandY; }
            else { w *= expandX; h *= expandY; }
        }
        o.PixelPitch = Math.Max(1, w);
        o.PixelHeight = Math.Max(1, h);
    }

    static Out ComputeSurfaceInfoEx(ref In i)
    {
        uint tileMode = i.TileMode, bpp = i.Bpp, numSamples = Math.Max(1, i.NumSamples), flags = i.Flags, padDims = 0;
        uint baseTileMode = tileMode;
        if ((flags & FlagCube) != 0 && i.MipLevel == 0) padDims = 2;
        tileMode = (flags & FlagNoBankSwap) != 0
            ? ToNonBankSwapped(tileMode)
            : MipLevelTileMode(tileMode, bpp, i.MipLevel, i.Width, i.Height, i.NumSlices, numSamples, (flags & FlagDepth) != 0, false);

        return tileMode switch
        {
            0 or 1 => InfoLinear(tileMode, bpp, numSamples, i.Width, i.Height, i.NumSlices, i.MipLevel, padDims, flags),
            2 or 3 => InfoMicroTiled(tileMode, bpp, numSamples, i.Width, i.Height, i.NumSlices, i.MipLevel, padDims, flags),
            _ => InfoMacroTiled(tileMode, baseTileMode, bpp, numSamples, i.Width, i.Height, i.NumSlices, i.MipLevel, padDims, flags)
        };
    }

    static uint TileSlices(uint tileMode, uint bpp, uint numSamples)
    {
        uint bytesPerSample = ((bpp << 6) + 7) >> 3;
        if (Thickness(tileMode) > 1) numSamples = 4;
        if (bytesPerSample == 0) return 1;
        uint samplesPerTile = 2048 / bytesPerSample;
        return samplesPerTile < numSamples ? Math.Max(1, numSamples / samplesPerTile) : 1;
    }

    static uint MipLevelTileMode(uint baseTileMode, uint bpp, uint level, uint width, uint height, uint numSlices, uint numSamples, bool isDepth, bool noRecursive)
    {
        uint expTileMode;
        if (baseTileMode == 2 && numSamples > 1) expTileMode = 4;
        else if (baseTileMode == 3)
        {
            expTileMode = baseTileMode;
            if (numSamples > 1 || isDepth) expTileMode = 2;
            if (numSamples is 2 or 4) expTileMode = 7;
        }
        else expTileMode = baseTileMode;

        if (noRecursive || level == 0) return expTileMode;

        if (bpp is 24 or 48 or 96) bpp /= 3;
        uint w = NextPow2(width), h = NextPow2(height), s = NextPow2(numSlices);
        expTileMode = ToNonBankSwapped(expTileMode);
        uint microTileBytes = (numSamples * bpp * (Thickness(expTileMode) << 6) + 7) >> 3;
        uint widthAlignFactor = microTileBytes < 256 ? Math.Max(1, 256 / microTileBytes) : 1;
        uint mtw = 32, mth = 16;
        switch (expTileMode)
        {
            case 4 or 12:
                if (w < widthAlignFactor * mtw || h < mth) expTileMode = 2;
                break;
            case 5:
                if (w < widthAlignFactor * 16 || h < 32) expTileMode = 2;
                break;
            case 6:
                if (w < widthAlignFactor * 8 || h < 64) expTileMode = 2;
                break;
            case 7 or 13:
                if (w < widthAlignFactor * mtw || h < mth) expTileMode = 3;
                break;
        }
        if (s < 4)
            expTileMode = expTileMode switch { 3 => 2, 7 => 4, 13 => 12, _ => expTileMode };
        return MipLevelTileMode(expTileMode, bpp, level, w, h, s, numSamples, isDepth, true);
    }

    static void PadDimensions(uint tileMode, uint padDims, bool cube, uint pitchAlign, uint heightAlign, uint sliceAlign, ref uint pitch, ref uint height, ref uint slices)
    {
        uint thickness = Thickness(tileMode);
        if (padDims == 0) padDims = 3;
        pitch = (pitchAlign & (pitchAlign - 1)) == 0 ? PowTwoAlign(pitch, pitchAlign) : (pitch + pitchAlign - 1) / pitchAlign * pitchAlign;
        if (padDims > 1) height = PowTwoAlign(height, heightAlign);
        if (padDims > 2 || thickness > 1)
        {
            if (cube) slices = NextPow2(slices);
            if (thickness > 1) slices = PowTwoAlign(slices, sliceAlign);
        }
    }

    static uint AdjustPitchAlignment(uint flags, uint pitchAlign) => (flags & FlagPitch32) != 0 ? PowTwoAlign(pitchAlign, 0x20) : pitchAlign;

    static void MipExpand(uint mipLevel, uint flags, uint numSlices, ref uint pitch, ref uint height, ref uint slices, ref uint padDims)
    {
        if (mipLevel == 0) return;
        pitch = NextPow2(pitch);
        height = NextPow2(height);
        if ((flags & FlagCube) != 0)
        {
            slices = numSlices;
            padDims = numSlices <= 1 ? 2u : 0u;
        }
        else slices = NextPow2(numSlices);
    }

    static Out InfoLinear(uint tileMode, uint bpp, uint numSamples, uint pitch, uint height, uint numSlices, uint mipLevel, uint padDims, uint flags)
    {
        uint ep = pitch, eh = height, es = numSlices, thickness = Thickness(tileMode);
        uint baseAlign, pitchAlign, heightAlign = 1;
        if (tileMode == 0) { baseAlign = 1; pitchAlign = bpp != 1 ? 1u : 8u; }
        else if (tileMode == 1) { baseAlign = 256; pitchAlign = Math.Max(0x40, 2048 / bpp); }
        else { baseAlign = 1; pitchAlign = 1; }
        pitchAlign = AdjustPitchAlignment(flags, pitchAlign);

        bool rgb = (flags & FlagLinearRgb) != 0 && mipLevel == 0;
        if (rgb) ep = NextPow2(ep / 3);
        MipExpand(mipLevel, flags, numSlices, ref ep, ref eh, ref es, ref padDims);
        PadDimensions(tileMode, padDims, (flags & FlagCube) != 0, pitchAlign, heightAlign, thickness, ref ep, ref eh, ref es);
        if (rgb) ep *= 3;

        uint slices = es * numSamples / thickness;
        return new Out
        {
            Pitch = ep, Height = eh, Depth = es, SurfSize = (eh * ep * slices * bpp * numSamples + 7) / 8, TileMode = tileMode,
            BaseAlign = baseAlign, PitchAlign = pitchAlign, HeightAlign = heightAlign, DepthAlign = thickness
        };
    }

    static Out InfoMicroTiled(uint tileMode, uint bpp, uint numSamples, uint pitch, uint height, uint numSlices, uint mipLevel, uint padDims, uint flags)
    {
        uint ep = pitch, eh = height, es = numSlices, expTileMode = tileMode, thickness = Thickness(tileMode);
        if (mipLevel != 0)
        {
            MipExpand(mipLevel, flags, numSlices, ref ep, ref eh, ref es, ref padDims);
            if (expTileMode == 3 && es < 4)
            {
                expTileMode = 2;
                thickness = 1;
            }
        }
        uint b = bpp is 24 or 48 or 96 ? bpp / 3 : bpp;
        uint pitchAlign = AdjustPitchAlignment(flags, Math.Max(8, 256 / b / numSamples / Thickness(expTileMode)));
        const uint baseAlign = 256, heightAlign = 8;
        PadDimensions(expTileMode, padDims, (flags & FlagCube) != 0, pitchAlign, heightAlign, thickness, ref ep, ref eh, ref es);
        return new Out
        {
            Pitch = ep, Height = eh, Depth = es, SurfSize = (eh * ep * es * bpp * numSamples + 7) / 8, TileMode = expTileMode,
            BaseAlign = baseAlign, PitchAlign = pitchAlign, HeightAlign = heightAlign, DepthAlign = thickness
        };
    }

    static (uint BaseAlign, uint PitchAlign, uint HeightAlign) AlignmentsMacroTiled(uint tileMode, uint bpp, uint flags, uint numSamples)
    {
        uint aspect = MacroTileAspectRatio(tileMode), thickness = Thickness(tileMode);
        bpp = bpp switch { 24 or 48 or 96 => bpp / 3, 3 => 1, _ => bpp };
        uint mtw = 32 / aspect, mth = aspect * 16;
        uint pitchAlign = AdjustPitchAlignment(flags, Math.Max(mtw, mtw * (256 / bpp / (8 * thickness) / numSamples)));
        uint heightAlign = mth;
        uint macroTileBytes = numSamples * ((bpp * mth * mtw + 7) >> 3);
        uint baseAlign = thickness == 1
            ? Math.Max(macroTileBytes, (numSamples * heightAlign * bpp * pitchAlign + 7) >> 3)
            : Math.Max(256, (4 * heightAlign * bpp * pitchAlign + 7) >> 3);
        uint microTileBytes = (thickness * numSamples * (bpp << 6) + 7) >> 3;
        baseAlign /= microTileBytes < 2048 ? 1 : microTileBytes / 2048;
        return (baseAlign, pitchAlign, heightAlign);
    }

    internal static uint BankSwappedWidth(uint tileMode, uint bpp, uint numSamples, uint pitch)
    {
        if (!IsBankSwapped(tileMode)) return 0;
        uint bytesPerSample = 8 * bpp;
        uint slicesPerTile = bytesPerSample != 0 ? Math.Max(1, numSamples / (2048 / bytesPerSample)) : 1;
        if (IsThickMacroTiled(tileMode)) numSamples = 4;
        uint bytesPerTileSlice = numSamples * bytesPerSample / slicesPerTile;
        uint factor = MacroTileAspectRatio(tileMode);
        uint swapWidth = Math.Max(1, 128 / bpp) * 32;
        uint heightBytes = numSamples * factor * bpp * 2 / slicesPerTile;
        uint swapMax = 0x4000 / heightBytes, swapMin = 256 / bytesPerTileSlice;
        uint width = Math.Min(swapMax, Math.Max(swapMin, swapWidth));
        while (width >= 2 * pitch) width >>= 1;
        return width;
    }

    static Out InfoMacroTiled(uint tileMode, uint baseTileMode, uint bpp, uint numSamples, uint pitch, uint height, uint numSlices, uint mipLevel, uint padDims, uint flags)
    {
        uint ep = pitch, eh = height, es = numSlices, expTileMode = tileMode, thickness = Thickness(tileMode);
        bool cube = (flags & FlagCube) != 0;
        if (mipLevel != 0)
        {
            MipExpand(mipLevel, flags, numSlices, ref ep, ref eh, ref es, ref padDims);
            if (expTileMode == 7 && es < 4)
            {
                expTileMode = 4;
                thickness = 1;
            }
        }

        if (tileMode != baseTileMode && mipLevel != 0 && IsThickMacroTiled(baseTileMode) && !IsThickMacroTiled(tileMode))
        {
            var (_, pa, ha) = AlignmentsMacroTiled(baseTileMode, bpp, flags, numSamples);
            if (ep < pa * Math.Max(1, 32 / bpp) || eh < ha)
                return InfoMicroTiled(2, bpp, numSamples, pitch, height, numSlices, mipLevel, padDims, flags);
        }

        var (baseAlign, pitchAlign, heightAlign) = AlignmentsMacroTiled(tileMode, bpp, flags, numSamples);
        pitchAlign = Math.Max(pitchAlign, BankSwappedWidth(tileMode, bpp, numSamples, pitch));
        PadDimensions(tileMode, padDims, cube, pitchAlign, heightAlign, thickness, ref ep, ref eh, ref es);
        return new Out
        {
            Pitch = ep, Height = eh, Depth = es, SurfSize = (eh * ep * es * bpp * numSamples + 7) / 8, TileMode = expTileMode,
            BaseAlign = baseAlign, PitchAlign = pitchAlign, HeightAlign = heightAlign, DepthAlign = thickness
        };
    }
}
