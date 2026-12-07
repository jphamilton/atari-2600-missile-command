using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class EnemyMissileTests
{
    [Fact]
    public void Swap_exchanges_the_five_pairs_and_ors_size_two_onto_a_cruise_becoming_current()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetIbmFractionalDelay(0);
        simulation.TestSetCurrentIbmNusiz(1);
        simulation.TestSetCurrentIbmVertPos(50);
        simulation.TestSetCurrentIbmHorizPos(10);
        simulation.TestSetCurrentIbmSlopeFraction(3);
        simulation.TestSetCurrentIbmValues(CartridgeData.HmoveLeft1);
        simulation.TestSetAlternateIbmNusiz(CartridgeData.OneCopyNusiz);
        simulation.TestSetAlternateIbmVertPos(40);
        simulation.TestSetAlternateIbmHorizPos(20);
        simulation.TestSetAlternateIbmSlopeFraction(4);
        simulation.TestSetAlternateIbmValues(CartridgeData.HmoveRight1 | CartridgeData.EnemyMissileTypeCruise);

        simulation.Tick(FrameInput.None);

        Assert.Equal(CartridgeData.OneCopyNusiz | CartridgeData.MsblSize2, simulation.CurrentIbmNusiz);
        Assert.Equal(40, simulation.CurrentIbmVertPos);
        Assert.Equal(20, simulation.CurrentIbmHorizPos);
        Assert.Equal(4, simulation.CurrentIbmSlopeFraction);
        Assert.Equal(CartridgeData.HmoveRight1 | CartridgeData.EnemyMissileTypeCruise, simulation.CurrentIbmValues);
        Assert.Equal(1, simulation.AlternateIbmNusiz);
        Assert.Equal(50, simulation.AlternateIbmVertPos);
        Assert.Equal(10, simulation.AlternateIbmHorizPos);
        Assert.Equal(3, simulation.AlternateIbmSlopeFraction);
        Assert.Equal(CartridgeData.HmoveLeft1, simulation.AlternateIbmValues);
    }

    [Fact]
    public void World_explosion_skips_the_swap_and_vertical_step()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetGameOptions(CartridgeData.WorldExplosion);
        simulation.TestSetIbmFractionalDelay(255);
        simulation.TestSetIbmVerticalDelay(0, 255);
        simulation.TestSetIbmVerticalDelay(1, 255);
        simulation.TestSetCurrentIbmNusiz(1);
        simulation.TestSetCurrentIbmVertPos(50);
        simulation.TestSetAlternateIbmNusiz(2);
        simulation.TestSetAlternateIbmVertPos(40);

        simulation.Tick(FrameInput.None);

        Assert.Equal(1, simulation.CurrentIbmNusiz);
        Assert.Equal(50, simulation.CurrentIbmVertPos);
        Assert.Equal(2, simulation.AlternateIbmNusiz);
        Assert.Equal(40, simulation.AlternateIbmVertPos);
    }

    [Fact]
    public void Target_pick_walks_from_random_to_the_next_living_city()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(0);
        simulation.TestSetRemainingCruise(0);
        simulation.TestSetCurrentIbmVertPos(CartridgeData.DestroyedIbmVertPos);
        simulation.TestSetCityGraphicLsb(0, CartridgeData.DestroyedCityLsb);
        simulation.TestSetCityGraphicLsb(1, CartridgeData.DestroyedCityLsb);
        SetRandomSoNextIs(simulation, 0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(2, simulation.CurrentIbmSlopeFraction);
        Assert.NotEqual(CartridgeData.AttractWaveTimer, simulation.WaveTransitionTimer);
    }

    [Fact]
    public void Target_pick_uses_random_when_no_city_is_living()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(0);
        simulation.TestSetRemainingCruise(0);
        simulation.TestSetCurrentIbmVertPos(CartridgeData.DestroyedIbmVertPos);
        for (var city = 0; city < CartridgeData.MaxCities; city++)
        {
            simulation.TestSetCityGraphicLsb(city, CartridgeData.DestroyedCityLsb);
        }

        SetRandomSoNextIs(simulation, 3);
        simulation.Tick(FrameInput.None);
        Assert.Equal(3, simulation.CurrentIbmSlopeFraction);
    }

    [Fact]
    public void Target_pick_keeps_the_base_when_random_is_six_or_seven()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(12);
        SetRandomSoNextIs(simulation, 6);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.OneCopyNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.IbmSpawnVertPos, simulation.CurrentIbmVertPos);
        Assert.True(CartridgeData.TravelsRight(simulation.CurrentIbmValues));
    }

    [Fact]
    public void Spawn_uses_random_for_nusiz_origin_and_decrements_by_copy_count()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(12);
        SetRandomSoNextIs(simulation, 0x18);
        simulation.Tick(FrameInput.None);

        Assert.Equal(3, simulation.CurrentIbmNusiz);
        Assert.Equal(3, CartridgeData.MissileCopyCount(simulation.CurrentIbmNusiz));
        Assert.Equal(9, simulation.RemainingWaveIbms);
        Assert.Equal(24, simulation.CurrentIbmHorizPos);
        Assert.Equal(CartridgeData.IbmSpawnVertPos, simulation.CurrentIbmVertPos);
        Assert.Equal(CartridgeData.HmoveLeft1, simulation.CurrentIbmValues);
        Assert.Equal(0, simulation.CurrentIbmSlopeFraction);
    }

    [Fact]
    public void Spawn_picks_a_cruise_missile_when_random_and_eighteen_is_zero()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(12);
        simulation.TestSetRemainingCruise(1);
        SetRandomSoNextIs(simulation, 0);
        simulation.Tick(FrameInput.None);

        Assert.Equal(CartridgeData.OneCopyNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.EnemyMissileTypeCruise | CartridgeData.HmoveRight1, simulation.CurrentIbmValues);
        Assert.Equal(12, simulation.RemainingWaveIbms);
        Assert.Equal(0, simulation.RemainingWaveCruiseMissiles);
        Assert.Equal(CartridgeData.SoundEnemyCruiseMissile, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.CruiseMissileVerticalDelay(simulation.FrameCount & 1));
    }

    [Fact]
    public void Remaining_below_four_uses_the_final_grouping_table()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(2);
        SetRandomSoNextIs(simulation, 0x18);
        simulation.Tick(FrameInput.None);
        Assert.Equal(2, simulation.CurrentIbmNusiz);
        Assert.Equal(0, simulation.RemainingWaveIbms);
    }

    [Fact]
    public void Random_at_or_above_one_sixty_halves_the_origin()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(12);
        SetRandomSoNextIs(simulation, 200);
        simulation.Tick(FrameInput.None);
        Assert.Equal(100, simulation.CurrentIbmHorizPos);
        Assert.Equal(1, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.HmoveLeft1, simulation.CurrentIbmValues);
    }

    [Fact]
    public void Spawned_group_is_current_this_frame_and_alternate_on_the_next()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(12);
        simulation.TestSetIbmFractionalDelay(0);
        SetRandomSoNextIs(simulation, 0x18);
        simulation.Tick(FrameInput.None);
        Assert.Equal(3, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.IdleNusiz, simulation.AlternateIbmNusiz);
        Assert.Equal(24, simulation.CurrentIbmHorizPos);

        simulation.Tick(FrameInput.None);
        Assert.Equal(3, simulation.AlternateIbmNusiz);
        Assert.Equal(24, simulation.AlternateIbmHorizPos);
        Assert.Equal(CartridgeData.IbmSpawnVertPos, simulation.AlternateIbmVertPos);
        Assert.NotEqual(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
    }

    [Fact]
    public void Parked_vertical_eighty_four_does_not_step()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(0);
        simulation.TestSetRemainingCruise(0);
        simulation.TestSetIbmFractionalDelay(255);
        simulation.TestSetIbmVerticalDelay(0, 255);
        simulation.TestSetIbmVerticalDelay(1, 255);
        simulation.TestSetCurrentIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.TestSetAlternateIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.MissileKernelHeight, simulation.CurrentIbmVertPos);
        Assert.Equal(CartridgeData.MissileKernelHeight, simulation.AlternateIbmVertPos);
    }

    [Fact]
    public void Vertical_step_decrements_current_when_the_delay_add_carries()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetWaveTimer(0);
        simulation.TestSetRemainingCruise(0);
        simulation.TestSetIbmFractionalDelay(255);
        simulation.TestSetIbmVerticalDelay(0, 1);
        simulation.TestSetIbmVerticalDelay(1, 1);
        simulation.TestSetCurrentIbmNusiz(0);
        simulation.TestSetCurrentIbmVertPos(50);
        simulation.TestSetCurrentIbmValues(CartridgeData.HmoveLeft1);
        simulation.TestSetAlternateIbmNusiz(0);
        simulation.TestSetAlternateIbmVertPos(40);
        simulation.TestSetAlternateIbmValues(CartridgeData.HmoveLeft1);

        simulation.Tick(FrameInput.None);

        Assert.Equal(39, simulation.CurrentIbmVertPos);
        Assert.Equal(50, simulation.AlternateIbmVertPos);
    }

    [Fact]
    public void Smart_cruise_climbs_two_when_its_delay_is_nonzero()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetGameVariation(CartridgeData.SmartCruiseMissile);
        simulation.TestSetWaveTimer(0);
        simulation.TestSetRemainingCruise(0);
        simulation.TestSetIbmFractionalDelay(255);
        simulation.TestSetIbmVerticalDelay(0, 1);
        simulation.TestSetIbmVerticalDelay(1, 1);
        simulation.TestSetCruiseMissileVerticalDelay(0, 2);
        simulation.TestSetCruiseMissileVerticalDelay(1, 2);
        simulation.TestSetCurrentIbmNusiz(CartridgeData.OneCopyNusiz);
        simulation.TestSetCurrentIbmVertPos(50);
        simulation.TestSetCurrentIbmValues(CartridgeData.HmoveLeft1);
        simulation.TestSetAlternateIbmNusiz(CartridgeData.OneCopyNusiz | CartridgeData.MsblSize2);
        simulation.TestSetAlternateIbmVertPos(40);
        simulation.TestSetAlternateIbmValues(CartridgeData.HmoveRight1 | CartridgeData.EnemyMissileTypeCruise);

        simulation.Tick(FrameInput.None);

        Assert.Equal(42, simulation.CurrentIbmVertPos);
        Assert.Equal(1, simulation.CruiseMissileVerticalDelay(simulation.FrameCount & 1));
        Assert.Equal(50, simulation.AlternateIbmVertPos);
    }

    [Fact]
    public void Dumb_cruise_descends_even_when_the_climb_delay_is_set()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetGameVariation(0);
        simulation.TestSetWaveTimer(0);
        simulation.TestSetRemainingCruise(0);
        simulation.TestSetIbmFractionalDelay(255);
        simulation.TestSetIbmVerticalDelay(0, 1);
        simulation.TestSetIbmVerticalDelay(1, 1);
        simulation.TestSetCruiseMissileVerticalDelay(0, 2);
        simulation.TestSetCruiseMissileVerticalDelay(1, 2);
        simulation.TestSetCurrentIbmNusiz(0);
        simulation.TestSetCurrentIbmVertPos(50);
        simulation.TestSetCurrentIbmValues(CartridgeData.HmoveLeft1);
        simulation.TestSetAlternateIbmNusiz(CartridgeData.OneCopyNusiz);
        simulation.TestSetAlternateIbmVertPos(40);
        simulation.TestSetAlternateIbmValues(CartridgeData.HmoveRight1 | CartridgeData.EnemyMissileTypeCruise);

        simulation.Tick(FrameInput.None);

        Assert.Equal(39, simulation.CurrentIbmVertPos);
        Assert.Equal(2, simulation.CruiseMissileVerticalDelay(simulation.FrameCount & 1));
    }

    [Fact]
    public void Slope_divide_is_not_floor_dx_times_256_over_83()
    {
        var simulation = new Simulation();
        Assert.Equal(0, simulation.TestSpawnedIbmSlope(80, 80));
        Assert.Equal(173, simulation.TestSpawnedIbmSlope(24, 80));
        Assert.Equal(173, simulation.TestSpawnedIbmSlope(80, 24));
        Assert.Equal(247, simulation.TestSpawnedIbmSlope(0, 80));
        Assert.Equal(56, simulation.TestHorizontalAdjustment(83, 173));
        Assert.Equal(0, simulation.TestHorizontalAdjustment(83, 0));
    }

    [Fact]
    public void Ibm_trail_is_ibm_color_from_the_top_and_the_head_is_the_blink_byte()
    {
        var simulation = LiveIbm(origin: 40, vert: 50, slope: 0, nusiz: 0, CartridgeData.HmoveLeft1);
        uint trail = AtariPalette.Argb(simulation.IbmColor);
        uint head = AtariPalette.Argb(simulation.EnemyMissileColor);
        uint sky = AtariPalette.Argb(simulation.SkyColor);

        Assert.NotEqual(trail, head);
        Assert.Equal(trail, MissileFieldPixel(simulation, 40, CartridgeData.IbmSpawnVertPos));
        Assert.Equal(trail, MissileFieldPixel(simulation, 40, 70));
        Assert.Equal(head, MissileFieldPixel(simulation, 40, 50));
        Assert.Equal(sky, MissileFieldPixel(simulation, 40, 40));
    }

    [Fact]
    public void Ibm_trail_uses_the_same_slope_reconstruction_as_collision()
    {
        byte slope = 173;
        var simulation = LiveIbm(origin: 40, vert: 50, slope, nusiz: 0, CartridgeData.HmoveRight1);
        byte topAdjustment = simulation.TestHorizontalAdjustment(0, slope);
        byte midAdjustment = simulation.TestHorizontalAdjustment(
            (byte)(CartridgeData.IbmSlopeDivisor - 70),
            slope);
        byte headAdjustment = simulation.TestHorizontalAdjustment(
            (byte)(CartridgeData.IbmSlopeDivisor - 50),
            slope);
        uint trail = AtariPalette.Argb(simulation.IbmColor);
        uint head = AtariPalette.Argb(simulation.EnemyMissileColor);

        Assert.Equal(trail, MissileFieldPixel(simulation, (byte)(40 + topAdjustment), CartridgeData.IbmSpawnVertPos));
        Assert.Equal(trail, MissileFieldPixel(simulation, (byte)(40 + midAdjustment), 70));
        Assert.Equal(head, MissileFieldPixel(simulation, (byte)(40 + headAdjustment), 50));
    }

    [Fact]
    public void Ibm_group_draws_a_trail_for_each_copy()
    {
        var simulation = LiveIbm(origin: 40, vert: 60, slope: 0, nusiz: 1, CartridgeData.HmoveLeft1);
        uint trail = AtariPalette.Argb(simulation.IbmColor);
        Assert.Equal(trail, MissileFieldPixel(simulation, 40, CartridgeData.IbmSpawnVertPos));
        Assert.Equal(trail, MissileFieldPixel(simulation, 56, CartridgeData.IbmSpawnVertPos));
    }

    [Fact]
    public void Cruise_missile_has_no_trail()
    {
        var simulation = LiveIbm(
            origin: 40,
            vert: 50,
            slope: 0,
            nusiz: CartridgeData.OneCopyNusiz,
            CartridgeData.HmoveRight1 | CartridgeData.EnemyMissileTypeCruise);
        uint sky = AtariPalette.Argb(simulation.SkyColor);
        uint head = AtariPalette.Argb(simulation.EnemyMissileColor);

        Assert.Equal(sky, MissileFieldPixel(simulation, 40, CartridgeData.IbmSpawnVertPos));
        Assert.Equal(sky, MissileFieldPixel(simulation, 40, 70));
        Assert.Equal(head, MissileFieldPixel(simulation, 40, 50));
        Assert.Equal(head, MissileFieldPixel(simulation, 41, 50));
    }

    [Fact]
    public void Spawn_stores_the_double_divide_slope_for_a_right_traveling_group()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(12);
        SetRandomSoNextIs(simulation, 0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.CurrentIbmHorizPos);
        Assert.True(CartridgeData.TravelsRight(simulation.CurrentIbmValues));
        Assert.Equal(simulation.TestSpawnedIbmSlope(0, 24), simulation.CurrentIbmSlopeFraction);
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

    private static Simulation StartInitializedWave()
    {
        var simulation = StartGame(1);
        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        return simulation;
    }

    private static Simulation LiveIbm(byte origin, byte vert, byte slope, byte nusiz, byte values)
    {
        var simulation = StartInitializedWave();
        simulation.TestSetIbmFractionalDelay(0);
        simulation.TestSetIbmVerticalDelay(0, 0);
        simulation.TestSetIbmVerticalDelay(1, 0);
        simulation.TestSetCurrentIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetCurrentIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.TestSetCurrentIbmValues(0);
        simulation.TestSetAlternateIbmNusiz(nusiz);
        simulation.TestSetAlternateIbmVertPos(vert);
        simulation.TestSetAlternateIbmHorizPos(origin);
        simulation.TestSetAlternateIbmSlopeFraction(slope);
        simulation.TestSetAlternateIbmValues(values);
        simulation.Tick(FrameInput.None);
        Assert.Equal(vert, simulation.CurrentIbmVertPos);
        Assert.Equal(origin, simulation.CurrentIbmHorizPos);
        return simulation;
    }

    private static uint MissileFieldPixel(Simulation simulation, byte x, byte simY)
    {
        int y = Rasterizer.MissileFieldRasterY(simY);
        return simulation.RasterArgb[(y * Simulation.RasterWidth) + x];
    }

    private static Simulation IdleBothSlots(Simulation simulation)
    {
        simulation.TestSetCurrentIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetAlternateIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetCurrentIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.TestSetAlternateIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.TestSetCurrentIbmValues(0);
        simulation.TestSetAlternateIbmValues(0);
        return simulation;
    }

    private static void SetRandomSoNextIs(Simulation simulation, byte value)
    {
        var probe = new Simulation();
        for (var hi = 0; hi < 256; hi++)
        {
            for (var lo = 0; lo < 256; lo++)
            {
                probe.TestSetRandom((byte)lo, (byte)hi);
                if (probe.TestNextRandom() != value)
                {
                    continue;
                }

                simulation.TestSetRandom((byte)lo, (byte)hi);
                return;
            }
        }

        Assert.Fail($"no seed produces random {value}");
    }

    private static void TickUntil(Simulation simulation, Func<Simulation, bool> predicate, int maxFrames = 4000)
    {
        for (var i = 0; i < maxFrames && !predicate(simulation); i++)
        {
            simulation.Tick(FrameInput.None);
        }

        Assert.True(predicate(simulation), "condition was not reached");
    }
}
