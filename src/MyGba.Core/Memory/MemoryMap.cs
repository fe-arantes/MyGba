namespace MyGba.Core.Memory;

/// <summary>Endereços base e tamanhos das regiões de memória do GBA (mapa de 32 bits).</summary>
public static class MemoryMap
{
    public const uint BiosBase = 0x0000_0000;
    public const int BiosSize = 16 * 1024;

    public const uint EwramBase = 0x0200_0000;
    public const int EwramSize = 256 * 1024;

    public const uint IwramBase = 0x0300_0000;
    public const int IwramSize = 32 * 1024;

    public const uint IoBase = 0x0400_0000;
    public const int IoSize = 1024;

    public const uint PaletteBase = 0x0500_0000;
    public const int PaletteSize = 1024;

    public const uint VramBase = 0x0600_0000;
    public const int VramSize = 96 * 1024;

    public const uint OamBase = 0x0700_0000;
    public const int OamSize = 1024;

    public const uint RomBase = 0x0800_0000;
    public const int RomMaxSize = 32 * 1024 * 1024;

    public const uint SramBase = 0x0E00_0000;
    public const int SramSize = 64 * 1024;
}
