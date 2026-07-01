using System.Text;
using MyGba.Core.Memory;
using Xunit;

namespace MyGba.Core.Tests.Memory;

public class CartridgeTests
{
    [Fact]
    public void Parse_TooSmallRom_ThrowsInvalidDataException()
    {
        var rom = new byte[0x10];

        Assert.Throws<InvalidDataException>(() => Cartridge.Parse(rom));
    }

    [Fact]
    public void Parse_ReadsTitleGameCodeAndMakerCodeFromHeader()
    {
        var rom = CreateMinimalRom("MYGBATEST", "ABCD", "01");

        var cartridge = Cartridge.Parse(rom);

        Assert.Equal("MYGBATEST", cartridge.Title);
        Assert.Equal("ABCD", cartridge.GameCode);
        Assert.Equal("01", cartridge.MakerCode);
    }

    [Theory]
    [InlineData("EEPROM_V", SaveType.Eeprom4K)]
    [InlineData("SRAM_V", SaveType.Sram32K)]
    [InlineData("FLASH_V", SaveType.Flash64K)]
    [InlineData("FLASH512_V", SaveType.Flash64K)]
    [InlineData("FLASH1M_V", SaveType.Flash128K)]
    public void Parse_DetectsSaveTypeFromEmbeddedMarker(string marker, SaveType expected)
    {
        var rom = CreateMinimalRom("GAME", "GAME", "01", marker);

        var cartridge = Cartridge.Parse(rom);

        Assert.Equal(expected, cartridge.SaveType);
    }

    [Fact]
    public void Parse_NoMarker_DetectsNoSaveType()
    {
        var rom = CreateMinimalRom("GAME", "GAME", "01");

        var cartridge = Cartridge.Parse(rom);

        Assert.Equal(SaveType.None, cartridge.SaveType);
    }

    private static byte[] CreateMinimalRom(string title, string gameCode, string makerCode, string? saveMarker = null)
    {
        var size = saveMarker is null ? 0x100 : 0x100 + saveMarker.Length + 16;
        var rom = new byte[size];
        Encoding.ASCII.GetBytes(title.PadRight(12, '\0')).CopyTo(rom, 0xA0);
        Encoding.ASCII.GetBytes(gameCode.PadRight(4, '\0')).CopyTo(rom, 0xAC);
        Encoding.ASCII.GetBytes(makerCode.PadRight(2, '\0')).CopyTo(rom, 0xB0);

        if (saveMarker is not null)
        {
            Encoding.ASCII.GetBytes(saveMarker).CopyTo(rom, 0x100);
        }

        return rom;
    }
}
