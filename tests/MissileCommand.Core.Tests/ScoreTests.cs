using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class ScoreTests
{
    [Theory]
    [InlineData(0, 0x05)]
    [InlineData(1, 0x05)]
    [InlineData(2, 0x10)]
    [InlineData(3, 0x10)]
    [InlineData(4, 0x15)]
    [InlineData(5, 0x15)]
    [InlineData(6, 0x20)]
    [InlineData(7, 0x20)]
    [InlineData(8, 0x25)]
    [InlineData(9, 0x25)]
    [InlineData(10, 0x30)]
    [InlineData(11, 0x30)]
    [InlineData(12, 0x30)]
    [InlineData(15, 0x30)]
    [InlineData(16, 0x30)]
    public void Unused_abm_points_scale_with_the_wave_multiplier(byte waveNumber, byte ones)
    {
        var simulation = new Simulation();
        simulation.TestSetWaveNumber(waveNumber);
        simulation.TestIncrementScore(CartridgeData.UnusedAbmPointsOnes, 0);
        AssertPlayerScore(simulation, 0, ones, 0, 0);
    }

    [Theory]
    [InlineData(0, 0x01)]
    [InlineData(2, 0x02)]
    [InlineData(10, 0x06)]
    [InlineData(12, 0x06)]
    public void Saved_city_points_scale_with_the_wave_multiplier(byte waveNumber, byte hundreds)
    {
        var simulation = new Simulation();
        simulation.TestSetWaveNumber(waveNumber);
        simulation.TestIncrementScore(0, CartridgeData.SavedCityPointsHundreds);
        AssertPlayerScore(simulation, 0, 0, hundreds, 0);
    }

    [Fact]
    public void Ibm_points_at_wave_zero_are_twenty_five()
    {
        var simulation = new Simulation();
        simulation.TestIncrementScore(CartridgeData.IbmPointsOnes, 0);
        AssertPlayerScore(simulation, 0, 0x25, 0, 0);
    }

    [Fact]
    public void Cruise_missile_points_at_six_times_are_seven_hundred_fifty()
    {
        var simulation = new Simulation();
        simulation.TestSetWaveNumber(12);
        simulation.TestIncrementScore(
            CartridgeData.EnemyCruiseMissilePointsOnes,
            CartridgeData.EnemyCruiseMissilePointsHundreds);
        AssertPlayerScore(simulation, 0, 0x50, 0x07, 0);
    }

    [Fact]
    public void Ones_carry_into_the_hundreds_byte()
    {
        var simulation = new Simulation();
        simulation.TestSetScore(0, 0x95, 0, 0);
        simulation.TestIncrementScore(CartridgeData.UnusedAbmPointsOnes, 0);
        AssertPlayerScore(simulation, 0, 0x00, 0x01, 0);
    }

    [Fact]
    public void Hundreds_carry_into_the_ten_thousands_byte()
    {
        var simulation = new Simulation();
        simulation.TestSetScore(0, 0, 0x99, 0);
        simulation.TestIncrementScore(0, CartridgeData.SavedCityPointsHundreds);
        AssertPlayerScore(simulation, 0, 0, 0x00, 0x01);
    }

    [Fact]
    public void Ten_thousands_wrap_without_a_seventh_digit()
    {
        var simulation = new Simulation();
        simulation.TestSetScore(0, 0x99, 0x99, 0x99);
        simulation.TestIncrementScore(1, 0);
        AssertPlayerScore(simulation, 0, 0, 0, 0);
        Assert.Equal(6, simulation.Score.Count);
    }

    [Fact]
    public void Current_player_uses_the_interleaved_score_bytes()
    {
        var simulation = new Simulation();
        simulation.TestSetCurrentPlayer(1);
        simulation.TestIncrementScore(CartridgeData.UnusedAbmPointsOnes, 0);
        AssertPlayerScore(simulation, 0, 0, 0, 0);
        AssertPlayerScore(simulation, 1, 0x05, 0, 0);
    }

    [Fact]
    public void Attract_selection_screen_shows_game_one_and_one_player()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        AssertPlayerScore(simulation, 0, 1, 0, 1);
    }

    [Fact]
    public void Selection_screen_game_eighteen_shows_two_players()
    {
        var simulation = SelectTo(0x18);
        AssertPlayerScore(simulation, 0, 2, 0, 0x18);
    }

    [Fact]
    public void Selection_screen_game_ten_stores_bcd_ten_in_the_ten_thousands_byte()
    {
        var simulation = SelectTo(0x10);
        AssertPlayerScore(simulation, 0, 1, 0, 0x10);
    }

    [Fact]
    public void In_play_ticks_do_not_overwrite_the_score()
    {
        var simulation = StartGame();
        simulation.TestSetWaveNumber(0);
        AssertPlayerScore(simulation, 0, 0, 0, 0);
        simulation.TestIncrementScore(CartridgeData.UnusedAbmPointsOnes, 0);
        simulation.Tick(FrameInput.None);
        AssertPlayerScore(simulation, 0, 0x05, 0, 0);
    }

    [Fact]
    public void Select_during_play_replaces_the_current_player_score_with_the_game_number()
    {
        var simulation = StartGame();
        simulation.TestIncrementScore(CartridgeData.IbmPointsOnes, 0);
        simulation.Tick(new FrameInput(Select: true));
        Assert.Equal(2, simulation.GameSelection);
        AssertPlayerScore(simulation, 0, 1, 0, 2);
    }

    private static Simulation StartGame()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Reset: true));
        return simulation;
    }

    private static Simulation SelectTo(int selection)
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        while (simulation.GameSelection != selection)
        {
            simulation.Tick(new FrameInput(Select: true));
            simulation.Tick(FrameInput.None);
        }

        return simulation;
    }

    private static void AssertPlayerScore(
        Simulation simulation,
        int player,
        byte ones,
        byte hundreds,
        byte tenThousands)
    {
        Assert.Equal(ones, simulation.Score[player]);
        Assert.Equal(hundreds, simulation.Score[player + 2]);
        Assert.Equal(tenThousands, simulation.Score[player + 4]);
    }
}
