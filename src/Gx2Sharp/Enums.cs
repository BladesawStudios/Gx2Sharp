namespace Gx2Sharp;

public enum SurfaceDim : uint
{
    Dim1D, Dim2D, Dim3D, DimCube, Dim1DArray, Dim2DArray, Dim2DMsaa, Dim2DMsaaArray
}

public enum AaMode : uint
{
    X1, X2, X4, X8
}

[Flags]
public enum SurfaceUse : uint
{
    None = 0,
    Texture = 0x1,
    ColorBuffer = 0x2,
    DepthBuffer = 0x4,
    ScanBuffer = 0x8,
    Ftv = 0x80000000
}

public enum TileMode : uint
{
    Default = 0x00,
    LinearAligned = 0x01,
    Tiled1DThin1 = 0x02,
    Tiled1DThick = 0x03,
    Tiled2DThin1 = 0x04,
    Tiled2DThin2 = 0x05,
    Tiled2DThin4 = 0x06,
    Tiled2DThick = 0x07,
    Tiled2BThin1 = 0x08,
    Tiled2BThin2 = 0x09,
    Tiled2BThin4 = 0x0A,
    Tiled2BThick = 0x0B,
    Tiled3DThin1 = 0x0C,
    Tiled3DThick = 0x0D,
    Tiled3BThin1 = 0x0E,
    Tiled3BThick = 0x0F,
    LinearSpecial = 0x10
}

public enum SurfaceFormat : uint
{
    Invalid = 0x000,
    R4G4Unorm = 0x002,
    R8Unorm = 0x001, R8Uint = 0x101, R8Snorm = 0x201, R8Sint = 0x301,
    R16Unorm = 0x005, R16Uint = 0x105, R16Snorm = 0x205, R16Sint = 0x305, R16Float = 0x806,
    R8G8Unorm = 0x007, R8G8Uint = 0x107, R8G8Snorm = 0x207, R8G8Sint = 0x307,
    R5G6B5Unorm = 0x008,
    R5G5B5A1Unorm = 0x00A,
    R4G4B4A4Unorm = 0x00B,
    A1B5G5R5Unorm = 0x00C,
    R32Uint = 0x10D, R32Sint = 0x30D, R32Float = 0x80E,
    R16G16Unorm = 0x00F, R16G16Uint = 0x10F, R16G16Snorm = 0x20F, R16G16Sint = 0x30F, R16G16Float = 0x810,
    D24S8Unorm = 0x011, X24G8Uint = 0x111, D24S8Float = 0x811,
    R11G11B10Float = 0x816,
    R10G10B10A2Unorm = 0x019, R10G10B10A2Uint = 0x119, R10G10B10A2Snorm = 0x219, R10G10B10A2Sint = 0x319,
    R8G8B8A8Unorm = 0x01A, R8G8B8A8Uint = 0x11A, R8G8B8A8Snorm = 0x21A, R8G8B8A8Sint = 0x31A, R8G8B8A8Srgb = 0x41A,
    A2B10G10R10Unorm = 0x01B, A2B10G10R10Uint = 0x11B,
    D32FloatS8UintX24 = 0x81C, X32G8UintX24 = 0x11C,
    R32G32Uint = 0x11D, R32G32Sint = 0x31D, R32G32Float = 0x81E,
    R16G16B16A16Unorm = 0x01F, R16G16B16A16Uint = 0x11F, R16G16B16A16Snorm = 0x21F, R16G16B16A16Sint = 0x31F, R16G16B16A16Float = 0x820,
    R32G32B32A32Uint = 0x122, R32G32B32A32Sint = 0x322, R32G32B32A32Float = 0x823,
    Bc1Unorm = 0x031, Bc1Srgb = 0x431,
    Bc2Unorm = 0x032, Bc2Srgb = 0x432,
    Bc3Unorm = 0x033, Bc3Srgb = 0x433,
    Bc4Unorm = 0x034, Bc4Snorm = 0x234,
    Bc5Unorm = 0x035, Bc5Snorm = 0x235,
    Nv12Unorm = 0x081
}
