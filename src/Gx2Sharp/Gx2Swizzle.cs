using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Gx2Sharp;

public readonly record struct SurfaceLayout(
    uint Width, uint Height, uint Bpp, uint Pitch, uint PaddedHeight, uint NumSlices, TileMode TileMode, uint Swizzle,
    bool IsDepth = false, AaMode Aa = AaMode.X1)
{
    public static SurfaceLayout From(SurfaceFormat format, uint width, uint height, in SurfaceInfo info, uint swizzle, SurfaceUse use = SurfaceUse.Texture, AaMode aa = AaMode.X1)
    {
        uint b = format.BlockSize();
        return new SurfaceLayout((width + b - 1) / b, (height + b - 1) / b, info.Bpp, info.Pitch, info.Height, info.Depth, info.TileMode, swizzle,
            (use & SurfaceUse.DepthBuffer) != 0, aa);
    }

    public int LinearSize => (int)(Width * Height * (Bpp / 8));
}

public static class Gx2Swizzle
{
    [StructLayout(LayoutKind.Sequential, Size = 3)] struct B3;
    [StructLayout(LayoutKind.Sequential, Size = 6)] struct B6;
    [StructLayout(LayoutKind.Sequential, Size = 12)] struct B12;

    static ReadOnlySpan<byte> BankSwapOrder => [0, 1, 3, 2];

    public static void Deswizzle(ReadOnlySpan<byte> tiled, Span<byte> linear, in SurfaceLayout l, uint slice = 0, uint sample = 0) =>
        Run(ref MemoryMarshal.GetReference(tiled), (nuint)tiled.Length, ref MemoryMarshal.GetReference(linear), (nuint)linear.Length, l, slice, sample, false);

    public static void Swizzle(ReadOnlySpan<byte> linear, Span<byte> tiled, in SurfaceLayout l, uint slice = 0, uint sample = 0) =>
        Run(ref MemoryMarshal.GetReference(tiled), (nuint)tiled.Length, ref MemoryMarshal.GetReference(linear), (nuint)linear.Length, l, slice, sample, true);

    public static byte[] Deswizzle(ReadOnlySpan<byte> tiled, in SurfaceLayout l, uint slice = 0, uint sample = 0)
    {
        var r = GC.AllocateUninitializedArray<byte>(l.LinearSize);
        Deswizzle(tiled, r, l, slice, sample);
        return r;
    }

