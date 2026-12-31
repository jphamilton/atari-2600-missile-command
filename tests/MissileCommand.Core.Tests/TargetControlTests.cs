using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class TargetControlTests
{
    [Fact]
    public void Attract_does_not_move_or_clamp_while_the_timer_is_255()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.TargetControlHoriz);
        Assert.Equal(0, simulation.TargetControlVert);
        simulation.Tick(new FrameInput(Right: true, Up: true));
        Assert.Equal(0, simulation.TargetControlHoriz);
        Assert.Equal(0, simulation.TargetControlVert);
    }

    [Fact]
    public void Opening_transition_stays_at_fifty_until_the_timer_drops_below_160()
    {
        var simulation = StartGame(1);
        var right = new FrameInput(Right: true);
        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionInitTargetControl, right);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);

        while (simulation.WaveTransitionTimer >= CartridgeData.WaveTransitionInitTargetControl)
        {
            Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
            simulation.Tick(right);
        }

        Assert.Equal(CartridgeData.InitTargetControlPosition + 1, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);
    }

    [Fact]
    public void Slow_adds_one_pixel_per_frame()
    {
        var simulation = StartInitializedWave(1);
        simulation.Tick(new FrameInput(Right: true, Up: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition + 1, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition + 1, simulation.TargetControlVert);
        simulation.Tick(new FrameInput(Left: true, Down: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);
    }

    [Fact]
    public void Fast_adds_one_and_a_half_pixels_per_frame()
    {
        var simulation = StartInitializedWave(2);
        Assert.Equal(CartridgeData.FastTargetControl, simulation.GameVariation);
        simulation.Tick(new FrameInput(Right: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition + 1, simulation.TargetControlHoriz);
        simulation.Tick(new FrameInput(Right: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition + 3, simulation.TargetControlHoriz);
    }

    [Fact]
    public void Child_adds_half_a_pixel_per_frame()
    {
        var simulation = StartInitializedWave(0x17);
        Assert.Equal(CartridgeData.ChildGame, simulation.GameOptions);
        simulation.Tick(new FrameInput(Right: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        simulation.Tick(new FrameInput(Right: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition + 1, simulation.TargetControlHoriz);
    }

    [Fact]
    public void Child_overrides_the_fast_variation_bit()
    {
        var simulation = StartInitializedWave(2);
        simulation.TestSetGameOptions(CartridgeData.ChildGame);
        simulation.Tick(new FrameInput(Right: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        simulation.Tick(new FrameInput(Right: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition + 1, simulation.TargetControlHoriz);
    }

    [Fact]
    public void Opposite_directions_cancel_on_slow()
    {
        var simulation = StartInitializedWave(1);
        simulation.Tick(new FrameInput(Left: true, Right: true, Up: true, Down: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);
    }

    [Fact]
    public void Clamp_holds_x_between_9_and_151_and_y_between_10_and_83()
    {
        var simulation = StartInitializedWave(1);
        simulation.TestSetTargetControl(CartridgeData.XMaxTargetControl, CartridgeData.YMaxTargetControl);
        simulation.Tick(new FrameInput(Right: true, Up: true));
        Assert.Equal(CartridgeData.XMaxTargetControl, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.YMaxTargetControl, simulation.TargetControlVert);

        simulation.TestSetTargetControl(CartridgeData.XMinTargetControl, CartridgeData.YMinTargetControl);
        simulation.Tick(new FrameInput(Left: true, Down: true));
        Assert.Equal(CartridgeData.XMinTargetControl, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.YMinTargetControl, simulation.TargetControlVert);
    }

    [Fact]
    public void Clamp_leaves_the_fraction_so_a_child_reverse_can_step_immediately()
    {
        var simulation = StartInitializedWave(0x17);
        simulation.TestSetTargetControl(CartridgeData.XMinTargetControl, CartridgeData.InitTargetControlPosition);
        simulation.Tick(new FrameInput(Left: true));
        Assert.Equal(CartridgeData.XMinTargetControl, simulation.TargetControlHoriz);
        Assert.Equal(128, simulation.TestTargetControlHorizFrac);
        simulation.Tick(new FrameInput(Right: true));
        Assert.Equal(CartridgeData.XMinTargetControl + 1, simulation.TargetControlHoriz);
        Assert.Equal(0, simulation.TestTargetControlHorizFrac);
    }

    [Fact]
    public void Integer_init_store_leaves_the_fraction()
    {
        var simulation = StartGame(1);
        simulation.TestSetTargetControl(0, 0, 128, 128);
        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionInitTargetControl);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);
        Assert.Equal(128, simulation.TestTargetControlHorizFrac);
        Assert.Equal(128, simulation.TestTargetControlVertFrac);
    }

    [Fact]
    public void World_explosion_does_not_read_the_joystick()
    {
        var simulation = StartInitializedWave(1);
        simulation.TestSetGameOptions(CartridgeData.WorldExplosion);
        simulation.Tick(new FrameInput(Right: true, Up: true));
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);
    }

    [Fact]
    public void Pointer_sets_the_target_control()
    {
        var simulation = StartInitializedWave(1);
        simulation.Tick(new FrameInput(Pointer: new PointerTarget(80, 40)));
        Assert.Equal(80, simulation.TargetControlHoriz);
        Assert.Equal(40, simulation.TargetControlVert);
        Assert.Equal(0, simulation.TestTargetControlHorizFrac);
        Assert.Equal(0, simulation.TestTargetControlVertFrac);
    }

    [Fact]
    public void Pointer_clamps_to_the_target_control_range()
    {
        var simulation = StartInitializedWave(1);
        simulation.Tick(new FrameInput(Pointer: new PointerTarget(0, 0)));
        Assert.Equal(CartridgeData.XMinTargetControl, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.YMinTargetControl, simulation.TargetControlVert);

        simulation.Tick(new FrameInput(Pointer: new PointerTarget(255, 255)));
        Assert.Equal(CartridgeData.XMaxTargetControl, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.YMaxTargetControl, simulation.TargetControlVert);
    }

    [Fact]
    public void Pointer_clears_the_fraction()
    {
        var simulation = StartInitializedWave(1);
        simulation.TestSetTargetControl(
            CartridgeData.InitTargetControlPosition,
            CartridgeData.InitTargetControlPosition,
            128,
            128);
        simulation.Tick(new FrameInput(Pointer: new PointerTarget(80, 40)));
        Assert.Equal(0, simulation.TestTargetControlHorizFrac);
        Assert.Equal(0, simulation.TestTargetControlVertFrac);
    }

    [Fact]
    public void Pointer_wins_over_stick_on_the_same_frame()
    {
        var simulation = StartInitializedWave(1);
        simulation.Tick(new FrameInput(Right: true, Up: true, Pointer: new PointerTarget(80, 40)));
        Assert.Equal(80, simulation.TargetControlHoriz);
        Assert.Equal(40, simulation.TargetControlVert);
    }

    [Fact]
    public void Fire_on_the_same_frame_as_a_pointer_move_launches_at_the_new_position()
    {
        var simulation = StartInitializedWave(1);
        simulation.Tick(new FrameInput(Pointer: new PointerTarget(30, 60)));
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Fire: true, Pointer: new PointerTarget(130, 60)));

        int slot = CartridgeData.MaxLaunchedAbm - 1;
        for (var i = 0; i < 100 && (simulation.AbmAttributes(slot) & CartridgeData.AbmExplodingFlag) == 0; i++)
        {
            simulation.Tick(FrameInput.None);
        }

        Assert.NotEqual(0, simulation.AbmAttributes(slot) & CartridgeData.AbmExplodingFlag);
        Assert.InRange(simulation.AbmHoriz(slot), 128, 132);
        Assert.InRange(simulation.AbmVert(slot), 58, 62);
    }

    [Fact]
    public void Fire_on_the_same_frame_as_a_stick_move_launches_at_the_old_position()
    {
        var moving = StartInitializedWave(1);
        var still = StartInitializedWave(1);
        moving.TestSetTargetControl(120, 60);
        still.TestSetTargetControl(120, 60);
        moving.Tick(new FrameInput(Fire: true, Right: true));
        still.Tick(new FrameInput(Fire: true));
        Assert.Equal(121, moving.TargetControlHoriz);

        int slot = CartridgeData.MaxLaunchedAbm - 1;
        for (var i = 0; i < 100; i++)
        {
            moving.Tick(FrameInput.None);
            still.Tick(FrameInput.None);
            Assert.Equal(still.AbmHoriz(slot), moving.AbmHoriz(slot));
            Assert.Equal(still.AbmVert(slot), moving.AbmVert(slot));
        }
    }

    [Fact]
    public void Attract_does_not_apply_the_pointer()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Pointer: new PointerTarget(80, 40)));
        Assert.Equal(0, simulation.TargetControlHoriz);
        Assert.Equal(0, simulation.TargetControlVert);
    }

    [Fact]
    public void Opening_transition_does_not_apply_the_pointer_until_the_timer_drops_below_160()
    {
        var simulation = StartGame(1);
        var pointer = new FrameInput(Pointer: new PointerTarget(80, 40));
        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionInitTargetControl, pointer);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);

        while (simulation.WaveTransitionTimer >= CartridgeData.WaveTransitionInitTargetControl)
        {
            Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
            simulation.Tick(pointer);
        }

        Assert.Equal(80, simulation.TargetControlHoriz);
        Assert.Equal(40, simulation.TargetControlVert);
    }

    [Fact]
    public void World_explosion_does_not_apply_the_pointer()
    {
        var simulation = StartInitializedWave(1);
        simulation.TestSetGameOptions(CartridgeData.WorldExplosion);
        simulation.Tick(new FrameInput(Pointer: new PointerTarget(80, 40)));
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);
    }

    private static Simulation StartGame(int selection)
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        while (simulation.GameSelection != selection)
        {
            simulation.Tick(new FrameInput(Select: true));
            simulation.Tick(FrameInput.None);
        }

        simulation.Tick(new FrameInput(Reset: true));
        return simulation;
    }

    private static Simulation StartInitializedWave(int selection)
    {
        var simulation = StartGame(selection);
        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        return simulation;
    }

    private static void TickUntil(
        Simulation simulation,
        Func<Simulation, bool> predicate,
        FrameInput? input = null,
        int maxFrames = 4000)
    {
        var frame = input ?? FrameInput.None;
        for (var i = 0; i < maxFrames && !predicate(simulation); i++)
        {
            simulation.Tick(frame);
        }

        Assert.True(predicate(simulation), "condition was not reached");
    }
}
