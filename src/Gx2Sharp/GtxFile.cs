using System.Buffers.Binary;

namespace Gx2Sharp;

public sealed record GtxBlock(uint Type, uint MajorVersion, uint MinorVersion, uint Id, uint TypeIndex, byte[] Data);

public sealed class GtxFile
{
    public uint MajorVersion = 7, MinorVersion = 1, GpuVersion = 2, AlignMode, Reserved0, Reserved1;
    public bool LittleEndian;
    public List<Gx2Surface> Textures = [];
    public List<GtxBlock> Blocks = [];

    public static bool IsGtx(ReadOnlySpan<byte> data) => data.Length >= 0x20 && data[..4].SequenceEqual("Gfx2"u8);

    public uint SurfaceBlockType => MajorVersion == 6 ? 0x0Au : 0x0Bu;
    public uint ImageBlockType => SurfaceBlockType + 1;
    public uint MipBlockType => SurfaceBlockType + 2;

    public static GtxFile FromBinary(ReadOnlySpan<byte> data)
    {
        if (!IsGtx(data)) throw new InvalidDataException("Not a GTX file.");
        bool le = BinaryPrimitives.ReadUInt32BigEndian(data[4..]) != 0x20 && BinaryPrimitives.ReadUInt32LittleEndian(data[4..]) == 0x20;
        uint U32(ReadOnlySpan<byte> s, int o) => le ? BinaryPrimitives.ReadUInt32LittleEndian(s[o..]) : BinaryPrimitives.ReadUInt32BigEndian(s[o..]);

        var f = new GtxFile
        {
            MajorVersion = U32(data, 8), MinorVersion = U32(data, 12), GpuVersion = U32(data, 16), AlignMode = U32(data, 20),
            Reserved0 = U32(data, 24), Reserved1 = U32(data, 28), LittleEndian = le
        };
        int pos = (int)U32(data, 4);
        Gx2Surface? cur = null;
        while (pos + 0x20 <= data.Length)
        {
            var h = data[pos..];
            if (!h[..4].SequenceEqual("BLK{"u8)) throw new InvalidDataException($"Bad GTX block magic at 0x{pos:X}.");
            uint headerSize = U32(h, 4), type = U32(h, 16), size = U32(h, 20);
            int start = pos + (int)headerSize;
            if (start + size > data.Length) throw new InvalidDataException($"GTX block at 0x{pos:X} runs past end of file.");
            var body = data.Slice(start, (int)size);
            f.Blocks.Add(new GtxBlock(type, U32(h, 8), U32(h, 12), U32(h, 24), U32(h, 28), body.ToArray()));
            pos = start + (int)size;
            if (type == 1) break;
            if (type == f.SurfaceBlockType)
            {
                cur = ReadSurface(body, le);
                f.Textures.Add(cur);
            }
            else if (type == f.ImageBlockType && cur is not null) cur.Data = body[..(int)Math.Min(size, cur.ImageSize == 0 ? size : cur.ImageSize)].ToArray();
            else if (type == f.MipBlockType && cur is not null) cur.MipData = body[..(int)Math.Min(size, cur.MipSize == 0 ? size : cur.MipSize)].ToArray();
        }
        return f;
    }

