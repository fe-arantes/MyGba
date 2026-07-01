using MyGba.Core.Cpu;
using Xunit;

namespace MyGba.Core.Tests.Cpu;

public class RegisterSetTests
{
    [Fact]
    public void R0To7_AreSharedAcrossAllModes()
    {
        var registers = new RegisterSet();

        registers.SetRegister(CpuMode.User, 3, 0x1234);

        Assert.Equal(0x1234u, registers.GetRegister(CpuMode.Fiq, 3));
        Assert.Equal(0x1234u, registers.GetRegister(CpuMode.Irq, 3));
    }

    [Fact]
    public void R8To12_AreBankedOnlyForFiq()
    {
        var registers = new RegisterSet();

        registers.SetRegister(CpuMode.User, 10, 0xAAAA);
        registers.SetRegister(CpuMode.Fiq, 10, 0xBBBB);

        Assert.Equal(0xAAAAu, registers.GetRegister(CpuMode.System, 10));
        Assert.Equal(0xAAAAu, registers.GetRegister(CpuMode.Irq, 10));
        Assert.Equal(0xBBBBu, registers.GetRegister(CpuMode.Fiq, 10));
    }

    [Theory]
    [InlineData(CpuMode.Fiq)]
    [InlineData(CpuMode.Irq)]
    [InlineData(CpuMode.Supervisor)]
    [InlineData(CpuMode.Abort)]
    [InlineData(CpuMode.Undefined)]
    public void SpAndLr_AreBankedPerPrivilegedMode(CpuMode mode)
    {
        var registers = new RegisterSet();

        registers.SetRegister(mode, 13, 0x1000);
        registers.SetRegister(mode, 14, 0x2000);

        Assert.Equal(0u, registers.GetRegister(CpuMode.User, 13));
        Assert.Equal(0x1000u, registers.GetRegister(mode, 13));
        Assert.Equal(0x2000u, registers.GetRegister(mode, 14));
    }

    [Fact]
    public void UserAndSystem_ShareTheSameSpAndLrBank()
    {
        var registers = new RegisterSet();

        registers.SetRegister(CpuMode.User, 13, 0x5000);

        Assert.Equal(0x5000u, registers.GetRegister(CpuMode.System, 13));
    }

    [Fact]
    public void Pc_IsSharedAcrossAllModesAndUnaffectedByReset()
    {
        var registers = new RegisterSet { Pc = 0x0800_0000 };

        Assert.Equal(0x0800_0000u, registers.GetRegister(CpuMode.Irq, 15));

        registers.Reset();

        Assert.Equal(0u, registers.Pc);
    }

    [Fact]
    public void UserAndSystemModes_HaveNoSpsr()
    {
        var registers = new RegisterSet();

        Assert.Throws<InvalidOperationException>(() => registers.GetSpsr(CpuMode.User));
        Assert.Throws<InvalidOperationException>(() => registers.GetSpsr(CpuMode.System));
    }

    [Fact]
    public void WriteStateAndReadState_RoundTripAllRegisters()
    {
        var original = new RegisterSet { Pc = 0x0800_1234 };
        original.SetRegister(CpuMode.User, 5, 0x1111);
        original.SetRegister(CpuMode.Fiq, 9, 0x2222);
        original.SetRegister(CpuMode.Irq, 13, 0x3333);
        original.SetSpsr(CpuMode.Irq, new ProgramStatusRegister(0xDEADBEEF));

        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            original.WriteState(writer);
        }

        stream.Position = 0;
        var restored = new RegisterSet();
        using (var reader = new BinaryReader(stream))
        {
            restored.ReadState(reader);
        }

        Assert.Equal(0x0800_1234u, restored.Pc);
        Assert.Equal(0x1111u, restored.GetRegister(CpuMode.User, 5));
        Assert.Equal(0x2222u, restored.GetRegister(CpuMode.Fiq, 9));
        Assert.Equal(0x3333u, restored.GetRegister(CpuMode.Irq, 13));
        Assert.Equal(0xDEADBEEFu, restored.GetSpsr(CpuMode.Irq).Value);
    }
}
