namespace MyGba.Core.Memory;

/// <summary>Barramento de memória visto pela CPU, PPU, APU e DMA do GBA.</summary>
public interface IMemoryBus
{
    byte ReadByte(uint address);

    ushort ReadHalfWord(uint address);

    uint ReadWord(uint address);

    void WriteByte(uint address, byte value);

    void WriteHalfWord(uint address, ushort value);

    void WriteWord(uint address, uint value);
}
