using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class AbmTests
{
    [Fact]
    public void Fire_edge_launches_slot_two_and_a_hold_does_not_launch_again()
    {
        var simulation = StartPlayableWave();
        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(CartridgeData.AbmActive | CartridgeData.AbmVertDistanceGreater, simulation.AbmAttributes(2));
        Assert.Equal(0, simulation.AbmAttributes(1));
        Assert.Equal(0, simulation.AbmAttributes(0));
        Assert.Equal(9, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.ActionButtonDebounceMask, simulation.ExplodingAbmState);
        Assert.Equal(CartridgeData.SoundAbmLaunching, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.AbmLaunchingSoundIndex, simulation.ExplosionAudioValues);

        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(0, simulation.AbmAttributes(1));
        Assert.Equal(9, simulation.LaunchingBaseAbms);
    }

    [Fact]
    public void Release_then_fire_fills_slots_from_two_down_to_zero()
    {
        var simulation = StartPlayableWave();
        FireOnce(simulation);
        FireOnce(simulation);
        FireOnce(simulation);
        Assert.True(IsActive(simulation, 2));
        Assert.True(IsActive(simulation, 1));
        Assert.True(IsActive(simulation, 0));
        Assert.Equal(7, simulation.LaunchingBaseAbms);
    }

    [Fact]
    public void Fourth_press_plays_exhaustion_when_the_left_nibble_is_idle()
    {
        var simulation = StartPlayableWave();
        FireOnce(simulation);
        FireOnce(simulation);
        FireOnce(simulation);
        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(CartridgeData.SoundAbmLaunching | CartridgeData.SoundAbmExhaustion, simulation.SoundEngineValues);
        Assert.Equal(7, simulation.LaunchingBaseAbms);
    }

    [Fact]
    public void Exhaustion_is_skipped_when_the_left_nibble_is_busy()
    {
        var simulation = StartPlayableWave();
        FireOnce(simulation);
        FireOnce(simulation);
        FireOnce(simulation);
        simulation.TestSetSoundEngineValues(CartridgeData.SoundBeginningWaveAlarm);
        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarm, simulation.SoundEngineValues);
    }

    [Fact]
    public void Transition_press_consumes_the_edge_and_does_not_launch()
    {
        var simulation = StartGame(1);
        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(0, simulation.AbmAttributes(2));
        Assert.Equal(CartridgeData.ActionButtonDebounceMask, simulation.ExplodingAbmState);

        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0, new FrameInput(Fire: true));
        Assert.Equal(0, simulation.AbmAttributes(2));
        Assert.Equal(CartridgeData.InitNumberLaunchAbm, simulation.LaunchingBaseAbms);

        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Fire: true));
        Assert.True(IsActive(simulation, 2));
    }

    [Fact]
    public void Last_base_abm_restocks_dump_one_then_dump_two_then_leaves_zero()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetLaunchingBaseAbms(1);
        FireOnce(simulation);
        Assert.Equal(CartridgeData.InitNumberLaunchAbm, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.ResetReleased | 1, simulation.GameState);
        Assert.True(IsActive(simulation, 2));

        simulation.TestSetLaunchingBaseAbms(1);
        FireOnce(simulation);
        Assert.Equal(CartridgeData.InitNumberLaunchAbm, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.ResetReleased | 3, simulation.GameState);

        simulation.TestSetLaunchingBaseAbms(1);
        FireOnce(simulation);
        Assert.Equal(0, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.ResetReleased | 3, simulation.GameState);
        Assert.True(IsActive(simulation, 0));
    }

    [Fact]
    public void Fire_with_an_empty_base_does_not_restock_from_dumps()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetLaunchingBaseAbms(0);
        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(0, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.ResetReleased, simulation.GameState);
        Assert.Equal(0, simulation.AbmAttributes(2));
        Assert.Equal(CartridgeData.SoundAbmExhaustion, simulation.SoundEngineValues);
    }

    [Fact]
    public void Reserve_delay_restock_is_available_to_fire_on_the_same_frame()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetLaunchingBaseAbms(0);
        simulation.TestSetAbmMoveFromReserveDelay(1);
        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(9, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.ResetReleased | 1, simulation.GameState);
        Assert.True(IsActive(simulation, 2));
    }

    [Fact]
    public void Expert_steps_one_pixel_and_amateur_steps_two()
    {
        var expert = StartPlayableWave();
        expert.TestSetTargetControl(CartridgeData.XMid, 20);
        ParkAnimationIndexes(expert);
        expert.Tick(new FrameInput(Fire: true, Player0DifficultyA: true));
        Assert.Equal(2, expert.AbmVert(2));
        Assert.Equal(CartridgeData.XMid, expert.AbmHoriz(2));

        var amateur = StartPlayableWave();
        amateur.TestSetTargetControl(CartridgeData.XMid, 20);
        ParkAnimationIndexes(amateur);
        amateur.Tick(new FrameInput(Fire: true));
        Assert.Equal(3, amateur.AbmVert(2));
    }

    [Fact]
    public void Player_two_uses_the_player_one_difficulty_switch()
    {
        var simulation = StartPlayableWave(0x18);
        simulation.TestSetCurrentPlayer(1);
        simulation.TestSetTargetControl(CartridgeData.XMid, 20);
        ParkAnimationIndexes(simulation);
        simulation.Tick(new FrameInput(Fire: true, Player1DifficultyA: true));
        Assert.Equal(2, simulation.AbmVert(2));
    }

    [Fact]
    public void Straight_up_expert_shot_explodes_on_the_target()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetTargetControl(CartridgeData.XMid, 51);
        ParkAnimationIndexes(simulation);
        simulation.Tick(new FrameInput(Fire: true, Player0DifficultyA: true));
        for (var i = 0; i < 49; i++)
        {
            simulation.Tick(new FrameInput(Fire: true, Player0DifficultyA: true));
        }

        Assert.Equal(
            CartridgeData.AbmActive | CartridgeData.AbmVertDistanceGreater | CartridgeData.AbmExplodingFlag,
            simulation.AbmAttributes(2));
        Assert.Equal(CartridgeData.XMid, simulation.AbmHoriz(2));
        Assert.Equal(51, simulation.AbmVert(2));
        Assert.Equal(CartridgeData.XMid - CartridgeData.AbmExplosionPositionOffset, simulation.AbmExplosionHoriz(2));
        Assert.Equal(51 - CartridgeData.AbmExplosionPositionOffset, simulation.AbmExplosionVert(2));
    }

    [Fact]
    public void Explosion_graphic_covers_the_target_not_the_groundward_side()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetTargetControl(CartridgeData.XMid, 51);
        ParkAnimationIndexes(simulation);
        simulation.Tick(new FrameInput(Fire: true, Player0DifficultyA: true));
        TickUntil(simulation, s => (s.AbmAttributes(2) & CartridgeData.AbmExplodingFlag) != 0, expertHold: true);
        simulation.TestSetCurrentIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetAlternateIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetCurrentIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.TestSetAlternateIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.TestSetFrameCount(0x0A);
        simulation.Tick(new FrameInput(Player0DifficultyA: true));

        uint blast = AtariPalette.Argb(simulation.ExplodingAbmColor);
        int targetY = Rasterizer.MissileFieldRasterY(51);
        int belowY = Rasterizer.MissileFieldRasterY(
            (byte)(51 - CartridgeData.AbmExplosionPositionOffset - CartridgeData.AbmExplosionPositionOffset));
        int blastX = CartridgeData.XMid - CartridgeData.AbmExplosionPositionOffset + 3;
        Assert.Equal(blast, simulation.RasterArgb[(targetY * Simulation.RasterWidth) + blastX]);
        Assert.NotEqual(blast, simulation.RasterArgb[(belowY * Simulation.RasterWidth) + blastX]);
    }

    [Fact]
    public void Large_explosion_is_two_clocks_wide_and_five_clocks_left()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetTargetControl(CartridgeData.XMid, 51);
        ParkAnimationIndexes(simulation);
        simulation.Tick(new FrameInput(Fire: true, Player0DifficultyA: true));
        TickUntil(simulation, s => (s.AbmAttributes(2) & CartridgeData.AbmExplodingFlag) != 0, expertHold: true);
        simulation.TestSetCurrentIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetAlternateIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetCurrentIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.TestSetAlternateIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.TestSetAbmAnimationIndex(2, 7);
        simulation.TestSetFrameCount(1);
        simulation.Tick(new FrameInput(Player0DifficultyA: true));

        uint blast = AtariPalette.Argb(simulation.ExplodingAbmColor);
        int y = Rasterizer.MissileFieldRasterY(51);
        int left = CartridgeData.XMid - CartridgeData.AbmExplosionPositionOffset - CartridgeData.LargeExplosionHorizAdjust;
        int right = left + (8 * CartridgeData.LargeExplosionBitWidth) - 1;
        Assert.Equal(blast, simulation.RasterArgb[(y * Simulation.RasterWidth) + left]);
        Assert.Equal(blast, simulation.RasterArgb[(y * Simulation.RasterWidth) + right]);
        Assert.NotEqual(blast, simulation.RasterArgb[(y * Simulation.RasterWidth) + (left - 1)]);
        Assert.NotEqual(blast, simulation.RasterArgb[(y * Simulation.RasterWidth) + (right + 1)]);
    }

    [Fact]
    public void Target_right_of_midline_starts_at_eighty()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetTargetControl(100, 11);
        ParkAnimationIndexes(simulation);
        simulation.Tick(new FrameInput(Fire: true, Player0DifficultyA: true));
        Assert.Equal(CartridgeData.AbmActive, simulation.AbmAttributes(2));
        Assert.Equal(81, simulation.AbmHoriz(2));
        Assert.Equal(CartridgeData.InitAbmVertPosition, simulation.AbmVert(2));
    }

    [Fact]
    public void Target_left_of_midline_steps_from_seventy_nine()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetTargetControl(50, 11);
        ParkAnimationIndexes(simulation);
        simulation.Tick(new FrameInput(Fire: true, Player0DifficultyA: true));
        Assert.Equal(CartridgeData.AbmActive, simulation.AbmAttributes(2));
        Assert.Equal(78, simulation.AbmHoriz(2));
        Assert.Equal(CartridgeData.InitAbmVertPosition, simulation.AbmVert(2));
    }

    [Fact]
    public void Amateur_overshoots_when_the_remainder_is_odd()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetTargetControl(CartridgeData.XMid, 10);
        ParkAnimationIndexes(simulation);
        for (var i = 0; i < 5; i++)
        {
            simulation.Tick(new FrameInput(Fire: true));
        }

        Assert.Equal(
            CartridgeData.AbmActive | CartridgeData.AbmVertDistanceGreater | CartridgeData.AbmExplodingFlag,
            simulation.AbmAttributes(2));
        Assert.Equal(11, simulation.AbmVert(2));
    }

    [Fact]
    public void Exploding_slot_is_cleared_after_sixteen_animation_steps()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetTargetControl(CartridgeData.XMid, 10);
        ParkAnimationIndexes(simulation);
        simulation.Tick(new FrameInput(Fire: true, Player0DifficultyA: true));
        TickUntil(simulation, s => (s.AbmAttributes(2) & CartridgeData.AbmExplodingFlag) != 0, expertHold: true);
        Assert.True(
            simulation.AbmAnimationIndex(2) == 0
            || ((simulation.FrameCount & 7) == 0 && simulation.AbmAnimationIndex(2) == 1));

        TickUntil(simulation, s => (s.AbmAttributes(2) & CartridgeData.AbmActive) == 0, maxFrames: 16 * 8 + 8);
        Assert.Equal(0, simulation.AbmAttributes(2));
        Assert.Equal(CartridgeData.XMid, simulation.AbmHoriz(2));
        Assert.Equal(CartridgeData.InitAbmVertPosition, simulation.AbmVert(2));
        Assert.Equal(CartridgeData.AbmExplosionAnimationLength, simulation.AbmAnimationIndex(2));
    }

    [Fact]
    public void Animation_index_sixteen_clears_an_in_flight_slot()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetTargetControl(CartridgeData.XMid, 51);
        ParkAnimationIndexes(simulation);
        simulation.Tick(new FrameInput(Fire: true, Player0DifficultyA: true));
        Assert.True(IsActive(simulation, 2));
        simulation.TestSetAbmAnimationIndex(2, 15);
        TickUntil(simulation, s => (s.FrameCount & 7) == 7);
        simulation.Tick(new FrameInput(Player0DifficultyA: true));
        Assert.Equal(0, simulation.AbmAttributes(2));
        Assert.Equal(CartridgeData.XMid, simulation.AbmHoriz(2));
        Assert.Equal(CartridgeData.InitAbmVertPosition, simulation.AbmVert(2));
        Assert.Equal(CartridgeData.AbmExplosionAnimationLength, simulation.AbmAnimationIndex(2));
    }

    [Fact]
    public void Launched_abm_index_decrements_and_wraps_from_zero_to_two()
    {
        var simulation = StartPlayableWave();
        byte index = simulation.LaunchedAbmIndex;
        simulation.Tick(FrameInput.None);
        byte expected = index == 0 ? (byte)(CartridgeData.MaxLaunchedAbm - 1) : (byte)(index - 1);
        Assert.Equal(expected, simulation.LaunchedAbmIndex);
        for (var i = 0; i < 3; i++)
        {
            index = simulation.LaunchedAbmIndex;
            simulation.Tick(FrameInput.None);
            expected = index == 0 ? (byte)(CartridgeData.MaxLaunchedAbm - 1) : (byte)(index - 1);
            Assert.Equal(expected, simulation.LaunchedAbmIndex);
        }
    }

    [Fact]
    public void World_explosion_skips_launch_but_still_rotates_the_index()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetGameOptions(CartridgeData.WorldExplosion);
        byte index = simulation.LaunchedAbmIndex;
        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(0, simulation.AbmAttributes(2));
        byte expected = index == 0 ? (byte)(CartridgeData.MaxLaunchedAbm - 1) : (byte)(index - 1);
        Assert.Equal(expected, simulation.LaunchedAbmIndex);
    }

    [Fact]
    public void Launch_does_not_replace_a_higher_priority_right_channel_sound()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundAbmExploding);
        simulation.Tick(new FrameInput(Fire: true));
        Assert.True(IsActive(simulation, 2));
        Assert.Equal(CartridgeData.SoundAbmExploding, simulation.SoundEngineValues);
    }

    private static bool IsActive(Simulation simulation, int slot)
        => (simulation.AbmAttributes(slot) & CartridgeData.AbmActive) != 0;

    private static void FireOnce(Simulation simulation)
    {
        simulation.Tick(new FrameInput(Fire: true));
        simulation.Tick(FrameInput.None);
    }

    private static void ParkAnimationIndexes(Simulation simulation)
    {
        for (var slot = 0; slot < CartridgeData.MaxLaunchedAbm; slot++)
        {
            simulation.TestSetAbmAnimationIndex(slot, 200);
        }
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

    private static Simulation StartPlayableWave(int selection = 1)
    {
        var simulation = StartGame(selection);
        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        return simulation;
    }

    private static void TickUntil(
        Simulation simulation,
        Func<Simulation, bool> predicate,
        FrameInput? input = null,
        int maxFrames = 4000,
        bool expertHold = false)
    {
        var frame = expertHold
            ? new FrameInput(Fire: true, Player0DifficultyA: true)
            : input ?? FrameInput.None;
        for (var i = 0; i < maxFrames && !predicate(simulation); i++)
        {
            simulation.Tick(frame);
        }

        Assert.True(predicate(simulation), "condition was not reached");
    }
}
