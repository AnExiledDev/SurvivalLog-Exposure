using Exposure.Core;
using Xunit;

namespace Exposure.Tests;

public class PushGateTests
{
    [Fact]
    public void The_first_push_is_always_built()
    {
        Assert.True(new PushGate<(int, bool)>().IsNew((0, false)));
    }

    [Fact]
    public void The_same_inputs_again_are_skipped()
    {
        var gate = new PushGate<(int, bool)>();

        gate.IsNew((62, true));

        Assert.False(gate.IsNew((62, true)));
    }

    [Fact]
    public void Any_changed_input_is_built()
    {
        var gate = new PushGate<(int, bool)>();

        gate.IsNew((62, true));

        Assert.True(gate.IsNew((63, true)));
        Assert.True(gate.IsNew((63, false)));
    }

    [Fact]
    public void After_forget_the_same_inputs_are_built_again()
    {
        var gate = new PushGate<(int, bool)>();

        // Zero and false, so a gate that only cleared what it remembered would still skip them.
        gate.IsNew((0, false));
        gate.Forget();

        Assert.True(gate.IsNew((0, false)));
    }
}
