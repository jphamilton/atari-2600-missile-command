using MissileCommand.Core;

namespace MissileCommand.Core.Tests;

public sealed class ColorTests
{
    [Fact]
    public void Attract_wave_255_uses_cluster_zero()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        Assert.Equal(0xFF, simulation.WaveNumber);
        Assert.Equal(0x84, simulation.CityColor);
        Assert.Equal(0x40, simulation.IbmColor);
        Assert.Equal(0x00, simulation.SkyColor);
        Assert.Equal(0x24, simulation.MissileBaseColor);
        Assert.Equal(0x47, simulation.ScoreColor);
    }

    [Theory]
    [InlineData(0, 0x84, 0x48, 0x00, 0x24, 0x47)]
    [InlineData(2, 0x84, 0xCE, 0x00, 0xD8, 0x0E)]
    [InlineData(4, 0xDA, 0x48, 0x00, 0x84, 0x88)]
    [InlineData(8, 0x28, 0x4C, 0x84, 0xDA, 0xDA)]
    [InlineData(14, 0x44, 0x00, 0x1A, 0xC8, 0x44)]
    [InlineData(15, 0x44, 0x00, 0x1A, 0xC8, 0x44)]
    [InlineData(16, 0x84, 0x48, 0x00, 0x24, 0x47)]
    public void Wave_index_selects_the_cluster(
        byte waveNumber,
        byte cities,
        byte ibm,
        byte sky,
        byte missileBase,
        byte score)
    {
        var simulation = PlayAtWave(waveNumber);
        Assert.Equal(cities, simulation.CityColor);
        Assert.Equal(ibm, simulation.IbmColor);
        Assert.Equal(sky, simulation.SkyColor);
        Assert.Equal(missileBase, simulation.MissileBaseColor);
        Assert.Equal(score, simulation.ScoreColor);
        Assert.Equal(score, simulation.DigitColor);
    }

    [Fact]
    public void Attract_xors_cluster_bytes_with_color_cycle_mode()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.TestSetColorCycleMode(1);
        simulation.Tick(FrameInput.None);
        Assert.Equal((byte)((0x84 ^ 1) & 0xF7), simulation.CityColor);
        Assert.Equal((byte)((0x00 ^ 1) & 0xF7), simulation.SkyColor);
        Assert.Equal((byte)((0x47 ^ 1) & 0xF7), simulation.ScoreColor);
        Assert.Equal((byte)(((0x47 ^ 1) & 0xF7 ^ 1) & 0xF7), simulation.DigitColor);
    }

    [Fact]
    public void Black_and_white_masks_to_luminance()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(BlackAndWhite: true));
        Assert.Equal(0x04, simulation.CityColor);
        Assert.Equal(0x00, simulation.SkyColor);
        Assert.Equal(0x07, simulation.ScoreColor);
    }

    [Fact]
    public void Play_black_and_white_does_not_apply_the_attract_mask()
    {
        var simulation = PlayAtWave(0);
        simulation.Tick(new FrameInput(BlackAndWhite: true));
        Assert.Equal(0x04, simulation.CityColor);
        Assert.Equal(0x08, simulation.IbmColor);
        Assert.Equal(0x04, simulation.MissileBaseColor);
    }

    [Fact]
    public void City_explosion_audio_replaces_city_color()
    {
        var simulation = PlayAtWave(0);
        simulation.TestSetSoundEngineValues(CartridgeData.SoundCityExplosion);
        simulation.TestSetExplosionAudio(0x3C);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0x3B, simulation.CityColor);
        Assert.Equal(0x24, simulation.MissileBaseColor);
    }

    [Fact]
    public void World_explosion_audio_replaces_missile_base_color()
    {
        var simulation = PlayAtWave(0);
        simulation.TestSetSoundEngineValues(CartridgeData.SoundWorldExplosion);
        simulation.TestSetExplosionAudio(0x2A);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0x29, simulation.MissileBaseColor);
        Assert.Equal(0x00, simulation.SkyColor);
    }

    [Fact]
    public void World_explosion_flag_replaces_sky_color()
    {
        var simulation = PlayAtWave(0);
        simulation.TestSetGameOptions(CartridgeData.WorldExplosion);
        simulation.TestSetSoundEngineValues(CartridgeData.SoundWorldExplosion);
        simulation.TestSetExplosionAudio(0x4A);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0x49, simulation.SkyColor);
        Assert.Equal(0x24, simulation.MissileBaseColor);
    }

    [Fact]
    public void Exploding_abm_color_repeats_the_frame_count_nibble()
    {
        var simulation = PlayAtWave(0);
        simulation.TestSetFrameCount(0x0A);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0xBB, simulation.ExplodingAbmColor);
    }

    [Fact]
    public void Ibm_blinks_white_when_frame_count_bit_three_is_clear()
    {
        var simulation = PlayAtWave(0);
        simulation.TestSetAlternateIbmValues(0);
        simulation.TestSetFrameCount(0);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0x0F, simulation.EnemyMissileColor);

        simulation.TestSetFrameCount(8);
        simulation.Tick(FrameInput.None);
        Assert.Equal(0x00, simulation.EnemyMissileColor);
    }

    [Fact]
    public void Cruise_missiles_use_score_color()
    {
        var simulation = PlayAtWave(0);
        simulation.TestSetAlternateIbmValues(CartridgeData.EnemyMissileTypeCruise);
        simulation.Tick(FrameInput.None);
        Assert.Equal(simulation.ScoreColor, simulation.EnemyMissileColor);
    }

    [Fact]
    public void Attract_selection_digits_are_game_number_and_player_count()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        Assert.Equal(CartridgeData.DigitBlank, simulation.DigitGraphic(0));
        Assert.Equal(1, simulation.DigitGraphic(1));
        Assert.Equal(CartridgeData.DigitBlank, simulation.DigitGraphic(2));
        Assert.Equal(CartridgeData.DigitBlank, simulation.DigitGraphic(3));
        Assert.Equal(CartridgeData.DigitBlank, simulation.DigitGraphic(4));
        Assert.Equal(1, simulation.DigitGraphic(5));
    }

    [Fact]
    public void Raster_city_pixels_use_the_city_color()
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        uint expected = AtariPalette.Argb(simulation.CityColor);
        int index = (Rasterizer.CityTop + CartridgeData.CityHeight - 1) * Simulation.RasterWidth
            + CartridgeData.ObjectHorizontalPositionValues[0];
        Assert.Equal(expected, simulation.RasterArgb[index]);
    }

    [Fact]
    public void Raster_missile_field_uses_sky_color()
    {
        var simulation = PlayAtWave(8);
        uint expected = AtariPalette.Argb(simulation.SkyColor);
        Assert.Equal(0x84, simulation.SkyColor);
        Assert.Equal(expected, simulation.RasterArgb[Rasterizer.MissileFieldTop * Simulation.RasterWidth + 80]);
    }

    [Fact]
    public void Even_and_odd_tia_bytes_share_an_ntsc_entry()
    {
        Assert.Equal(AtariPalette.Argb(0x1A), AtariPalette.Argb(0x1B));
    }

    private static Simulation PlayAtWave(byte waveNumber)
    {
        var simulation = new Simulation();
        simulation.Tick(FrameInput.None);
        simulation.Tick(new FrameInput(Reset: true));
        simulation.TestSetWaveNumber(waveNumber);
        simulation.TestSetGameState(CartridgeData.ResetReleased);
        simulation.Tick(FrameInput.None);
        return simulation;
    }
}
