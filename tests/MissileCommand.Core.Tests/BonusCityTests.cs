using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class BonusCityTests
{
    [Fact]
    public void Matching_ten_thousands_byte_does_not_grant()
    {
        var simulation = PlayableWave();
        RewardBonusCities(simulation, tenThousands: 0, cityArray: 0, randomLo: 0);
        Assert.Equal(0, simulation.Player1CityArray);
        Assert.Equal(0, simulation.BonusCitiesRewarded(0));
        Assert.NotEqual(CartridgeData.SoundBonusCity, simulation.SoundEngineValues);
    }

    [Fact]
    public void Intact_array_refuses_even_when_the_score_qualifies()
    {
        var simulation = PlayableWave();
        RewardBonusCities(
            simulation,
            tenThousands: 1,
            cityArray: CartridgeData.IntactCityArray,
            randomLo: 0);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
        Assert.Equal(0, simulation.BonusCitiesRewarded(0));
        Assert.NotEqual(CartridgeData.SoundBonusCity, simulation.SoundEngineValues);
    }

    [Theory]
    [InlineData(0, 0b0010_0000)]
    [InlineData(1, 0b0001_0000)]
    [InlineData(4, 0b0000_0010)]
    [InlineData(5, 0b0000_0001)]
    public void Empty_start_bit_is_the_hole(byte randomLo, byte bit)
    {
        var simulation = PlayableWave();
        RewardBonusCities(simulation, tenThousands: 1, cityArray: 0, randomLo: randomLo);
        Assert.Equal(bit, simulation.Player1CityArray);
        Assert.Equal(1, simulation.BonusCitiesRewarded(0));
        Assert.Equal(CartridgeData.SoundBonusCity, simulation.SoundEngineValues);
        Assert.Equal(CartridgeData.BonusCitySoundIndex, simulation.RemainingCityTallyIndex);
    }

    [Theory]
    [InlineData(6, 0b0000_1000)]
    [InlineData(7, 0b0000_0100)]
    public void Random_six_and_seven_fold_to_cities_two_and_three(byte randomLo, byte bit)
    {
        var simulation = PlayableWave();
        RewardBonusCities(simulation, tenThousands: 1, cityArray: 0, randomLo: randomLo);
        Assert.Equal(bit, simulation.Player1CityArray);
    }

    [Fact]
    public void Occupied_start_walks_toward_city_five()
    {
        var simulation = PlayableWave();
        RewardBonusCities(simulation, tenThousands: 1, cityArray: 0b0011_1110, randomLo: 0);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
    }

    [Fact]
    public void Occupied_start_wraps_from_city_five_to_city_zero()
    {
        var simulation = PlayableWave();
        RewardBonusCities(simulation, tenThousands: 1, cityArray: 0b0001_1111, randomLo: 5);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
    }

    [Fact]
    public void Several_cities_from_one_visit_reuse_the_same_random_start()
    {
        var simulation = PlayableWave();
        RewardBonusCities(simulation, tenThousands: 2, cityArray: 0, randomLo: 0);
        Assert.Equal(0b0011_0000, simulation.Player1CityArray);
        Assert.Equal(2, simulation.BonusCitiesRewarded(0));
    }

    [Fact]
    public void Last_hole_stops_the_loop_while_the_score_is_still_ahead()
    {
        var simulation = PlayableWave();
        RewardBonusCities(simulation, tenThousands: 3, cityArray: 0b0011_1110, randomLo: 0);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
        Assert.Equal(1, simulation.BonusCitiesRewarded(0));
    }

    [Fact]
    public void Ninth_bonus_city_stores_bcd_ten()
    {
        var simulation = PlayableWave();
        RewardBonusCities(simulation, tenThousands: 0x10, cityArray: 0, randomLo: 0, rewarded: 9);
        Assert.Equal(0b0010_0000, simulation.Player1CityArray);
        Assert.Equal(0x10, simulation.BonusCitiesRewarded(0));
    }

    [Fact]
    public void Current_player_uses_that_player_score_and_array()
    {
        var simulation = PlayableWave();
        simulation.TestSetCurrentPlayer(1);
        simulation.TestSetScore(0, 0, 0, 1);
        simulation.TestSetScore(1, 0, 0, 1);
        simulation.TestSetPlayer1CityArray(CartridgeData.IntactCityArray);
        simulation.TestSetPlayer2CityArray(0);
        simulation.TestSetRandom(0, 0);
        simulation.TestCheckToRewardBonusCities();
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
        Assert.Equal(0b0010_0000, simulation.Player2CityArray);
        Assert.Equal(0, simulation.BonusCitiesRewarded(0));
        Assert.Equal(1, simulation.BonusCitiesRewarded(1));
    }

    [Fact]
    public void Bonus_city_sound_freezes_the_wave_timer_at_one_hundred_sixty_eight()
    {
        var simulation = PlayableWave();
        DestroyAllCities(simulation);
        simulation.TestSetScore(0, 0, 0, 1);
        simulation.TestSetLaunchingBaseAbms(0);
        simulation.TestSetGameState(CartridgeData.ResetReleased | 3);
        EndWave(simulation);
        TickUntil(simulation, s => s.SoundEngineValues == CartridgeData.SoundBonusCity);
        Assert.Equal(CartridgeData.InitWaveTransitionTimerAlarm, simulation.WaveTransitionTimer);
        Assert.NotEqual(0, simulation.Player1CityArray);
        for (var city = 0; city < CartridgeData.MaxCities; city++)
        {
            Assert.Equal(CartridgeData.DestroyedCityLsb, simulation.CityGraphicLsb(city));
        }

        for (var i = 0; i < 8; i++)
        {
            simulation.Tick(FrameInput.None);
            Assert.Equal(CartridgeData.SoundBonusCity, simulation.SoundEngineValues);
            Assert.Equal(CartridgeData.InitWaveTransitionTimerAlarm, simulation.WaveTransitionTimer);
        }
    }

    [Fact]
    public void Granted_city_rebuilds_at_the_one_sixty_checkpoint()
    {
        var simulation = PlayableWave();
        DestroyAllCities(simulation);
        simulation.TestSetScore(0, 0, 0, 1);
        simulation.TestSetLaunchingBaseAbms(0);
        simulation.TestSetGameState(CartridgeData.ResetReleased | 3);
        EndWave(simulation);
        TickUntil(simulation, s => s.WaveTransitionTimer == CartridgeData.WaveTransitionInitTargetControl);
        byte array = simulation.Player1CityArray;
        Assert.NotEqual(0, array);
        byte bits = array;
        for (var city = 0; city < CartridgeData.MaxCities; city++)
        {
            byte expected = (bits & 0b0010_0000) != 0
                ? CartridgeData.CitySpriteLsb
                : CartridgeData.DestroyedCityLsb;
            Assert.Equal(expected, simulation.CityGraphicLsb(city));
            bits <<= 1;
        }
    }

    private static Simulation PlayableWave()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Reset: true));
        TickUntil(simulation, s => (sbyte)s.WaveTransitionTimer >= 0);
        return simulation;
    }

    private static void RewardBonusCities(
        Simulation simulation,
        byte tenThousands,
        byte cityArray,
        byte randomLo,
        byte rewarded = 0)
    {
        simulation.TestSetScore(0, 0, 0, tenThousands);
        simulation.TestSetPlayer1CityArray(cityArray);
        simulation.TestSetBonusCitiesRewarded(0, rewarded);
        simulation.TestSetRandom(randomLo, 0);
        simulation.TestCheckToRewardBonusCities();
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
