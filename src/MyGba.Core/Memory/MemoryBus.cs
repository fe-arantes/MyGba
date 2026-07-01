namespace MyGba.Core.Memory;

/// <summary>
/// Implementação do barramento de memória do GBA. Cada região é reproduzida (mirrored)
/// dentro da sua faixa de 16MB no espaço de endereçamento de 32 bits, conforme o hardware real.
/// </summary>
public sealed class MemoryBus : IMemoryBus
{
    private readonly byte[] _bios = new byte[MemoryMap.BiosSize];
    private readonly byte[] _ewram = new byte[MemoryMap.EwramSize];
    private readonly byte[] _iwram = new byte[MemoryMap.IwramSize];
    private readonly byte[] _io = new byte[MemoryMap.IoSize];
    private readonly byte[] _palette = new byte[MemoryMap.PaletteSize];
    private readonly byte[] _vram = new byte[MemoryMap.VramSize];
    private readonly byte[] _oam = new byte[MemoryMap.OamSize];
    private readonly byte[] _sram = new byte[MemoryMap.SramSize];
    private byte[] _rom = [];

    public void LoadBios(byte[] data) => data.CopyTo(_bios, 0);

    public void LoadRom(byte[] data) => _rom = data;

    /// <summary>Serializa a memória de trabalho (não inclui BIOS nem ROM, que são recarregadas de arquivo).</summary>
    public void WriteState(BinaryWriter writer)
    {
        writer.Write(_ewram);
        writer.Write(_iwram);
        writer.Write(_io);
        writer.Write(_palette);
        writer.Write(_vram);
        writer.Write(_oam);
        writer.Write(_sram);
    }

    public void ReadState(BinaryReader reader)
    {
        ReadExact(reader, _ewram);
        ReadExact(reader, _iwram);
        ReadExact(reader, _io);
        ReadExact(reader, _palette);
        ReadExact(reader, _vram);
        ReadExact(reader, _oam);
        ReadExact(reader, _sram);
    }

    private static void ReadExact(BinaryReader reader, byte[] destination)
    {
        var read = reader.Read(destination, 0, destination.Length);
        if (read != destination.Length)
        {
            throw new EndOfStreamException("Arquivo de save state incompleto ou corrompido.");
        }
    }

    public byte ReadByte(uint address)
    {
        var data = Resolve(address, out var offset);
        return offset < data.Length ? data[offset] : (byte)0;
    }

    public ushort ReadHalfWord(uint address)
    {
        var data = Resolve(address & ~1u, out var offset);
        if (offset + 1 >= data.Length)
        {
            return 0;
        }

        return (ushort)(data[offset] | (data[offset + 1] << 8));
    }

    public uint ReadWord(uint address)
    {
        var data = Resolve(address & ~3u, out var offset);
        if (offset + 3 >= data.Length)
        {
            return 0;
        }

        return (uint)(data[offset] | (data[offset + 1] << 8) | (data[offset + 2] << 16) | (data[offset + 3] << 24));
    }

    public void WriteByte(uint address, byte value)
    {
        if (IsReadOnly(address))
        {
            return;
        }

        var data = Resolve(address, out var offset);
        if (offset < data.Length)
        {
            data[offset] = value;
        }
    }

    public void WriteHalfWord(uint address, ushort value)
    {
        if (IsReadOnly(address))
        {
            return;
        }

        var data = Resolve(address & ~1u, out var offset);
        if (offset + 1 >= data.Length)
        {
            return;
        }

        data[offset] = (byte)value;
        data[offset + 1] = (byte)(value >> 8);
    }

    public void WriteWord(uint address, uint value)
    {
        if (IsReadOnly(address))
        {
            return;
        }

        var data = Resolve(address & ~3u, out var offset);
        if (offset + 3 >= data.Length)
        {
            return;
        }

        data[offset] = (byte)value;
        data[offset + 1] = (byte)(value >> 8);
        data[offset + 2] = (byte)(value >> 16);
        data[offset + 3] = (byte)(value >> 24);
    }

    private static bool IsReadOnly(uint address)
    {
        var region = (address >> 24) & 0xFF;
        return region is >= 0x00 and <= 0x01 or >= 0x08 and <= 0x0D;
    }

    private byte[] Resolve(uint address, out int offset)
    {
        var region = (address >> 24) & 0xFF;
        switch (region)
        {
            case 0x00:
            case 0x01:
                offset = (int)(address % MemoryMap.BiosSize);
                return _bios;
            case 0x02:
                offset = (int)(address % MemoryMap.EwramSize);
                return _ewram;
            case 0x03:
                offset = (int)(address % MemoryMap.IwramSize);
                return _iwram;
            case 0x04:
                offset = (int)(address % MemoryMap.IoSize);
                return _io;
            case 0x05:
                offset = (int)(address % MemoryMap.PaletteSize);
                return _palette;
            case 0x06:
                offset = (int)(address % MemoryMap.VramSize);
                return _vram;
            case 0x07:
                offset = (int)(address % MemoryMap.OamSize);
                return _oam;
            case >= 0x08 and <= 0x0D:
                if (_rom.Length == 0)
                {
                    offset = 0;
                    return [];
                }

                offset = (int)(address % (uint)_rom.Length);
                return _rom;
            case 0x0E:
            case 0x0F:
                offset = (int)(address % MemoryMap.SramSize);
                return _sram;
            default:
                offset = 0;
                return [];
        }
    }
}
