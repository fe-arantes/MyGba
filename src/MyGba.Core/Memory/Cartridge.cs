using System.Text;

namespace MyGba.Core.Memory;

/// <summary>Representa uma ROM de GBA carregada, com os campos do cabeçalho já interpretados.</summary>
public sealed class Cartridge
{
    private const int TitleOffset = 0xA0;
    private const int TitleLength = 12;
    private const int GameCodeOffset = 0xAC;
    private const int GameCodeLength = 4;
    private const int MakerCodeOffset = 0xB0;
    private const int MakerCodeLength = 2;
    private const int MinimumHeaderSize = 0xC0;

    private Cartridge(byte[] data, string title, string gameCode, string makerCode, SaveType saveType)
    {
        Data = data;
        Title = title;
        GameCode = gameCode;
        MakerCode = makerCode;
        SaveType = saveType;
    }

    public byte[] Data { get; }

    public string Title { get; }

    public string GameCode { get; }

    public string MakerCode { get; }

    public SaveType SaveType { get; }

    public static Cartridge Parse(byte[] romData)
    {
        if (romData.Length < MinimumHeaderSize)
        {
            throw new InvalidDataException("Arquivo de ROM menor que o cabeçalho mínimo do GBA (0xC0 bytes).");
        }

        var title = ReadAscii(romData, TitleOffset, TitleLength);
        var gameCode = ReadAscii(romData, GameCodeOffset, GameCodeLength);
        var makerCode = ReadAscii(romData, MakerCodeOffset, MakerCodeLength);
        var saveType = DetectSaveType(romData);

        return new Cartridge(romData, title, gameCode, makerCode, saveType);
    }

    private static string ReadAscii(byte[] data, int offset, int length) =>
        Encoding.ASCII.GetString(data, offset, length).TrimEnd('\0').Trim();

    /// <summary>
    /// Detecta o tipo de save procurando pelas assinaturas ASCII que os linkers de GBA
    /// (como o devkitPro) embutem na ROM para cada tipo de memória de backup.
    /// </summary>
    private static SaveType DetectSaveType(byte[] romData)
    {
        var text = Encoding.ASCII.GetString(romData);

        if (text.Contains("EEPROM_V", StringComparison.Ordinal))
        {
            return SaveType.Eeprom4K;
        }

        if (text.Contains("FLASH1M_V", StringComparison.Ordinal))
        {
            return SaveType.Flash128K;
        }

        if (text.Contains("FLASH512_V", StringComparison.Ordinal) || text.Contains("FLASH_V", StringComparison.Ordinal))
        {
            return SaveType.Flash64K;
        }

        if (text.Contains("SRAM_V", StringComparison.Ordinal))
        {
            return SaveType.Sram32K;
        }

        return SaveType.None;
    }
}
