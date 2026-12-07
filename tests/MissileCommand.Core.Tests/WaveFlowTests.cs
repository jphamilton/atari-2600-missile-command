using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class WaveFlowTests
{
    [Fact]
    public void Opening_transition_increments_wave_and_ibm_delay_then_initializes_wave_zero()
    {
        var simulation = StartGame(1);
        Assert.Equal(0xFF, simulation.WaveNumber);
        Assert.Equal(32, simulation.IbmFractionalDelay);
        Assert.Equal(CartridgeData.WaveTransitionNewWave, simulation.WaveTransitionTimer);

        TickUntil(simulation, s => s.WaveNumber == 0);
        Assert.Equal(CartridgeData.WaveTransitionInitTargetControl, simulation.WaveTransitionTimer);
        Assert.Equal(45, simulation.IbmFractionalDelay);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);

        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        Assert.Equal(0, simulation.WaveNumber);
        Assert.Equal(0, simulation.RemainingWaveCruiseMissiles);
        Assert.Equal(CartridgeData.InitNumberLaunchAbm, simulation.LaunchingBaseAbms);
        Assert.NotEqual(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        Assert.Equal(CartridgeData.IdleNusiz, simulation.AlternateIbmNusiz);
        Assert.Equal(12, IbmsIncludingCurrentGroup(simulation));
        Assert.Equal(CartridgeData.ResetReleased, simulation.GameState);
        Assert.Equal(CartridgeData.SoundTurnOffVolume, simulation.SoundEngineValues);
        for (var slot = 0; slot < CartridgeData.MaxLaunchedAbm; slot++)
        {
            Assert.Equal(CartridgeData.XMid, simulation.AbmHoriz(slot));
            Assert.Equal(CartridgeData.InitAbmVertPosition, simulation.AbmVert(slot));
            Assert.Equal(0, simulation.AbmAttributes(slot));
        }
    }

    [Fact]
    public void Attract_game_over_keeps_the_timer_from_reaching_initialize_wave()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        for (var i = 0; i < 512; i++)
        {
            simulation.Tick(FrameInput.None);
            Assert.True((sbyte)simulation.WaveTransitionTimer < 0);
            Assert.NotEqual(CartridgeData.IdleNusiz, simulation.CurrentIbmNusiz);
        }
    }

    [Fact]
    public void Wave_timer_decrements_every_four_frames_while_transitioning()
    {
        var simulation = StartGame(1);
        byte timer = simulation.WaveTransitionTimer;
        simulation.Tick(FrameInput.None);
        Assert.Equal(timer, simulation.WaveTransitionTimer);

        TickUntil(simulation, s => s.FrameCount % 4 == 0);
        Assert.Equal(timer - 1, simulation.WaveTransitionTimer);
        timer = simulation.WaveTransitionTimer;
        simulation.Tick(FrameInput.None);
        simulation.Tick(FrameInput.None);
        simulation.Tick(FrameInput.None);
        Assert.Equal(timer, simulation.WaveTransitionTimer);
        simulation.Tick(FrameInput.None);
        Assert.Equal(timer - 1, simulation.WaveTransitionTimer);
    }

    [Fact]
    public void Child_game_halves_ibms_and_adds_eight_to_delay_on_the_opening_increment()
    {
        var simulation = StartGame(0x17);
        Assert.Equal(8, simulation.IbmFractionalDelay);
        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        Assert.Equal(0, simulation.WaveNumber);
        Assert.Equal(16, simulation.IbmFractionalDelay);
        Assert.Equal(0, simulation.RemainingWaveCruiseMissiles);
        Assert.Equal(6, IbmsIncludingCurrentGroup(simulation));
        Assert.Equal(CartridgeData.ChildGame, simulation.GameOptions);
    }

    [Theory]
    [InlineData(0, 12, 0)]
    [InlineData(5, 14, 1)]
    [InlineData(15, 20, 7)]
    [InlineData(16, 20, 7)]
    public void Initialize_wave_loads_ibm_and_cruise_counts_capped_at_wave_fifteen(
        byte waveNumber,
        byte ibms,
        byte cruise)
    {
        var simulation = StartGame(1);
        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        simulation.TestSetWaveNumber(waveNumber);
        ForceInitializeWave(simulation);
        Assert.Equal(ibms, IbmsIncludingCurrentGroup(simulation));
        Assert.Equal(cruise, CruiseIncludingCurrentGroup(simulation));
    }

    [Fact]
    public void Two_player_opening_switch_gives_player_one_wave_zero()
    {
        var simulation = StartGame(0x18);
        Assert.Equal(1, simulation.CurrentPlayerNumber);
        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        Assert.Equal(0, simulation.CurrentPlayerNumber);
        Assert.Equal(0, simulation.WaveNumber);
    }

    [Fact]
    public void Unused_abm_tally_scores_five_and_waits_for_volume_to_reach_zero()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetLaunchingBaseAbms(2);
        simulation.TestSetGameState(CartridgeData.ResetReleased | 3);
        simulation.TestSetWaveTimer(CartridgeData.WaveTransitionAbmTally);
        simulation.TestSetLeftAudioValues(0);

        simulation.Tick(FrameInput.None);
        Assert.Equal(1, simulation.LaunchingBaseAbms);
        Assert.Equal(0x05, simulation.Score[0]);
        Assert.Equal(CartridgeData.InitAbmTallyVolume - 1, simulation.RemainingCityTallyIndex);
        Assert.Equal(CartridgeData.WaveTransitionAbmTally, simulation.WaveTransitionTimer);

        while (simulation.RemainingCityTallyIndex != 0)
        {
            simulation.Tick(FrameInput.None);
            Assert.Equal(0x05, simulation.Score[0]);
            Assert.Equal(1, simulation.LaunchingBaseAbms);
        }

        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.LaunchingBaseAbms);
        Assert.Equal(0x10, simulation.Score[0]);
    }

    [Fact]
    public void Unused_abm_tally_pulls_the_next_dump_when_the_base_is_empty()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetLaunchingBaseAbms(0);
        simulation.TestSetGameState(CartridgeData.ResetReleased);
        simulation.TestSetWaveTimer(CartridgeData.WaveTransitionAbmTally);
        simulation.TestSetLeftAudioValues(0);

        simulation.Tick(FrameInput.None);
        Assert.Equal(9, simulation.LaunchingBaseAbms);
        Assert.Equal(0x05, simulation.Score[0]);
        Assert.Equal(CartridgeData.ResetReleased | 1, simulation.GameState);
    }

    [Fact]
    public void Saved_city_tally_scores_in_bonus_order_without_changing_the_city_array()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetLaunchingBaseAbms(0);
        simulation.TestSetGameState(CartridgeData.ResetReleased | 3);
        simulation.TestSetWaveTimer(CartridgeData.WaveTransitionAbmTally);
        simulation.TestSetLeftAudioValues(0);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);

        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionCityTally);
        TickUntil(simulation, s => s.CityGraphicLsb(3) == CartridgeData.DestroyedCityLsb);
        Assert.Equal(0x01, simulation.Score[2]);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);

        TickUntil(simulation, s => s.CityGraphicLsb(4) == CartridgeData.DestroyedCityLsb);
        TickUntil(simulation, s => s.CityGraphicLsb(2) == CartridgeData.DestroyedCityLsb);
        TickUntil(simulation, s => s.CityGraphicLsb(0) == CartridgeData.DestroyedCityLsb);
        TickUntil(simulation, s => s.CityGraphicLsb(1) == CartridgeData.DestroyedCityLsb);
        TickUntil(simulation, s => s.CityGraphicLsb(5) == CartridgeData.DestroyedCityLsb);
        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.InitWaveTransitionTimerAlarm);
        Assert.Equal(0x06, simulation.Score[2]);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarm, simulation.SoundEngineValues);
    }

    [Fact]
    public void Wave_end_snapshots_living_cities_and_parks_the_timer_at_255()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetCityGraphicLsb(0, CartridgeData.DestroyedCityLsb);
        simulation.TestSetCityGraphicLsb(5, CartridgeData.DestroyedCityLsb);
        EndWave(simulation);
        Assert.Equal(CartridgeData.AttractWaveTimer, simulation.WaveTransitionTimer);
        Assert.Equal(0b0001_1110, simulation.Player1CityArray);
        Assert.Equal(0, simulation.TargetControlHoriz);
        Assert.Equal(0, simulation.TargetControlVert);
        Assert.Equal(CartridgeData.MissileKernelHeight, simulation.CurrentIbmVertPos);
    }

    [Fact]
    public void Spawn_fail_waits_while_the_other_slot_is_parked_destroyed()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetRemainingCruise(0);
        simulation.TestSetWaveTimer(0);
        simulation.TestSetCurrentIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetAlternateIbmNusiz(CartridgeData.IdleNusiz);
        simulation.TestSetCurrentIbmVertPos(CartridgeData.DestroyedIbmVertPos);
        simulation.TestSetAlternateIbmVertPos(CartridgeData.MissileKernelHeight);
        simulation.Tick(FrameInput.None);
        Assert.NotEqual(CartridgeData.AttractWaveTimer, simulation.WaveTransitionTimer);
    }

    [Fact]
    public void Two_player_both_alive_play_the_same_wave_then_increment()
    {
        var simulation = StartInitializedWave(0x18);
        Assert.Equal(0, simulation.CurrentPlayerNumber);
        Assert.Equal(0, simulation.WaveNumber);
        EndWave(simulation);
        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionInitTargetControl);
        Assert.Equal(1, simulation.CurrentPlayerNumber);
        Assert.Equal(0, simulation.WaveNumber);

        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        EndWave(simulation);
        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionInitTargetControl);
        Assert.Equal(0, simulation.CurrentPlayerNumber);
        Assert.Equal(1, simulation.WaveNumber);
    }

    [Fact]
    public void Two_player_keeps_the_survivor_and_increments_the_wave()
    {
        var simulation = StartInitializedWave(0x18);
        DestroyAllCities(simulation);
        EndWave(simulation);
        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionInitTargetControl);
        Assert.Equal(1, simulation.CurrentPlayerNumber);
        Assert.Equal(0, simulation.WaveNumber);

        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        EndWave(simulation);
        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionInitTargetControl);
        Assert.Equal(1, simulation.CurrentPlayerNumber);
        Assert.Equal(1, simulation.WaveNumber);
    }

    [Fact]
    public void One_player_with_no_cities_starts_the_end()
    {
        var simulation = StartInitializedWave();
        DestroyAllCities(simulation);
        EndWave(simulation);
        TickUntil(simulation, s => s.SoundEngineValues == CartridgeData.SoundTheEnd);
        Assert.Equal(0xFF, simulation.GameOptions);
        Assert.Equal(CartridgeData.AttractWaveTimer, simulation.WaveTransitionTimer);
        Assert.Equal(0, simulation.WaveNumber);
    }

    [Fact]
    public void Game_thirteen_with_a_zero_high_score_shows_the_initials()
    {
        var simulation = StartInitializedWave(0x13);
        simulation.TestSetLaunchingBaseAbms(0);
        simulation.TestSetGameState(CartridgeData.ResetReleased | 3);
        simulation.TestSetScore(0, 5, 0, 0);
        DestroyAllCities(simulation);
        EndWave(simulation);
        simulation.TestSetSoundEngineValues(CartridgeData.SoundTurnOffVolume);
        simulation.TestSetLeftAudioValues(0);
        TickUntil(simulation, s => s.SoundEngineValues == CartridgeData.SoundTheEnd);
        Assert.Equal(CartridgeData.ProgrammerInitialsLsb, simulation.CityGraphicLsb(5));
        Assert.Equal(CartridgeData.CitySpriteMsb - 1, simulation.CityGraphicMsb(5));
    }

    [Fact]
    public void The_end_becomes_attract_after_the_world_explosion_envelope()
    {
        var simulation = StartInitializedWave();
        DestroyAllCities(simulation);
        EndWave(simulation);
        TickUntil(simulation, s => (s.GameState & CartridgeData.GameOver) != 0);
        Assert.Equal(CartridgeData.GameOver | CartridgeData.ResetReleased | 3, simulation.GameState);
        Assert.Equal(0, simulation.GameOptions);
        Assert.Equal(0, simulation.WaveNumber);
        Assert.Equal(0, simulation.ColorCycleMode);
        Assert.Equal(0, simulation.GameState & CartridgeData.GameSelectionScreen);
    }

    [Fact]
    public void Select_after_the_end_puts_the_selection_screen_back()
    {
        var simulation = StartInitializedWave();
        DestroyAllCities(simulation);
        EndWave(simulation);
        TickUntil(simulation, s => (s.GameState & CartridgeData.GameOver) != 0);
        simulation.Tick(new FrameInput(Select: true));
        Assert.Equal(0xFF, simulation.GameState);
    }

    [Fact]
    public void Bonus_city_can_revive_a_wiped_array_before_the_wave_increment()
    {
        var simulation = StartInitializedWave();
        DestroyAllCities(simulation);
        simulation.TestSetScore(0, 0, 0, 1);
        simulation.TestSetRandom(0, 0);
        EndWave(simulation);
        TickUntil(simulation, s => s.SoundEngineValues == CartridgeData.SoundBonusCity
            || s.SoundEngineValues == CartridgeData.SoundTheEnd);
        Assert.Equal(CartridgeData.SoundBonusCity, simulation.SoundEngineValues);
        Assert.NotEqual(0, simulation.Player1CityArray);
        Assert.Equal(1, simulation.BonusCitiesRewarded(0));

        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionInitTargetControl);
        Assert.NotEqual(CartridgeData.SoundTheEnd, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.CurrentPlayerNumber);
        Assert.Equal(1, simulation.WaveNumber);
    }

    [Fact]
    public void Wave_sixteen_stops_increasing_ibm_delay()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetWaveNumber(15);
        byte delay = simulation.IbmFractionalDelay;
        simulation.TestSetWaveTimer(CartridgeData.WaveTransitionInitTargetControl + 1);
        TickUntil(simulation, s => s.WaveNumber == 16);
        Assert.Equal(delay, simulation.IbmFractionalDelay);
        ForceInitializeWave(simulation);
        Assert.Equal(20, IbmsIncludingCurrentGroup(simulation));
        Assert.Equal(7, CruiseIncludingCurrentGroup(simulation));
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

    private static Simulation StartInitializedWave(int selection = 1)
    {
        var simulation = StartGame(selection);
        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        return simulation;
    }

    private static void ForceInitializeWave(Simulation simulation)
    {
        simulation.TestSetWaveTimer(128);
        TickUntil(simulation, s => (sbyte)simulation.WaveTransitionTimer >= 0);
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

    private static byte IbmsIncludingCurrentGroup(Simulation simulation)
    {
        if ((simulation.CurrentIbmValues & CartridgeData.EnemyMissileTypeMask) != 0
            || simulation.CurrentIbmNusiz == CartridgeData.IdleNusiz)
        {
            return simulation.RemainingWaveIbms;
        }

        return (byte)(simulation.RemainingWaveIbms + CartridgeData.MissileCopyCount(simulation.CurrentIbmNusiz));
    }

    private static byte CruiseIncludingCurrentGroup(Simulation simulation)
    {
        if ((simulation.CurrentIbmValues & CartridgeData.EnemyMissileTypeMask) == 0)
        {
            return simulation.RemainingWaveCruiseMissiles;
        }

        return (byte)(simulation.RemainingWaveCruiseMissiles + 1);
    }

    private static void DestroyAllCities(Simulation simulation)
    {
        for (var city = 0; city < CartridgeData.MaxCities; city++)
        {
            simulation.TestSetCityGraphicLsb(city, CartridgeData.DestroyedCityLsb);
        }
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
