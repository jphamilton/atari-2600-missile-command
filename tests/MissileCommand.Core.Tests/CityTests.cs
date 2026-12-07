using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class CityTests
{
    [Fact]
    public void Object_horizontal_positions_match_the_city_and_base_table()
    {
        var simulation = new Simulation();
        Assert.Equal(24, simulation.ObjectHorizontalPosition(0));
        Assert.Equal(40, simulation.ObjectHorizontalPosition(1));
        Assert.Equal(56, simulation.ObjectHorizontalPosition(2));
        Assert.Equal(106, simulation.ObjectHorizontalPosition(3));
        Assert.Equal(122, simulation.ObjectHorizontalPosition(4));
        Assert.Equal(138, simulation.ObjectHorizontalPosition(5));
        Assert.Equal(80, simulation.ObjectHorizontalPosition(CartridgeData.MissileBaseIndex));
        Assert.Equal(80, simulation.ObjectHorizontalPosition(7));
    }

    [Fact]
    public void First_attract_frame_writes_living_city_pointers_and_intact_array()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        for (var city = 0; city < CartridgeData.MaxCities; city++)
        {
            Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(city));
            Assert.Equal(CartridgeData.CitySpriteMsb, simulation.CityGraphicMsb(city));
        }

        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
        Assert.Equal(0, simulation.Player2CityArray);
    }

    [Fact]
    public void Hit_on_a_living_city_stores_explosion_zero_and_city_sound()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundBeginningWaveAlarm);
        simulation.TestHitCity(2);
        Assert.Equal(CartridgeData.CityExplosion0Lsb, simulation.CityGraphicLsb(2));
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(0));
        Assert.Equal(
            CartridgeData.SoundBeginningWaveAlarm | CartridgeData.SoundCityExplosion,
            simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.CityExplosionEnvelope, simulation.ExplosionAudioValues);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
    }

    [Fact]
    public void Hit_on_rubble_stores_explosion_two_without_city_sound()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetCityGraphicLsb(1, CartridgeData.DestroyedCityLsb);
        simulation.TestSetSoundEngineValues(CartridgeData.SoundBeginningWaveAlarm);
        simulation.TestSetExplosionAudio(0);
        simulation.TestHitCity(1);
        Assert.Equal(CartridgeData.CityExplosion2Lsb, simulation.CityGraphicLsb(1));
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarm, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.ExplosionAudioValues);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
    }

    [Fact]
    public void Hit_on_an_exploding_city_restarts_at_explosion_zero()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetCityGraphicLsb(0, CartridgeData.CityExplosion2Lsb);
        simulation.TestHitCity(0);
        Assert.Equal(CartridgeData.CityExplosion0Lsb, simulation.CityGraphicLsb(0));
        Assert.Equal(CartridgeData.SoundCityExplosion, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.CityExplosionEnvelope, simulation.ExplosionAudioValues);
    }

    [Fact]
    public void City_explosion_advances_nine_bytes_every_sixteen_frames_until_rubble()
    {
        var simulation = StartInitializedWave();
        simulation.TestHitCity(4);
        TickUntil(simulation, s => s.CityGraphicLsb(4) != CartridgeData.CityExplosion0Lsb, 16);
        Assert.Equal(
            (byte)(CartridgeData.CityExplosion0Lsb + CartridgeData.CityHeight),
            simulation.CityGraphicLsb(4));

        TickUntil(simulation, s => s.CityGraphicLsb(4) == CartridgeData.DestroyedCityLsb, 16 * 5);
        Assert.Equal(CartridgeData.DestroyedCityLsb, simulation.CityGraphicLsb(4));
        byte rubble = simulation.CityGraphicLsb(4);
        TickUntilFrameMod16(simulation);
        simulation.Tick(FrameInput.None);
        Assert.Equal(rubble, simulation.CityGraphicLsb(4));
    }

    [Fact]
    public void Living_rubble_and_initials_pointers_are_not_advanced()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetCityGraphicLsb(0, CartridgeData.DestroyedCityLsb);
        simulation.TestSetCityGraphicLsb(5, CartridgeData.ProgrammerInitialsLsb);
        TickUntilFrameMod16(simulation);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(1));
        Assert.Equal(CartridgeData.DestroyedCityLsb, simulation.CityGraphicLsb(0));
        Assert.Equal(CartridgeData.ProgrammerInitialsLsb, simulation.CityGraphicLsb(5));
    }

    [Fact]
    public void Rubble_hit_reaches_rubble_in_three_explosion_steps()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetCityGraphicLsb(3, CartridgeData.DestroyedCityLsb);
        simulation.TestHitCity(3);
        Assert.Equal(CartridgeData.CityExplosion2Lsb, simulation.CityGraphicLsb(3));
        TickUntil(simulation, s => s.CityGraphicLsb(3) == CartridgeData.DestroyedCityLsb, 16 * 4);
        Assert.Equal(CartridgeData.DestroyedCityLsb, simulation.CityGraphicLsb(3));
    }

    [Fact]
    public void Wave_end_snapshots_living_bits_left_to_right_into_the_city_array()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetCityGraphicLsb(0, CartridgeData.CityExplosion0Lsb);
        simulation.TestSetCityGraphicLsb(2, CartridgeData.DestroyedCityLsb);
        simulation.TestSetCityGraphicLsb(5, CartridgeData.ProgrammerInitialsLsb);
        EndWave(simulation);
        Assert.Equal(0b010110, simulation.Player1CityArray);
    }

    [Fact]
    public void Continue_rebuilds_city_lsbs_from_the_current_player_array()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetPlayer1CityArray(0b0010_0001);
        simulation.TestSetCityGraphicLsb(1, CartridgeData.CityExplosion0Lsb);
        simulation.TestSetCityGraphicPointerLsbValues();
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(0));
        Assert.Equal(CartridgeData.DestroyedCityLsb, simulation.CityGraphicLsb(1));
        Assert.Equal(CartridgeData.DestroyedCityLsb, simulation.CityGraphicLsb(2));
        Assert.Equal(CartridgeData.DestroyedCityLsb, simulation.CityGraphicLsb(3));
        Assert.Equal(CartridgeData.DestroyedCityLsb, simulation.CityGraphicLsb(4));
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(5));
    }

    [Fact]
    public void Hit_on_the_base_zeros_abms_and_starts_the_reserve_delay()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundBeginningWaveAlarm);
        byte cities = simulation.Player1CityArray;
        simulation.TestHitMissileBase();
        Assert.Equal(0, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.AbmReserveMoveDelay, simulation.AbmMoveFromReserveDelay);
        Assert.Equal(
            CartridgeData.SoundBeginningWaveAlarm | CartridgeData.SoundWorldExplosion,
            simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.WorldExplosionEnvelope, simulation.ExplosionAudioValues);
        Assert.Equal(cities, simulation.Player1CityArray);
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(0));
        Assert.Equal(0, simulation.GameOptions & CartridgeData.WorldExplosion);
        Assert.True((sbyte)simulation.WaveTransitionTimer >= 0);
    }

    [Fact]
    public void Base_hit_restocks_from_a_dump_after_thirty_two_frames()
    {
        var simulation = StartInitializedWave();
        simulation.TestHitMissileBase();
        for (var i = 0; i < CartridgeData.AbmReserveMoveDelay; i++)
        {
            Assert.Equal(0, simulation.LaunchingBaseAbms);
            simulation.Tick(FrameInput.None);
        }

        Assert.Equal(CartridgeData.InitNumberLaunchAbm, simulation.LaunchingBaseAbms);
        Assert.Equal(0, simulation.AbmMoveFromReserveDelay);
        Assert.Equal(CartridgeData.ResetReleased | 1, simulation.GameState);
    }

    [Theory]
    [InlineData(0, 20, false)]
    [InlineData(0, 21, true)]
    [InlineData(0, 28, true)]
    [InlineData(0, 29, false)]
    [InlineData(6, 76, false)]
    [InlineData(6, 77, true)]
    [InlineData(6, 84, true)]
    [InlineData(6, 85, false)]
    public void Ground_hit_box_is_open_on_the_left_and_closed_on_the_right(
        int objectIndex,
        byte copyX,
        bool hits)
    {
        var simulation = new Simulation();
        Assert.Equal(hits, simulation.TestCopyHitsPlanetObject(copyX, objectIndex));
    }

    [Fact]
    public void A_copy_at_a_city_x_destroys_that_city_and_not_the_base()
    {
        var simulation = StartInitializedWave();
        simulation.TestHitPlanetObjectsAt(24);
        Assert.Equal(CartridgeData.CityExplosion0Lsb, simulation.CityGraphicLsb(0));
        Assert.Equal(CartridgeData.InitNumberLaunchAbm, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.SoundCityExplosion, simulation.SoundEngineValues);
    }

    [Fact]
    public void Missile_base_pyramid_is_symmetric_playfield_around_midline()
    {
        var simulation = StartInitializedWave();
        uint mountain = AtariPalette.Argb(simulation.MissileBaseColor);
        uint sky = AtariPalette.Argb(simulation.SkyColor);

        Assert.Equal(mountain, Pixel(simulation, 76, Rasterizer.CityTop));
        Assert.Equal(mountain, Pixel(simulation, 83, Rasterizer.CityTop));
        Assert.Equal(sky, Pixel(simulation, 75, Rasterizer.CityTop));
        Assert.Equal(sky, Pixel(simulation, 84, Rasterizer.CityTop));

        int baseRow = Rasterizer.CityTop + CartridgeData.CityHeight - 1;
        Assert.Equal(mountain, Pixel(simulation, 68, baseRow));
        Assert.Equal(mountain, Pixel(simulation, 91, baseRow));
        Assert.Equal(sky, Pixel(simulation, 67, baseRow));
        Assert.Equal(sky, Pixel(simulation, 92, baseRow));
    }

    [Fact]
    public void City_band_has_playfield_shoulders_at_both_edges()
    {
        var simulation = StartInitializedWave();
        uint mountain = AtariPalette.Argb(simulation.MissileBaseColor);
        uint sky = AtariPalette.Argb(simulation.SkyColor);
        Assert.Equal(mountain, Pixel(simulation, 0, Rasterizer.CityTop));
        Assert.Equal(mountain, Pixel(simulation, 7, Rasterizer.CityTop));
        Assert.Equal(sky, Pixel(simulation, 8, Rasterizer.CityTop));
        Assert.Equal(mountain, Pixel(simulation, 152, Rasterizer.CityTop));
        Assert.Equal(mountain, Pixel(simulation, 159, Rasterizer.CityTop));
        Assert.Equal(sky, Pixel(simulation, 151, Rasterizer.CityTop));
    }

    [Fact]
    public void Spare_dumps_start_one_line_below_the_solid_ground()
    {
        var simulation = StartInitializedWave();
        uint ground = AtariPalette.Argb(simulation.MissileBaseColor);
        uint sky = AtariPalette.Argb(simulation.SkyColor);
        Assert.Equal(ground, Pixel(simulation, 4, Rasterizer.GroundTop));
        Assert.Equal(sky, Pixel(simulation, 4, Rasterizer.DumpTop));
        Assert.Equal(ground, Pixel(simulation, 4, Rasterizer.DumpTop + CartridgeData.MissileDumpHeight));
    }

    [Fact]
    public void Parked_abm_paints_the_launch_glow_on_the_peak()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetFrameCount(0x0A);
        simulation.Tick(FrameInput.None);
        uint glow = AtariPalette.Argb(simulation.ExplodingAbmColor);
        uint sky = AtariPalette.Argb(simulation.SkyColor);
        Assert.NotEqual(sky, glow);
        int y = Rasterizer.MissileFieldRasterY(CartridgeData.InitAbmVertPosition);
        Assert.Equal(glow, Pixel(simulation, CartridgeData.XMid, y));
        Assert.Equal(glow, Pixel(simulation, CartridgeData.XMid + 1, y));
        Assert.Equal(sky, Pixel(simulation, CartridgeData.XMid - 1, y));
        Assert.Equal(Rasterizer.CityTop, y + Rasterizer.MissileFieldRowHeight);
    }

    [Fact]
    public void A_copy_at_the_base_x_hits_the_base()
    {
        var simulation = StartInitializedWave();
        simulation.TestHitPlanetObjectsAt(80);
        Assert.Equal(0, simulation.LaunchingBaseAbms);
        Assert.Equal(CartridgeData.SoundWorldExplosion, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(2));
        Assert.Equal(CartridgeData.CitySpriteLsb, simulation.CityGraphicLsb(3));
    }

    private static uint Pixel(Simulation simulation, int x, int y)
        => simulation.RasterArgb[(y * Simulation.RasterWidth) + x];

    private static Simulation StartInitializedWave()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Reset: true));
        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        return simulation;
    }

    private static void EndWave(Simulation simulation)
    {
        simulation.TestSetRemainingCruise(0);
        simulation.TestSetWaveTimer(0);
        simulation.TestSetCurrentIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetAlternateIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetCurrentIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.TestSetAlternateIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.AttractWaveTimer, simulation.WaveTransitionTimer);
    }

    private static void TickUntilFrameMod16(Simulation simulation)
    {
        TickUntil(simulation, s => (s.FrameCount & 0x0F) == 0x0F);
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
