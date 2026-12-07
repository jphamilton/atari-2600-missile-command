using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public class SimulationTests
{
    [Fact]
    public void Tick_with_default_input_does_not_throw()
    {
        var simulation = new Simulation();
        simulation.Tick(default);
        Assert.Equal(Simulation.RasterWidth * Simulation.RasterHeight, simulation.RasterArgb.Length);
    }
}
