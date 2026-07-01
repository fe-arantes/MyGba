namespace MyGba.Core.Memory;

/// <summary>Tipo de memória de save (backup) presente no cartucho.</summary>
public enum SaveType
{
    None,
    Sram32K,
    Flash64K,
    Flash128K,
    Eeprom4K,
    Eeprom64K,
}