    static void Run(ref byte t, nuint tLen, ref byte lin, nuint lLen, in SurfaceLayout l, uint slice, uint sample, bool swz)
    {
        switch (l.Bpp / 8)
        {
            case 1: Run<byte>(ref t, tLen, ref lin, lLen, l, slice, sample, swz); break;
            case 2: Run<ushort>(ref t, tLen, ref lin, lLen, l, slice, sample, swz); break;
            case 3: Run<B3>(ref t, tLen, ref lin, lLen, l, slice, sample, swz); break;
            case 4: Run<uint>(ref t, tLen, ref lin, lLen, l, slice, sample, swz); break;
            case 6: Run<B6>(ref t, tLen, ref lin, lLen, l, slice, sample, swz); break;
            case 8: Run<ulong>(ref t, tLen, ref lin, lLen, l, slice, sample, swz); break;
            case 12: Run<B12>(ref t, tLen, ref lin, lLen, l, slice, sample, swz); break;
            case 16: Run<UInt128>(ref t, tLen, ref lin, lLen, l, slice, sample, swz); break;
            default: throw new NotSupportedException($"Unsupported element size {l.Bpp} bits.");
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void Copy<T>(ref byte t, nuint tLen, ref byte lin, nuint lLen, nuint addr, nuint li, bool swz) where T : unmanaged
    {
        nuint n = (nuint)Unsafe.SizeOf<T>();
        if (li + n > lLen) return;
        if (addr + n > tLen)
        {
            if (!swz) Unsafe.WriteUnaligned(ref Unsafe.Add(ref lin, li), default(T));
            return;
        }
        if (swz) Unsafe.WriteUnaligned(ref Unsafe.Add(ref t, addr), Unsafe.ReadUnaligned<T>(ref Unsafe.Add(ref lin, li)));
        else Unsafe.WriteUnaligned(ref Unsafe.Add(ref lin, li), Unsafe.ReadUnaligned<T>(ref Unsafe.Add(ref t, addr)));
    }

    static uint AddrTileMode(TileMode m) => m switch
    {
        TileMode.LinearSpecial => 0,
        TileMode.Default => throw new ArgumentException("Resolve TileMode.Default with AddrLib.GetDefaultTileMode first."),
        _ => (uint)m
    };

    static void Run<T>(ref byte t, nuint tLen, ref byte lin, nuint lLen, in SurfaceLayout l, uint slice, uint sample, bool swz) where T : unmanaged
    {
        uint tm = AddrTileMode(l.TileMode), w = l.Width, h = l.Height, bpe = (uint)Unsafe.SizeOf<T>();
        if (l.Aa != AaMode.X1)
        {
            for (uint y = 0; y < h; y++)
                for (uint x = 0; x < w; x++)
                    Copy<T>(ref t, tLen, ref lin, lLen, (nuint)ComputeAddress(l, x, y, slice, sample), (nuint)((y * w + x) * bpe), swz);
            return;
        }

        if (tm <= 1)
        {
            ulong sliceOffset = (ulong)l.Pitch * l.PaddedHeight * slice;
            nuint rowBytes = w * bpe;
            for (uint y = 0; y < h; y++)
            {
                nuint addr = (nuint)((y * (ulong)l.Pitch + sliceOffset) * bpe), li = y * rowBytes;
                if (addr + rowBytes <= tLen && li + rowBytes <= lLen)
                {
                    if (swz) Unsafe.CopyBlockUnaligned(ref Unsafe.Add(ref t, addr), ref Unsafe.Add(ref lin, li), (uint)rowBytes);
                    else Unsafe.CopyBlockUnaligned(ref Unsafe.Add(ref lin, li), ref Unsafe.Add(ref t, addr), (uint)rowBytes);
                }
                else
                    for (uint x = 0; x < w; x++)
                        Copy<T>(ref t, tLen, ref lin, lLen, addr + x * bpe, li + x * bpe, swz);
            }
            return;
        }

        uint bits = l.Bpp, thick = AddrLib.Thickness(tm);
        Span<uint> elem = stackalloc uint[64];
        for (uint i = 0; i < 64; i++)
            elem[(int)i] = (bits * PixelIndex(i & 7, i >> 3, slice, bits, thick, l.IsDepth) + 7) / 8;
        uint tilesX = (w + 7) / 8, tilesY = (h + 7) / 8;

        if (tm <= 3)
        {
            ulong microTileBytes = (64 * thick * bits + 7) / 8;
            ulong sliceBytes = ((ulong)l.Pitch * l.PaddedHeight * thick * bits + 7) / 8;
            ulong sliceOffset = slice / thick * sliceBytes;
            uint tilesPerRow = l.Pitch >> 3;
            for (uint ty = 0; ty < tilesY; ty++)
                for (uint tx = 0; tx < tilesX; tx++)
                {
                    ulong b = microTileBytes * (tx + ty * tilesPerRow) + sliceOffset;
                    uint x0 = tx * 8, y0 = ty * 8, xe = Math.Min(8, w - x0), ye = Math.Min(8, h - y0);
                    for (uint py = 0; py < ye; py++)
                    {
                        nuint li = ((y0 + py) * w + x0) * bpe;
                        for (uint px = 0; px < xe; px++, li += bpe)
                            Copy<T>(ref t, tLen, ref lin, lLen, (nuint)(b + elem[(int)(py * 8 + px)]), li, swz);
                    }
                }
            return;
        }

        uint pipeSwizzle = (l.Swizzle >> 8) & 1, bankSwizzle = (l.Swizzle >> 9) & 3;
        uint sliceIn = AddrLib.IsThickMacroTiled(tm) ? slice >> 2 : slice;
        uint xorv = pipeSwizzle + 2 * bankSwizzle + sliceIn * AddrLib.Rotation(tm);
        ulong sliceBytesM = ((ulong)l.PaddedHeight * l.Pitch * thick * bits + 7) / 8;
        ulong sliceOffsetM = sliceBytesM * (slice / thick);
        var (mtp, mth) = MacroTileDims(tm);
        uint mtpr = l.Pitch / mtp;
        ulong macroTileBytes = ((ulong)thick * bits * mth * mtp + 7) / 8;
        uint bankSwapWidth = AddrLib.IsBankSwapped(tm) ? AddrLib.BankSwappedWidth(tm, bits, 1, l.Pitch) : 0;

        for (uint ty = 0; ty < tilesY; ty++)
            for (uint tx = 0; tx < tilesX; tx++)
            {
                uint x0 = tx * 8, y0 = ty * 8;
                uint pipe = ((y0 >> 3) ^ (x0 >> 3)) & 1;
                uint bank = (((y0 >> 5) ^ (x0 >> 3)) & 1) | (2 * (((y0 >> 4) ^ (x0 >> 4)) & 1));
                uint bp = ((pipe + 2 * bank) ^ xorv) % 8;
                pipe = bp % 2;
                bank = bp / 2;
                uint mtx = x0 / mtp, mty = y0 / mth;
                if (bankSwapWidth != 0) bank ^= BankSwapOrder[(int)(mtp * mtx / bankSwapWidth & 3)];
                ulong b = ((mtx + (ulong)mtpr * mty) * macroTileBytes + sliceOffsetM) >> 3;
                ulong hi = (bank << 9) | (pipe << 8);
                uint xe = Math.Min(8, w - x0), ye = Math.Min(8, h - y0);
                for (uint py = 0; py < ye; py++)
                {
                    nuint li = ((y0 + py) * w + x0) * bpe;
                    for (uint px = 0; px < xe; px++, li += bpe)
                    {
                        ulong tot = elem[(int)(py * 8 + px)] + b;
                        Copy<T>(ref t, tLen, ref lin, lLen, (nuint)(hi | (tot & 255) | ((tot & ~255UL) << 3)), li, swz);
                    }
                }
            }
    }

    static (uint Pitch, uint Height) MacroTileDims(uint tm) => tm switch { 5 or 9 => (16, 32), 6 or 10 => (8, 64), _ => (32, 16) };

    static uint PixelIndex(uint x, uint y, uint z, uint bpp, uint thickness, bool isDepth)
    {
        uint b0, b1, b2, b3, b4, b5;
        if (isDepth)
        {
            b0 = x & 1; b1 = y & 1; b2 = (x & 2) >> 1; b3 = (y & 2) >> 1; b4 = (x & 4) >> 2; b5 = (y & 4) >> 2;
        }
        else
            switch (bpp)
            {
                case 8: b0 = x & 1; b1 = (x & 2) >> 1; b2 = (x & 4) >> 2; b3 = (y & 2) >> 1; b4 = y & 1; b5 = (y & 4) >> 2; break;
                case 16: b0 = x & 1; b1 = (x & 2) >> 1; b2 = (x & 4) >> 2; b3 = y & 1; b4 = (y & 2) >> 1; b5 = (y & 4) >> 2; break;
                case 64: b0 = x & 1; b1 = y & 1; b2 = (x & 2) >> 1; b3 = (x & 4) >> 2; b4 = (y & 2) >> 1; b5 = (y & 4) >> 2; break;
                case 128: b0 = y & 1; b1 = x & 1; b2 = (x & 2) >> 1; b3 = (x & 4) >> 2; b4 = (y & 2) >> 1; b5 = (y & 4) >> 2; break;
                default: b0 = x & 1; b1 = (x & 2) >> 1; b2 = y & 1; b3 = (x & 4) >> 2; b4 = (y & 2) >> 1; b5 = (y & 4) >> 2; break;
            }
        uint b6 = 0, b7 = 0, b8 = 0;
        if (thickness > 1) { b6 = z & 1; b7 = (z & 2) >> 1; }
        if (thickness == 8) b8 = (z & 4) >> 2;
        return (b8 << 8) | (b7 << 7) | (b6 << 6) | (b5 << 5) | (b4 << 4) | (b3 << 3) | (b2 << 2) | (b1 << 1) | b0;
    }

    public static ulong ComputeAddress(in SurfaceLayout l, uint x, uint y, uint slice, uint sample)
    {
        uint tm = AddrTileMode(l.TileMode), bpp = l.Bpp, pitch = l.Pitch, height = l.PaddedHeight, numSamples = 1u << (int)l.Aa;
        if (tm <= 1)
            return (y * (ulong)pitch + x + (ulong)pitch * height * (slice + sample * l.NumSlices)) * (bpp / 8);
        if (tm <= 3)
        {
            uint mt = tm == 3 ? 4u : 1u;
            ulong mtBytes = (64 * mt * bpp + 7) / 8;
            ulong mtOffset = mtBytes * ((x >> 3) + (y >> 3) * (pitch >> 3));
            ulong mtSliceBytes = ((ulong)pitch * height * mt * bpp + 7) / 8;
            return ((bpp * PixelIndex(x, y, slice, bpp, AddrLib.Thickness(tm), l.IsDepth)) >> 3) + mtOffset + slice / mt * mtSliceBytes;
        }

        uint thick = AddrLib.Thickness(tm);
        uint microTileBits = numSamples * bpp * (thick * 64), microTileBytes = (microTileBits + 7) / 8;
        uint pixelIndex = PixelIndex(x, y, slice, bpp, thick, l.IsDepth);
        uint bytesPerSample = microTileBytes / numSamples;
        uint elemOffset = l.IsDepth ? bpp * sample + numSamples * bpp * pixelIndex : sample * (microTileBits / numSamples) + bpp * pixelIndex;
        uint numSampleSplits = 1, sampleSlice = 0;
        if (numSamples > 1 && microTileBytes > 2048)
        {
            uint samplesPerSlice = 2048 / bytesPerSample;
            numSampleSplits = numSamples / samplesPerSlice;
            numSamples = samplesPerSlice;
            uint tileSliceBits = microTileBits / numSampleSplits;
            sampleSlice = elemOffset / tileSliceBits;
            elemOffset %= tileSliceBits;
        }
        elemOffset = (elemOffset + 7) / 8;

        uint pipe = ((y >> 3) ^ (x >> 3)) & 1;
        uint bank = (((y >> 5) ^ (x >> 3)) & 1) | (2 * (((y >> 4) ^ (x >> 4)) & 1));
        uint swizzle = ((l.Swizzle >> 8) & 1) + 2 * ((l.Swizzle >> 9) & 3);
        uint sliceIn = AddrLib.IsThickMacroTiled(tm) ? slice >> 2 : slice;
        uint bankPipe = ((pipe + 2 * bank) ^ (6 * sampleSlice) ^ (swizzle + sliceIn * AddrLib.Rotation(tm))) % 8;
        pipe = bankPipe % 2;
        bank = bankPipe / 2;

        ulong sliceBytes = ((ulong)height * pitch * thick * bpp * numSamples + 7) / 8;
        ulong sliceOffset = sliceBytes * ((sampleSlice + numSampleSplits * slice) / thick);
        var (mtp, mth) = MacroTileDims(tm);
        ulong macroTileBytes = ((ulong)numSamples * thick * bpp * mth * mtp + 7) / 8;
        uint mtx = x / mtp, mty = y / mth;
        ulong macroTileOffset = (mtx + (ulong)(pitch / mtp) * mty) * macroTileBytes;
        if (AddrLib.IsBankSwapped(tm))
            bank ^= BankSwapOrder[(int)(mtp * mtx / AddrLib.BankSwappedWidth(tm, bpp, 1, pitch) & 3)];
        ulong total = elemOffset + ((macroTileOffset + sliceOffset) >> 3);
        return ((ulong)bank << 9) | ((ulong)pipe << 8) | (total & 255) | ((total & ~255UL) << 3);
    }
}
