namespace MyGba.Core.Input;

/// <summary>
/// Botões do GBA, com os mesmos bits do registrador KEYINPUT (0x04000130), onde
/// bit = 0 significa "pressionado". As flags aqui representam o estado lógico
/// (1 = pressionado); a inversão para o formato de hardware é feita na I/O.
/// </summary>
[Flags]
public enum GbaButton : ushort
{
    None = 0,
    A = 1 << 0,
    B = 1 << 1,
    Select = 1 << 2,
    Start = 1 << 3,
    Right = 1 << 4,
    Left = 1 << 5,
    Up = 1 << 6,
    Down = 1 << 7,
    R = 1 << 8,
    L = 1 << 9,
}
