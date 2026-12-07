using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class SoundTests
{
    [Fact]
    public void Reset_stores_the_alarm_and_frequency_four_but_stays_silent_until_timer_one_sixty()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Reset: true));
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarm, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmFrequency, simulation.LeftAudioValues);
        Assert.Equal(0, simulation.Audv0);
        Assert.Equal(CartridgeData.WaveTransitionNewWave, simulation.WaveTransitionTimer);

        TickUntil(simulation, s => s.WaveTransitionTimer < CartridgeData.WaveTransitionInitTargetControl);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarm, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmVolume, simulation.Audv0);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmTone, simulation.Audc0);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmFrequency, simulation.Audf0);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmFrequency + 1, simulation.LeftAudioValues);
        Assert.Equal(0, simulation.Audv1);
    }

    [Fact]
    public void Alarm_frequency_plays_then_increments_and_wraps_from_nineteen_to_four()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetWaveTimer(CartridgeData.WaveTransitionInitTargetControl - 1);
        simulation.TestSetSoundEngineValues(CartridgeData.SoundBeginningWaveAlarm);
        simulation.TestSetLeftAudioValues(19);
        simulation.Tick(FrameInput.None);
        Assert.Equal(19, simulation.Audf0);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmFrequency, simulation.LeftAudioValues);

        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmFrequency, simulation.Audf0);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmFrequency + 1, simulation.LeftAudioValues);
    }

    [Fact]
    public void Exhaustion_plays_seven_table_frequencies_then_clears_the_left_nibble()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundAbmExhaustion);
        simulation.TestSetLeftAudioValues(0);
        for (var i = 0; i < 7; i++)
        {
            simulation.Tick(FrameInput.None);
            Assert.Equal(CartridgeData.SoundAbmExhaustion, simulation.SoundEngineValues);
            Assert.Equal(CartridgeData.SoundAbmExhaustionVolume, simulation.Audv0);
            Assert.Equal(CartridgeData.SoundAbmExhaustionTone, simulation.Audc0);
            Assert.Equal(CartridgeData.AbmExhaustionFrequencyValues[i], simulation.Audf0);
        }

        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.Audv0);
        Assert.Equal(0, simulation.LeftAudioValues);
    }

    [Fact]
    public void Launch_and_exhaustion_write_both_channels()
    {
        var simulation = StartPlayableWave();
        FireOnceUnaligned(simulation);
        FireOnceUnaligned(simulation);
        FireOnceUnaligned(simulation);
        simulation.TestSetExplosionAudio(CartridgeData.AbmLaunchingSoundIndex);
        simulation.TestSetFrameCount(1);
        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(
            CartridgeData.SoundAbmLaunching | CartridgeData.SoundAbmExhaustion,
            simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.SoundAbmExhaustionVolume, simulation.Audv0);
        Assert.Equal(CartridgeData.AbmExhaustionFrequencyValues[0], simulation.Audf0);
        Assert.Equal(CartridgeData.SoundAbmLaunchingVolume, simulation.Audv1);
        Assert.Equal(CartridgeData.SoundAbmLaunchingTone, simulation.Audc1);
        Assert.Equal(CartridgeData.AbmLaunchingSoundIndex, simulation.Audf1);
    }

    [Fact]
    public void Launching_counts_down_every_four_frames_then_clears_the_right_value()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetFrameCount(1);
        simulation.Tick(new FrameInput(Fire: true));
        Assert.Equal(CartridgeData.SoundAbmLaunching, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.AbmLaunchingSoundIndex, simulation.ExplosionAudioValues);
        Assert.Equal(CartridgeData.SoundAbmLaunchingVolume, simulation.Audv1);
        Assert.Equal(CartridgeData.AbmLaunchingSoundIndex, simulation.Audf1);

        simulation.TestSetFrameCount(3);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.AbmLaunchingSoundIndex - 1, simulation.ExplosionAudioValues);
        Assert.Equal(CartridgeData.AbmLaunchingSoundIndex - 1, simulation.Audf1);

        simulation.TestSetExplosionAudio(1);
        simulation.TestSetFrameCount(3);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.Audv1);
    }

    [Fact]
    public void Exploding_uses_the_volume_table_and_advances_every_eight_frames()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundAbmExploding);
        simulation.TestSetExplosionAudio(0);
        simulation.TestSetFrameCount(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.ExplodingAbmVolumeValues[0], simulation.Audv1);
        Assert.Equal(CartridgeData.SoundAbmExplodingTone, simulation.Audc1);
        Assert.Equal(CartridgeData.SoundAbmExplodingFrequency, simulation.Audf1);
        Assert.Equal(0, simulation.ExplosionAudioValues);

        simulation.TestSetFrameCount(7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(1, simulation.ExplosionAudioValues);
        Assert.Equal(CartridgeData.ExplodingAbmVolumeValues[0], simulation.Audv1);

        simulation.TestSetFrameCount(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.ExplodingAbmVolumeValues[1], simulation.Audv1);
    }

    [Fact]
    public void Exploding_clears_the_right_value_after_sixteen_steps()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundAbmExploding);
        simulation.TestSetExplosionAudio(15);
        simulation.TestSetFrameCount(7);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.Audv1);
    }

    [Fact]
    public void Cruise_volume_starts_at_two_and_frequency_follows_frame_count()
    {
        var simulation = IdleBothSlots(StartInitializedWave());
        simulation.TestSetWaveTimer(12);
        simulation.TestSetRemainingCruise(1);
        SetRandomSoNextIs(simulation, 0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.SoundEnemyCruiseMissile, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.InitCruiseMissileVolume, simulation.LeftAudioValues);

        simulation.TestSetFrameCount(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.InitCruiseMissileVolume, simulation.Audv0);
        Assert.Equal(CartridgeData.SoundCruiseMissileTone, simulation.Audc0);
        Assert.Equal((2 & 3) | 8, simulation.Audf0);

        simulation.TestSetFrameCount(0x1F);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.InitCruiseMissileVolume + 1, simulation.Audv0);
        Assert.Equal((0x20 & 3) | 8, simulation.Audf0);
    }

    [Fact]
    public void Cruise_volume_stops_at_fourteen()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundEnemyCruiseMissile);
        simulation.TestSetLeftAudioValues(CartridgeData.MaxCruiseMissileVolume);
        simulation.TestSetFrameCount(0x1F);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.MaxCruiseMissileVolume, simulation.Audv0);
        Assert.Equal(CartridgeData.MaxCruiseMissileVolume, simulation.LeftAudioValues);
    }

    [Fact]
    public void Abm_tally_volume_is_the_decremented_index_times_two()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetLaunchingBaseAbms(1);
        simulation.TestSetGameState(CartridgeData.ResetReleased | 3);
        simulation.TestSetWaveTimer(CartridgeData.WaveTransitionAbmTally);
        simulation.TestSetLeftAudioValues(0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.SoundRemainingAbmTally, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.InitAbmTallyVolume - 1, simulation.LeftAudioValues);
        Assert.Equal((CartridgeData.InitAbmTallyVolume - 1) * 2, simulation.Audv0);
        Assert.Equal(CartridgeData.SoundPointTallyTone, simulation.Audc0);
        Assert.Equal(CartridgeData.SoundPointTallyFrequency, simulation.Audf0);
    }

    [Fact]
    public void City_tally_beeps_on_the_first_three_frames_of_each_sixteen()
    {
        var simulation = StartInitializedWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundRemainingCitiesTally);
        simulation.TestSetWaveTimer(CartridgeData.WaveTransitionCityTally + 1);
        simulation.TestSetFrameCount(0x0F);
        simulation.Tick(FrameInput.None);
        Assert.Equal(14, simulation.Audv0);
        Assert.Equal(CartridgeData.SoundPointTallyTone, simulation.Audc0);
        Assert.Equal(CartridgeData.SoundPointTallyFrequency, simulation.Audf0);

        simulation.Tick(FrameInput.None);
        Assert.Equal(12, simulation.Audv0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(10, simulation.Audv0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.Audv0);
        Assert.Equal(CartridgeData.SoundRemainingCitiesTally, simulation.SoundEngineValues);
    }

    [Fact]
    public void Bonus_city_uses_random_frequency_and_returns_to_the_alarm()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetScore(0, 0, 0, 1);
        simulation.TestSetPlayer1CityArray(0);
        simulation.TestSetRandom(5, 0);
        simulation.TestCheckToRewardBonusCities();
        Assert.Equal(CartridgeData.SoundBonusCity, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.BonusCitySoundIndex, simulation.LeftAudioValues);

        simulation.TestSetGameOptions(CartridgeData.WorldExplosion);
        simulation.TestSetFrameCount(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.SoundBonusCityVolume, simulation.Audv0);
        Assert.Equal(CartridgeData.SoundBonusCityTone, simulation.Audc0);
        Assert.Equal(5, simulation.Audf0);
        Assert.Equal(CartridgeData.BonusCitySoundIndex - 1, simulation.LeftAudioValues);

        simulation.TestSetLeftAudioValues(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarm, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmFrequency, simulation.LeftAudioValues);
        Assert.Equal(CartridgeData.SoundBonusCityVolume, simulation.Audv0);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarmFrequency, simulation.Audf0);
    }

    [Fact]
    public void The_end_writes_both_channels_and_skips_the_right_compare()
    {
        var simulation = StartTheEnd();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundTheEnd | CartridgeData.SoundAbmLaunching);
        simulation.TestSetLeftAudioValues(3);
        simulation.TestSetExplosionAudio(CartridgeData.AbmLaunchingSoundIndex);
        simulation.TestSetFrameCount(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.SoundTheEnd | CartridgeData.SoundAbmLaunching, simulation.SoundEngineValues);
        Assert.Equal(3, simulation.Audv0);
        Assert.Equal(CartridgeData.SoundTheEndTone, simulation.Audc0);
        Assert.Equal(3, simulation.Audf0);
        Assert.Equal(3, simulation.Audv1);
        Assert.Equal(CartridgeData.SoundTheEndTone, simulation.Audc1);
        Assert.Equal((3 ^ 0xFF) & 0x1F, simulation.Audf1);
        Assert.Equal(CartridgeData.AbmLaunchingSoundIndex, simulation.ExplosionAudioValues);
    }

    [Fact]
    public void The_end_volume_increments_every_sixteen_frames_then_starts_world_explosion()
    {
        var simulation = StartTheEnd();
        simulation.TestSetLeftAudioValues(15);
        simulation.TestSetFrameCount(0x0F);
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.SoundWorldExplosion, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.WorldExplosionEnvelope, simulation.ExplosionAudioValues);
        Assert.Equal(0, simulation.Audv0);
        Assert.Equal(16 & 0x1F, simulation.Audf0);
        Assert.Equal(0, simulation.Audv1);
    }

    [Fact]
    public void World_explosion_volume_follows_the_high_nibble_then_clears()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundWorldExplosion);
        simulation.TestSetExplosionAudio(CartridgeData.WorldExplosionEnvelope);
        simulation.TestSetGameOptions(0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(79, simulation.ExplosionAudioValues);
        Assert.Equal(CartridgeData.WorldOrCityExplosionVolumeValues[4], simulation.Audv1);
        Assert.Equal(CartridgeData.SoundWorldOrCityExplosionTone, simulation.Audc1);
        Assert.Equal((79 & 0x0F) | 16, simulation.Audf1);
        Assert.Equal(0, simulation.Audv0);

        simulation.TestSetExplosionAudio(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.Audv1);
        Assert.Equal(0, simulation.GameState & CartridgeData.GameOver);
    }

    [Fact]
    public void City_explosion_keeps_the_left_nibble()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetSoundEngineValues(
            CartridgeData.SoundEnemyCruiseMissile | CartridgeData.SoundCityExplosion);
        simulation.TestSetLeftAudioValues(CartridgeData.InitCruiseMissileVolume);
        simulation.TestSetExplosionAudio(CartridgeData.CityExplosionEnvelope);
        simulation.TestSetFrameCount(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(
            CartridgeData.SoundEnemyCruiseMissile | CartridgeData.SoundCityExplosion,
            simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.InitCruiseMissileVolume, simulation.Audv0);
        Assert.Equal(CartridgeData.WorldOrCityExplosionVolumeValues[4], simulation.Audv1);
    }

    [Fact]
    public void Off_mutes_the_left_channel_and_still_dispatches_the_right()
    {
        var simulation = StartPlayableWave();
        simulation.TestSetSoundEngineValues(CartridgeData.SoundAbmLaunching);
        simulation.TestSetExplosionAudio(CartridgeData.AbmLaunchingSoundIndex);
        simulation.TestSetFrameCount(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.Audv0);
        Assert.Equal(CartridgeData.SoundAbmLaunchingVolume, simulation.Audv1);
        Assert.Equal(CartridgeData.AbmLaunchingSoundIndex, simulation.Audf1);
    }

    private static Simulation StartTheEnd()
    {
        var simulation = StartInitializedWave();
        DestroyAllCities(simulation);
        EndWave(simulation);
        TickUntil(simulation, s => s.SoundEngineValues == CartridgeData.SoundTheEnd);
        return simulation;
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

    private static Simulation StartPlayableWave() => StartInitializedWave();

    private static void FireOnceUnaligned(Simulation simulation)
    {
        simulation.TestSetFrameCount(1);
        simulation.Tick(new FrameInput(Fire: true));
        simulation.TestSetFrameCount(1);
        simulation.Tick(FrameInput.None);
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

    private static void DestroyAllCities(Simulation simulation)
    {
        for (var city = 0; city < CartridgeData.MaxCities; city++)
        {
            simulation.TestSetCityGraphicLsb(city, CartridgeData.DestroyedCityLsb);
        }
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

    private static void TickUntil(Simulation simulation, Func<Simulation, bool> predicate, int maxFrames = 4000)
    {
        for (var i = 0; i < maxFrames && !predicate(simulation); i++)
        {
            simulation.Tick(FrameInput.None);
        }

        Assert.True(predicate(simulation), "condition was not reached");
    }
}