    public static Gx2Surface ReadSurface(ReadOnlySpan<byte> s, bool littleEndian = false)
    {
        if (s.Length < 0x9C) throw new InvalidDataException("GX2Surface block too small.");
        var u = new uint[39];
        for (int i = 0; i < u.Length; i++)
            u[i] = littleEndian ? BinaryPrimitives.ReadUInt32LittleEndian(s[(i * 4)..]) : BinaryPrimitives.ReadUInt32BigEndian(s[(i * 4)..]);
        uint U(int i) => u[i];
        var r = new Gx2Surface
        {
            Dim = (SurfaceDim)U(0), Width = U(1), Height = U(2), Depth = U(3), MipCount = U(4), Format = (SurfaceFormat)U(5),
            Aa = (AaMode)U(6), Use = (SurfaceUse)U(7), ImageSize = U(8), ImagePtr = U(9), MipSize = U(10), MipPtr = U(11),
            TileMode = (TileMode)U(12), Swizzle = U(13), Alignment = U(14), Pitch = U(15),
            ViewFirstMip = U(29), ViewMipCount = U(30), ViewFirstSlice = U(31), ViewSliceCount = U(32),
            CompSel = littleEndian ? [s[0x87], s[0x86], s[0x85], s[0x84]] : s.Slice(0x84, 4).ToArray()
        };
        for (int i = 0; i < 13; i++) r.MipOffsets[i] = U(16 + i);
        for (int i = 0; i < 5; i++) r.Regs[i] = U(34 + i);
        return r;
    }

    public byte[] ToBinary()
    {
        var ms = new MemoryStream();
        var w = new BinaryWriter(ms);
        void U(uint v) => w.Write(LittleEndian ? v : BinaryPrimitives.ReverseEndianness(v));
        w.Write("Gfx2"u8);
        U(0x20); U(MajorVersion); U(MinorVersion); U(GpuVersion); U(AlignMode); U(Reserved0); U(Reserved1);
        int tex = -1;
        for (int i = 0; i < Blocks.Count; i++)
        {
            var b = Blocks[i];
            var cur = tex >= 0 && tex < Textures.Count ? Textures[tex] : null;
            byte[] data = b.Data;
            if (b.Type == SurfaceBlockType && tex + 1 < Textures.Count) data = WriteSurface(Textures[++tex], LittleEndian);
            else if (b.Type == ImageBlockType && cur is not null) data = cur.Data;
            else if (b.Type == MipBlockType && cur is not null) data = cur.MipData;
            else if (b.Type == 2 && i + 1 < Blocks.Count && cur is not null && (Blocks[i + 1].Type == ImageBlockType || Blocks[i + 1].Type == MipBlockType))
            {
                uint align = Math.Max(1, cur.Alignment);
                data = new byte[(align - (ms.Position + 0x40) % align) % align];
            }
            w.Write("BLK{"u8);
            U(0x20); U(b.MajorVersion); U(b.MinorVersion); U(b.Type); U((uint)data.Length); U(b.Id); U(b.TypeIndex);
            w.Write(data);
        }
        return ms.ToArray();
    }

    public static byte[] WriteSurface(Gx2Surface s, bool littleEndian = false)
    {
        var r = new byte[0x9C];
        void U(int i, uint v)
        {
            if (littleEndian) BinaryPrimitives.WriteUInt32LittleEndian(r.AsSpan(i * 4), v);
            else BinaryPrimitives.WriteUInt32BigEndian(r.AsSpan(i * 4), v);
        }
        uint[] head =
        [
            (uint)s.Dim, s.Width, s.Height, s.Depth, s.MipCount, (uint)s.Format, (uint)s.Aa, (uint)s.Use, s.ImageSize, s.ImagePtr, s.MipSize, s.MipPtr,
            (uint)s.TileMode, s.Swizzle, s.Alignment, s.Pitch
        ];
        for (int i = 0; i < head.Length; i++) U(i, head[i]);
        for (int i = 0; i < 13; i++) U(16 + i, i < s.MipOffsets.Length ? s.MipOffsets[i] : 0);
        U(29, s.ViewFirstMip); U(30, s.ViewMipCount); U(31, s.ViewFirstSlice); U(32, s.ViewSliceCount);
        for (int i = 0; i < 4; i++) r[0x84 + (littleEndian ? 3 - i : i)] = i < s.CompSel.Length ? s.CompSel[i] : (byte)i;
        for (int i = 0; i < 5; i++) U(34 + i, i < s.Regs.Length ? s.Regs[i] : 0);
        return r;
    }
}
