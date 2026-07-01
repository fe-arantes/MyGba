namespace MyGba.Core.Cpu;

/// <summary>Valores das bits M4-M0 do CPSR/SPSR conforme o manual do ARM7TDMI.</summary>
public enum CpuMode : uint
{
    User = 0b10000,
    Fiq = 0b10001,
    Irq = 0b10010,
    Supervisor = 0b10011,
    Abort = 0b10111,
    Undefined = 0b11011,
    System = 0b11111,
}
