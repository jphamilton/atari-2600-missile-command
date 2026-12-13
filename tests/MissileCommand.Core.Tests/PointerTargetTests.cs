using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class PointerTargetTests
{
    [Fact]
    public void Top_of_the_missile_field_maps_to_y_max()
    {
        int rasterY = Rasterizer.MissileFieldRasterY(CartridgeData.YMaxTargetControl);
        var target = PointerTarget.FromRaster(80, rasterY);
        Assert.Equal(80, target.Horiz);
        Assert.Equal(CartridgeData.YMaxTargetControl, target.Vert);
        Assert.Equal(
            CartridgeData.YMaxTargetControl,
            PointerTarget.FromRaster(80, rasterY + 1).Vert);
    }

    [Fact]
    public void Near_the_cities_maps_to_y_min()
    {
        int rasterY = Rasterizer.MissileFieldRasterY(CartridgeData.YMinTargetControl);
        Assert.Equal(CartridgeData.YMinTargetControl, PointerTarget.FromRaster(80, rasterY).Vert);
        Assert.Equal(CartridgeData.YMinTargetControl, PointerTarget.FromRaster(80, rasterY + 1).Vert);
        Assert.Equal(CartridgeData.YMinTargetControl, PointerTarget.FromRaster(80, Rasterizer.CityTop).Vert);
        Assert.Equal(CartridgeData.YMinTargetControl, PointerTarget.FromRaster(80, Simulation.RasterHeight - 1).Vert);
    }

    [Fact]
    public void Score_maps_to_y_max()
    {
        Assert.Equal(CartridgeData.YMaxTargetControl, PointerTarget.FromRaster(80, 0).Vert);
        Assert.Equal(
            CartridgeData.YMaxTargetControl,
            PointerTarget.FromRaster(80, Rasterizer.MissileFieldTop - 1).Vert);
    }

    [Fact]
    public void X_edges_clamp_to_the_target_control_range()
    {
        Assert.Equal(CartridgeData.XMinTargetControl, PointerTarget.FromRaster(0, Rasterizer.MissileFieldTop).Horiz);
        Assert.Equal(CartridgeData.XMinTargetControl, PointerTarget.FromRaster(CartridgeData.XMinTargetControl, Rasterizer.MissileFieldTop).Horiz);
        Assert.Equal(CartridgeData.XMaxTargetControl, PointerTarget.FromRaster(CartridgeData.XMaxTargetControl, Rasterizer.MissileFieldTop).Horiz);
        Assert.Equal(CartridgeData.XMaxTargetControl, PointerTarget.FromRaster(Simulation.RasterWidth - 1, Rasterizer.MissileFieldTop).Horiz);
    }
}
