using MyGba.Core.Cpu;
using Xunit;

namespace MyGba.Core.Tests.Cpu;

public class ProgramStatusRegisterTests
{
    [Fact]
    public void CreateReset_StartsInSupervisorModeWithInterruptsDisabled()
    {
        var psr = ProgramStatusRegister.CreateReset();

        Assert.Equal(CpuMode.Supervisor, psr.Mode);
        Assert.True(psr.IrqDisabled);
        Assert.True(psr.FiqDisabled);
        Assert.False(psr.ThumbState);
    }

    [Theory]
    [InlineData(true, false, false, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, false, true, false)]
    [InlineData(false, false, false, true)]
    public void ConditionFlags_RoundTripIndependently(bool n, bool z, bool c, bool v)
    {
        var psr = new ProgramStatusRegister { Negative = n, Zero = z, Carry = c, Overflow = v };

        Assert.Equal(n, psr.Negative);
        Assert.Equal(z, psr.Zero);
        Assert.Equal(c, psr.Carry);
        Assert.Equal(v, psr.Overflow);
    }

    [Fact]
    public void Mode_ChangeDoesNotDisturbOtherBits()
    {
        var psr = new ProgramStatusRegister { Negative = true, ThumbState = true, Mode = CpuMode.Irq };

        psr.Mode = CpuMode.User;

        Assert.Equal(CpuMode.User, psr.Mode);
        Assert.True(psr.Negative);
        Assert.True(psr.ThumbState);
    }
}
