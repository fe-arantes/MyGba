using MyGba.Core.Memory;
using Xunit;

namespace MyGba.Core.Tests.Memory;

public class MemoryBusTests
{
    [Fact]
    public void WriteWordThenReadWord_RoundTripsInEwram()
    {
        var bus = new MemoryBus();

        bus.WriteWord(MemoryMap.EwramBase, 0xDEADBEEF);

        Assert.Equal(0xDEADBEEFu, bus.ReadWord(MemoryMap.EwramBase));
    }

    [Fact]
    public void ReadHalfWord_ComposesLittleEndianBytes()
    {
        var bus = new MemoryBus();

        bus.WriteByte(MemoryMap.IwramBase, 0x34);
        bus.WriteByte(MemoryMap.IwramBase + 1, 0x12);

        Assert.Equal(0x1234, bus.ReadHalfWord(MemoryMap.IwramBase));
    }

    [Fact]
    public void Ewram_MirrorsEveryRegionSize()
    {
        var bus = new MemoryBus();

        bus.WriteByte(MemoryMap.EwramBase, 0x42);

        Assert.Equal(0x42, bus.ReadByte(MemoryMap.EwramBase + MemoryMap.EwramSize));
    }

    [Fact]
    public void RomRegion_IsReadOnly()
    {
        var bus = new MemoryBus();
        bus.LoadRom(new byte[0x1000]);

        bus.WriteByte(MemoryMap.RomBase, 0xFF);

        Assert.Equal(0, bus.ReadByte(MemoryMap.RomBase));
    }

    [Fact]
    public void LoadRom_IsReadableAtRomBase()
    {
        var bus = new MemoryBus();
        var rom = new byte[0x1000];
        rom[0] = 0xAB;
        bus.LoadRom(rom);

        Assert.Equal(0xAB, bus.ReadByte(MemoryMap.RomBase));
    }

    [Fact]
    public void WriteStateAndReadState_RoundTripsWorkRam()
    {
        var original = new MemoryBus();
        original.WriteWord(MemoryMap.EwramBase, 0x1122_3344);
        original.WriteWord(MemoryMap.IwramBase, 0x5566_7788);

        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            original.WriteState(writer);
        }

        stream.Position = 0;
        var restored = new MemoryBus();
        using (var reader = new BinaryReader(stream))
        {
            restored.ReadState(reader);
        }

        Assert.Equal(0x1122_3344u, restored.ReadWord(MemoryMap.EwramBase));
        Assert.Equal(0x5566_7788u, restored.ReadWord(MemoryMap.IwramBase));
    }
}
