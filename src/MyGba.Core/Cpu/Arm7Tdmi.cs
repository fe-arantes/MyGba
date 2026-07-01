using MyGba.Core.Memory;

namespace MyGba.Core.Cpu;

/// <summary>
/// CPU ARM7TDMI do GBA. O banco de registradores e o CPSR já refletem o comportamento real
/// de banking por modo; a decodificação e execução das instruções ARM/THUMB é o próximo
/// marco do projeto e ainda não está implementada.
/// </summary>
public sealed class Arm7Tdmi
{
    private readonly IMemoryBus _bus;

    public Arm7Tdmi(IMemoryBus bus)
    {
        _bus = bus;
    }

    public RegisterSet Registers { get; } = new();

    public void Reset()
    {
        Registers.Reset();
        Registers.Pc = MemoryMap.BiosBase;
    }

    /// <summary>Busca, decodifica e executa uma instrução. Ainda não implementado.</summary>
    public void Step() =>
        throw new NotImplementedException(
            "A decodificação de instruções ARM/THUMB ainda não foi implementada.");

    public void WriteState(BinaryWriter writer) => Registers.WriteState(writer);

    public void ReadState(BinaryReader reader) => Registers.ReadState(reader);
}
