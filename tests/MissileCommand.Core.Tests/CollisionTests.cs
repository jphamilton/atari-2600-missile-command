using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class CollisionTests
{
    [Theory]
    [InlineData(0, 0, 0, 0, 0)]
    [InlineData(4, 0, 0, 0, 4)]
    [InlineData(7, 0, 0, 0, 7)]
    [InlineData(8, 5, 0, 0, 9)]
    [InlineData(0, 8, 0, 0, 8)]
    [InlineData(8, 8, 0, 0, 11)]
    [InlineData(7, 7, 0, 0, 8)]
    public void Collision_box_is_floor_three_times_floor_min_over_four_over_two_plus_max(
        byte abmX,
        byte abmY,
        byte copyX,
        byte copyY,
        byte box)
    {
        var simulation = new Simulation();
        Assert.Equal(box, simulation.TestCollisionBoxArea(abmX, abmY, copyX, copyY));
    }

    [Fact]
    public void Overlapping_explosion_destroys_a_one_copy_ibm_and_parks_at_eighty_five()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 50, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 50, 50, 0);
        simulation.Tick(FrameInput.None);

        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.DestroyedIbmVertPos, simulation.CurrentIbmVertPos);
        Assert.Equal(0x25, simulation.Score[0]);
        Assert.Equal(CartridgeData.SoundAbmExploding, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.ExplosionAudioValues);
    }

    [Fact]
    public void Explosion_uses_the_in_flight_position_not_the_graphic_minus_four()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 50, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 50, 50, 0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
    }

    [Fact]
    public void A_copy_outside_the_explosion_area_is_not_destroyed()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 50, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 70, 50, 7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.OneCopyNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(50, simulation.CurrentIbmVertPos);
        Assert.Equal(0, simulation.Score[0]);
    }

    [Fact]
    public void Only_the_rotated_abm_slot_is_tested()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 50, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(1, 50, 50, 7);
        simulation.TestSetLaunchedAbmIndex(0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(2, simulation.LaunchedAbmIndex);
        Assert.Equal(CartridgeData.OneCopyNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(0, simulation.Score[0]);
    }

    [Fact]
    public void Two_close_right_copy_peels_to_one_without_shifting_origin()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, 1, 10, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 26, 50, 7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.OneCopyNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(10, simulation.CurrentIbmHorizPos);
        Assert.Equal(50, simulation.CurrentIbmVertPos);
        Assert.Equal(0x25, simulation.Score[0]);
    }

    [Fact]
    public void Two_close_left_copy_peels_to_one_and_shifts_origin_by_sixteen()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, 1, 10, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 10, 50, 7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.OneCopyNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(26, simulation.CurrentIbmHorizPos);
        Assert.Equal(50, simulation.CurrentIbmVertPos);
    }

    [Fact]
    public void Two_close_group_hit_on_both_copies_stays_live_with_one()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, 1, 10, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 18, 50, 7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.OneCopyNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(26, simulation.CurrentIbmHorizPos);
        Assert.Equal(50, simulation.CurrentIbmVertPos);
        Assert.Equal(0x50, simulation.Score[0]);
        Assert.NotEqual(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
    }

    [Fact]
    public void Three_medium_middle_copy_peels_to_two_wide()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, 6, 10, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 42, 50, 7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(4, simulation.CurrentIbmNusiz);
        Assert.Equal(10, simulation.CurrentIbmHorizPos);
        Assert.Equal(50, simulation.CurrentIbmVertPos);
    }

    [Fact]
    public void Ground_hit_destroys_the_city_and_parks_without_peeling()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 24, 0, 0, CartridgeData.HmoveLeft1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.CityExplosion0Lsb, simulation.CityGraphicLsb(0));
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(1));
        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.DestroyedIbmVertPos, simulation.CurrentIbmVertPos);
        Assert.Equal(CartridgeData.SoundCityExplosion, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
    }

    [Fact]
    public void Ground_miss_still_parks_the_slot()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 0, 0, 0, CartridgeData.HmoveLeft1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(0));
        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.DestroyedIbmVertPos, simulation.CurrentIbmVertPos);
        Assert.Equal(CartridgeData.InitNumberLaunchAbm, simulation.LaunchingBaseAbms);
    }

    [Fact]
    public void Ground_does_not_peel_so_two_copies_can_each_destroy_a_city()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, 2, 24, 0, 0, CartridgeData.HmoveLeft1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.CityExplosion0Lsb, simulation.CityGraphicLsb(0));
        Assert.Equal(CartridgeData.CityExplosion0Lsb, simulation.CityGraphicLsb(2));
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(1));
        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.DestroyedIbmVertPos, simulation.CurrentIbmVertPos);
    }

    [Fact]
    public void Ground_copy_at_the_base_zeros_abms()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 80, 0, 0, CartridgeData.HmoveLeft1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.AbmReserveMoveDelay, simulation.AbmMoveFromReserveDelay);
        Assert.Equal(CartridgeData.SoundWorldExplosion, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(2));
        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
    }

    [Fact]
    public void Ground_uses_slope_adjustment_for_copy_x()
    {
        var simulation = CollisionSetup();
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 0, 0, 173, CartridgeData.HmoveRight1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(56, simulation.TestHorizontalAdjustment(83, 173));
        Assert.Equal(CartridgeData.CityExplosion0Lsb, simulation.CityGraphicLsb(2));
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(0));
    }

    [Fact]
    public void Smart_cruise_in_range_with_box_at_least_three_climbs()
    {
        var simulation = CollisionSetup();
        simulation.TestSetGameVariation(CartridgeData.SmartCruiseMissile);
        PlaceAlternateCruise(simulation, 50, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 53, 50, 7);
        simulation.Tick(FrameInput.None);

        Assert.Equal(3, simulation.TestCollisionBoxArea(53, 50, 50, 50));
        Assert.NotEqual(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(50, simulation.CurrentIbmVertPos);
        Assert.Equal(CartridgeData.SmartCruiseVerticalDelay, simulation.CruiseMissileVerticalDelay(simulation.FrameCount & 1));
        Assert.Equal(0, simulation.Score[0]);
    }

    [Fact]
    public void Smart_cruise_in_range_with_box_below_three_is_destroyed()
    {
        var simulation = CollisionSetup();
        simulation.TestSetGameVariation(CartridgeData.SmartCruiseMissile);
        PlaceAlternateCruise(simulation, 50, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 52, 50, 7);
        simulation.Tick(FrameInput.None);

        Assert.Equal(2, simulation.TestCollisionBoxArea(52, 50, 50, 50));
        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.DestroyedIbmVertPos, simulation.CurrentIbmVertPos);
        Assert.Equal(0x25, simulation.Score[0]);
        Assert.Equal(0x01, simulation.Score[2]);
        Assert.Equal(0, simulation.CruiseMissileVerticalDelay(simulation.FrameCount & 1));
    }

    [Fact]
    public void Dumb_cruise_never_climbs()
    {
        var simulation = CollisionSetup();
        simulation.TestSetGameVariation(0);
        PlaceAlternateCruise(simulation, 50, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 53, 50, 7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(0x25, simulation.Score[0]);
        Assert.Equal(0x01, simulation.Score[2]);
        Assert.Equal(0, simulation.CruiseMissileVerticalDelay(simulation.FrameCount & 1));
    }

    [Fact]
    public void Ibm_never_climbs()
    {
        var simulation = CollisionSetup();
        simulation.TestSetGameVariation(CartridgeData.SmartCruiseMissile);
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 50, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 53, 50, 7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(0x25, simulation.Score[0]);
        Assert.Equal(0, simulation.Score[2]);
    }

    [Fact]
    public void City_explosion_sound_is_kept_on_a_kill()
    {
        var simulation = CollisionSetup();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundCityExplosion);
        simulation.TestSetExplosionAudio(CartridgeData.CityExplosionEnvelope);
        PlaceAlternateIbm(simulation, CartridgeData.OneCopyNusiz, 50, 50, 0, CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 50, 50, 7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.SoundCityExplosion, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.CityExplosionEnvelope - 1, simulation.ExplosionAudioValues);
        Assert.Equal(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
    }

    [Fact]
    public void Idle_nusiz_during_transition_still_runs_the_explosion_test()
    {
        var simulation = CollisionSetup();
        simulation.TestSetWaveTimer(CartridgeData.AttractWaveTimer);
        simulation.TestSetCurrentIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetAlternateIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetAlternateIbmVertPos(50);
        simulation.TestSetAlternateIbmHorizPos(50);
        simulation.TestSetAlternateIbmSlopeFraction(0);
        simulation.TestSetAlternateIbmValues(CartridgeData.HmoveLeft1);
        simulation.TestSetAbmExploding(2, 50, 50, 7);
        simulation.Tick(FrameInput.None);
        Assert.NotEqual(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(0x25, simulation.Score[0]);
    }

    private static Simulation CollisionSetup()
    {
        var simulation = StartInitializedWave();
        IdleBothSlots(simulation);
        simulation.TestSetIbmFractionalDelay(0);
        simulation.TestSetIbmVerticalDelay(0, 0);
        simulation.TestSetIbmVerticalDelay(1, 0);
        simulation.TestSetCruiseMissileVerticalDelay(0, 0);
        simulation.TestSetCruiseMissileVerticalDelay(1, 0);
        simulation.TestSetFrameCount(0);
        simulation.TestSetLaunchedAbmIndex(0);
        return simulation;
    }

    private static void PlaceAlternateIbm(
        Simulation simulation,
        byte nusiz,
        byte horiz,
        byte vert,
        byte slope,
        byte direction)
    {
        simulation.TestSetAlternateIbmNusiz(nusiz);
        simulation.TestSetAlternateIbmHorizPos(horiz);
        simulation.TestSetAlternateIbmVertPos(vert);
        simulation.TestSetAlternateIbmSlopeFraction(slope);
        simulation.TestSetAlternateIbmValues(direction);
    }

    private static void PlaceAlternateCruise(
        Simulation simulation,
        byte horiz,
        byte vert,
        byte slope,
        byte direction)
    {
        simulation.TestSetAlternateIbmNusiz(CartridgeData.OneCopyNusiz);
        simulation.TestSetAlternateIbmHorizPos(horiz);
        simulation.TestSetAlternateIbmVertPos(vert);
        simulation.TestSetAlternateIbmSlopeFraction(slope);
        simulation.TestSetAlternateIbmValues((byte)(direction | CartridgeData.EnemyMissileTypeCruise));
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

    private static void TickUntil(Simulation simulation, Func<Simulation, bool> predicate, int maxFrames = 4000)
    {
        for (var i = 0; i < maxFrames && !predicate(simulation); i++)
        {
            simulation.Tick(FrameInput.None);
        }

        Assert.True(predicate(simulation), "condition was not reached");
    }
}
