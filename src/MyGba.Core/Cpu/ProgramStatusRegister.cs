namespace MyGba.Core.Cpu;

/// <summary>
/// Representa o CPSR ou um SPSR do ARM7TDMI. O layout de bits segue o padrão ARMv4T:
/// [31 N][30 Z][29 C][28 V] ... [7 I][6 F][5 T][4:0 M].
/// </summary>
public struct ProgramStatusRegister
{
    private const uint NegativeBit = 1u << 31;
    private const uint ZeroBit = 1u << 30;
    private const uint CarryBit = 1u << 29;
    private const uint OverflowBit = 1u << 28;
    private const uint IrqDisableBit = 1u << 7;
    private const uint FiqDisableBit = 1u << 6;
    private const uint ThumbBit = 1u << 5;
    private const uint ModeMask = 0b11111;

    public uint Value;

    public ProgramStatusRegister(uint value) => Value = value;

    public static ProgramStatusRegister CreateReset() =>
        new(FiqDisableBit | IrqDisableBit | (uint)CpuMode.Supervisor);

    public bool Negative
    {
        readonly get => (Value & NegativeBit) != 0;
        set => SetBit(NegativeBit, value);
    }

    public bool Zero
    {
        readonly get => (Value & ZeroBit) != 0;
        set => SetBit(ZeroBit, value);
    }

    public bool Carry
    {
        readonly get => (Value & CarryBit) != 0;
        set => SetBit(CarryBit, value);
    }

    public bool Overflow
    {
        readonly get => (Value & OverflowBit) != 0;
        set => SetBit(OverflowBit, value);
    }

    public bool IrqDisabled
    {
        readonly get => (Value & IrqDisableBit) != 0;
        set => SetBit(IrqDisableBit, value);
    }

    public bool FiqDisabled
    {
        readonly get => (Value & FiqDisableBit) != 0;
        set => SetBit(FiqDisableBit, value);
    }

    public bool ThumbState
    {
        readonly get => (Value & ThumbBit) != 0;
        set => SetBit(ThumbBit, value);
    }

    public CpuMode Mode
    {
        readonly get => (CpuMode)(Value & ModeMask);
        set => Value = (Value & ~ModeMask) | (uint)value;
    }

    private void SetBit(uint mask, bool set) => Value = set ? Value | mask : Value & ~mask;
}
