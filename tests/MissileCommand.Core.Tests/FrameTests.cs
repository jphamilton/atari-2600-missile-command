using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class FrameTests
{
    [Fact]
    public void Cold_start_is_attract_on_game_one_with_reset_still_down()
    {
        var simulation = new Simulation();
        Assert.Equal(CartridgeData.ColdStartGameState, simulation.GameState);
        Assert.Equal(1, simulation.GameSelection);
        Assert.Equal(0, simulation.FrameCount);
        Assert.Equal(Simulation.RasterWidth * Simulation.RasterHeight, simulation.RasterArgb.Length);
    }

    [Fact]
    public void First_attract_frame_applies_variation_and_sets_reset_released()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.GameOver | CartridgeData.ResetReleased | CartridgeData.GameSelectionScreen | 3, simulation.GameState);
        Assert.Equal(1, simulation.GameSelection);
        Assert.Equal(0, simulation.GameVariation);
        Assert.Equal(0xFF, simulation.WaveNumber);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
        Assert.Equal(0, simulation.Player2CityArray);
        Assert.Equal(0, simulation.CurrentPlayerNumber);
        Assert.Equal(CartridgeData.MissileKernelHeight, simulation.CurrentIbmVertPos);
        Assert.Equal(CartridgeData.MissileKernelHeight, simulation.AlternateIbmVertPos);
        Assert.Equal(CartridgeData.AttractWaveTimer, simulation.WaveTransitionTimer);
        Assert.Equal(0, simulation.IbmFractionalDelay);
        Assert.Equal(0, simulation.TargetControlHoriz);
        Assert.Equal(1, simulation.RandomLo);
        Assert.Equal(0, simulation.RandomHi);
        Assert.Equal(0xFF, simulation.SelectDebounce);
        Assert.Equal(1, simulation.Score[0]);
        Assert.Equal(0, simulation.Score[2]);
        Assert.Equal(1, simulation.Score[4]);
    }

    [Fact]
    public void Reset_on_the_first_attract_frame_does_not_start_a_game()
    {
        var simulation = new Simulation();
        simulation.Tick(new FrameInput(Reset: true));
        Assert.Equal(CartridgeData.GameOver | CartridgeData.ResetReleased | CartridgeData.GameSelectionScreen | 3, simulation.GameState);
    }

    [Fact]
    public void Later_attract_frames_do_not_reload_variation()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        PressSelect(simulation);
        Assert.Equal(2, simulation.GameSelection);
        Assert.Equal(0, simulation.WaveNumber);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.GameVariation);
        Assert.Equal(0, simulation.WaveNumber);
    }

    [Fact]
    public void Frame_count_wrap_increments_color_cycle_mode()
    {
        var simulation = new Simulation();
        TickUntilFrameCount(simulation, 255);
        Assert.Equal(0, simulation.ColorCycleMode);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0, simulation.FrameCount);
        Assert.Equal(1, simulation.ColorCycleMode);
    }

    [Fact]
    public void Frame_count_wrap_flips_player_when_game_over_and_two_player()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.TestSetGameVariation(CartridgeData.TwoPlayerGame);
        simulation.TestSetGameState(CartridgeData.GameOver | CartridgeData.ResetReleased);
        Assert.Equal(0, simulation.CurrentPlayerNumber);
        TickUntilFrameCount(simulation, 255);
        simulation.Tick(FrameInput.None);
        Assert.Equal(1, simulation.CurrentPlayerNumber);
    }

    [Fact]
    public void Select_first_press_increments_bcd_game_selection()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Select: true));
        Assert.Equal(2, simulation.GameSelection);
        Assert.Equal(0xFF, simulation.GameState);
        Assert.Equal(0, simulation.ColorCycleMode);
        Assert.Equal(0, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.WaveNumber);
        Assert.Equal(0, simulation.TargetControlHoriz);
        Assert.Equal(0, simulation.TargetControlVert);
    }

    [Fact]
    public void Select_increments_through_nine_to_ten_in_decimal()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        for (var i = 0; i < 9; i++)
        {
            PressSelect(simulation);
        }

        Assert.Equal(0x10, simulation.GameSelection);
    }

    [Fact]
    public void Select_wraps_from_thirty_four_to_one()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        for (var i = 0; i < 33; i++)
        {
            PressSelect(simulation);
        }

        Assert.Equal(0x34, simulation.GameSelection);
        PressSelect(simulation);
        Assert.Equal(1, simulation.GameSelection);
    }

    [Fact]
    public void Held_select_repeats_every_thirty_two_frames()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Select: true));
        Assert.Equal(2, simulation.GameSelection);
        for (var i = 0; i < 31; i++)
        {
            simulation.Tick(new FrameInput(Select: true));
            Assert.Equal(2, simulation.GameSelection);
        }

        simulation.Tick(new FrameInput(Select: true));
        Assert.Equal(3, simulation.GameSelection);
    }

    [Fact]
    public void Held_select_and_reset_repeats_every_eight_frames()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        var both = new FrameInput(Reset: true, Select: true);
        simulation.Tick(both);
        Assert.Equal(2, simulation.GameSelection);
        Assert.True((simulation.GameState & CartridgeData.GameOver) != 0);
        for (var i = 0; i < 7; i++)
        {
            simulation.Tick(both);
            Assert.Equal(2, simulation.GameSelection);
        }

        simulation.Tick(both);
        Assert.Equal(3, simulation.GameSelection);
    }

    [Fact]
    public void Reset_starts_game_one_after_attract()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Reset: true));
        Assert.Equal(CartridgeData.ResetReleased, simulation.GameState);
        Assert.Equal(0, simulation.GameVariation);
        Assert.Equal(0xFF, simulation.WaveNumber);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlHoriz);
        Assert.Equal(CartridgeData.InitTargetControlPosition, simulation.TargetControlVert);
        Assert.Equal(32, simulation.IbmFractionalDelay);
        Assert.Equal(CartridgeData.WaveTransitionNewWave, simulation.WaveTransitionTimer);
        Assert.Equal(CartridgeData.SoundBeginningWaveAlarm, simulation.SoundEngineValues);
        Assert.Equal(0, simulation.CurrentPlayerNumber);
    }

    [Fact]
    public void Reset_seeds_random_from_frame_count_then_advances_it()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Reset: true));
        byte seed = (byte)(simulation.FrameCount | 2);
        var probe = new Simulation();
        probe.TestSetRandom(seed, seed);
        byte expectedLo = probe.TestNextRandom();
        byte expectedHi = probe.RandomHi;
        Assert.Equal(expectedLo, simulation.RandomLo);
        Assert.Equal(expectedHi, simulation.RandomHi);
    }

    [Fact]
    public void Reset_after_select_applies_the_variation_table()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        PressSelect(simulation);
        Assert.Equal(0, simulation.GameVariation);
        simulation.Tick(new FrameInput(Reset: true));
        Assert.Equal(CartridgeData.FastTargetControl, simulation.GameVariation);
        Assert.Equal(CartridgeData.ResetReleased, simulation.GameState);
    }

    [Theory]
    [InlineData(1, 0x00, 0xFF, 0, 0, false)]
    [InlineData(2, 0x01, 0xFF, 0, 0, false)]
    [InlineData(3, 0x40, 0xFF, 0, 0, false)]
    [InlineData(4, 0x41, 0xFF, 0, 0, false)]
    [InlineData(5, 0x06, 5, 0, 0, false)]
    [InlineData(6, 0x07, 5, 0, 0, false)]
    [InlineData(7, 0x46, 5, 0, 0, false)]
    [InlineData(8, 0x47, 5, 0, 0, false)]
    [InlineData(9, 0x0A, 9, 0, 0, false)]
    [InlineData(0x10, 0x0B, 9, 0, 0, false)]
    [InlineData(0x11, 0x4A, 9, 0, 0, false)]
    [InlineData(0x12, 0x4B, 9, 0, 0, false)]
    [InlineData(0x13, 0x0E, 13, 0, 0, false)]
    [InlineData(0x14, 0x0F, 13, 0, 0, false)]
    [InlineData(0x15, 0x4E, 13, 0, 0, false)]
    [InlineData(0x16, 0x4F, 13, 0, 0, false)]
    [InlineData(0x17, 0x00, 0xFF, CartridgeData.ChildGame, 0, false)]
    [InlineData(0x18, CartridgeData.TwoPlayerGame, 0xFF, 0, 1, true)]
    [InlineData(0x22, CartridgeData.TwoPlayerGame | 0x06, 5, 0, 1, true)]
    [InlineData(0x27, CartridgeData.TwoPlayerGame | 0x0B, 9, 0, 1, true)]
    [InlineData(0x34, CartridgeData.TwoPlayerGame, 0xFF, CartridgeData.ChildGame, 1, true)]
    public void Reset_loads_variation_starting_wave_and_player_count(
        int selection,
        byte variation,
        byte waveNumber,
        byte gameOptions,
        byte currentPlayer,
        bool twoPlayer)
    {
        var simulation = SelectTo(selection);
        simulation.Tick(new FrameInput(Reset: true));
        Assert.Equal(variation, simulation.GameVariation);
        Assert.Equal(waveNumber, simulation.WaveNumber);
        Assert.Equal(gameOptions, simulation.GameOptions);
        Assert.Equal(currentPlayer, simulation.CurrentPlayerNumber);
        Assert.Equal(CartridgeData.IntactCityArray, simulation.Player1CityArray);
        Assert.Equal(twoPlayer ? CartridgeData.IntactCityArray : 0, simulation.Player2CityArray);
    }

    [Fact]
    public void Reset_at_wave_index_six_leaves_ibm_delay_110()
    {
        var simulation = SelectTo(5);
        simulation.Tick(new FrameInput(Reset: true));
        Assert.Equal(110, simulation.IbmFractionalDelay);
    }

    [Fact]
    public void Reset_child_game_leaves_ibm_delay_8()
    {
        var simulation = SelectTo(0x17);
        simulation.Tick(new FrameInput(Reset: true));
        Assert.Equal(8, simulation.IbmFractionalDelay);
        Assert.Equal(CartridgeData.ChildGame, simulation.GameOptions);
    }

    [Fact]
    public void Next_random_from_zero_reseeds_to_one()
    {
        var simulation = new Simulation();
        simulation.TestSetRandom(0, 0);
        Assert.Equal(1, simulation.TestNextRandom());
        Assert.Equal(0, simulation.RandomHi);
    }

    [Fact]
    public void Next_random_shifts_and_taps_bit_one()
    {
        var simulation = new Simulation();
        simulation.TestSetRandom(0, 0);
        byte[] low = new byte[9];
        byte[] high = new byte[9];
        for (var i = 0; i < low.Length; i++)
        {
            low[i] = simulation.TestNextRandom();
            high[i] = simulation.RandomHi;
        }

        Assert.Equal([1, 3, 7, 15, 31, 63, 127, 255, 255], low);
        Assert.Equal([0, 0, 0, 0, 0, 0, 0, 0, 1], high);
    }

    [Fact]
    public void Next_random_is_skipped_during_world_explosion()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.TestSetRandom(5, 5);
        simulation.TestSetGameOptions(CartridgeData.WorldExplosion);
        simulation.Tick(FrameInput.None);
        Assert.Equal(5, simulation.RandomLo);
        Assert.Equal(5, simulation.RandomHi);
    }

    private static void PressSelect(Simulation simulation)
    {
        simulation.Tick(new FrameInput(Select: true));
        simulation.Tick(FrameInput.None);
    }

    private static Simulation SelectTo(int selection)
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        while (simulation.GameSelection != selection)
        {
            PressSelect(simulation);
        }

        return simulation;
    }

    private static void TickUntilFrameCount(Simulation simulation, byte target)
    {
        for (var i = 0; i < 512 && simulation.FrameCount != target; i++)
        {
            simulation.Tick(FrameInput.None);
        }

        Assert.Equal(target, simulation.FrameCount);
    }
}
