namespace MyGba.Core.Cpu;

/// <summary>
/// Banco de registradores do ARM7TDMI (R0-R15 + CPSR/SPSR), incluindo o registrador
/// bancado por modo conforme a arquitetura ARMv4T: R8-R12 são exclusivos do modo FIQ,
/// R13/R14 são bancados por modo, e User/System compartilham o mesmo banco.
/// </summary>
public sealed class RegisterSet
{
    private const int UserSystemBank = 0;
    private const int FiqBank = 1;
    private const int IrqBank = 2;
    private const int SupervisorBank = 3;
    private const int AbortBank = 4;
    private const int UndefinedBank = 5;

    private readonly uint[] _r0To7 = new uint[8];
    private readonly uint[] _userR8To12 = new uint[5];
    private readonly uint[] _fiqR8To12 = new uint[5];
    private readonly uint[,] _bankedSpLr = new uint[6, 2];
    private readonly ProgramStatusRegister[] _spsrBanks = new ProgramStatusRegister[6];

    public uint Pc;
    public ProgramStatusRegister Cpsr;

    public uint GetRegister(int index) => GetRegister(Cpsr.Mode, index);

    public void SetRegister(int index, uint value) => SetRegister(Cpsr.Mode, index, value);

    public uint GetRegister(CpuMode mode, int index)
    {
        if (index == 15)
        {
            return Pc;
        }

        if (index <= 7)
        {
            return _r0To7[index];
        }

        if (index <= 12)
        {
            return mode == CpuMode.Fiq ? _fiqR8To12[index - 8] : _userR8To12[index - 8];
        }

        return _bankedSpLr[BankIndex(mode), index - 13];
    }

    public void SetRegister(CpuMode mode, int index, uint value)
    {
        if (index == 15)
        {
            Pc = value;
            return;
        }

        if (index <= 7)
        {
            _r0To7[index] = value;
            return;
        }

        if (index <= 12)
        {
            if (mode == CpuMode.Fiq)
            {
                _fiqR8To12[index - 8] = value;
            }
            else
            {
                _userR8To12[index - 8] = value;
            }

            return;
        }

        _bankedSpLr[BankIndex(mode), index - 13] = value;
    }

    /// <summary>Lê o SPSR bancado do modo informado. User e System não possuem SPSR próprio.</summary>
    public ProgramStatusRegister GetSpsr(CpuMode mode)
    {
        if (mode is CpuMode.User or CpuMode.System)
        {
            throw new InvalidOperationException("Os modos User e System não possuem SPSR.");
        }

        return _spsrBanks[BankIndex(mode)];
    }

    public void SetSpsr(CpuMode mode, ProgramStatusRegister value)
    {
        if (mode is CpuMode.User or CpuMode.System)
        {
            throw new InvalidOperationException("Os modos User e System não possuem SPSR.");
        }

        _spsrBanks[BankIndex(mode)] = value;
    }

    public void Reset()
    {
        Array.Clear(_r0To7);
        Array.Clear(_userR8To12);
        Array.Clear(_fiqR8To12);
        Array.Clear(_bankedSpLr);
        Array.Clear(_spsrBanks);
        Pc = 0;
        Cpsr = ProgramStatusRegister.CreateReset();
    }

    public void WriteState(BinaryWriter writer)
    {
        foreach (var value in _r0To7)
        {
            writer.Write(value);
        }

        foreach (var value in _userR8To12)
        {
            writer.Write(value);
        }

        foreach (var value in _fiqR8To12)
        {
            writer.Write(value);
        }

        for (var bank = 0; bank < 6; bank++)
        {
            writer.Write(_bankedSpLr[bank, 0]);
            writer.Write(_bankedSpLr[bank, 1]);
            writer.Write(_spsrBanks[bank].Value);
        }

        writer.Write(Pc);
        writer.Write(Cpsr.Value);
    }

    public void ReadState(BinaryReader reader)
    {
        for (var i = 0; i < _r0To7.Length; i++)
        {
            _r0To7[i] = reader.ReadUInt32();
        }

        for (var i = 0; i < _userR8To12.Length; i++)
        {
            _userR8To12[i] = reader.ReadUInt32();
        }

        for (var i = 0; i < _fiqR8To12.Length; i++)
        {
            _fiqR8To12[i] = reader.ReadUInt32();
        }

        for (var bank = 0; bank < 6; bank++)
        {
            _bankedSpLr[bank, 0] = reader.ReadUInt32();
            _bankedSpLr[bank, 1] = reader.ReadUInt32();
            _spsrBanks[bank] = new ProgramStatusRegister(reader.ReadUInt32());
        }

        Pc = reader.ReadUInt32();
        Cpsr = new ProgramStatusRegister(reader.ReadUInt32());
    }

    private static int BankIndex(CpuMode mode) => mode switch
    {
        CpuMode.Fiq => FiqBank,
        CpuMode.Irq => IrqBank,
        CpuMode.Supervisor => SupervisorBank,
        CpuMode.Abort => AbortBank,
        CpuMode.Undefined => UndefinedBank,
        _ => UserSystemBank,
    };
}
