using Atari2600;

namespace Atari2600.Tests;

public sealed class TiaAudioTests
{
    [Fact]
    public void Volume_zero_is_silence()
    {
        var pcm = FillTiaRate(audc0: 5, audf0: 0, audv0: 0, samples: 64);
        Assert.All(pcm, sample => Assert.Equal(0, sample));
    }

    [Fact]
    public void Mode_zero_is_ntsc_silence_even_with_volume()
    {
        var pcm = FillTiaRate(audc0: 0, audf0: 0, audv0: 15, samples: 64);
        Assert.All(pcm, sample => Assert.Equal(0, sample));
    }

    [Fact]
    public void Mode_eleven_is_ntsc_silence_even_with_volume()
    {
        var pcm = FillTiaRate(audc0: 11, audf0: 0, audv0: 15, samples: 64);
        Assert.All(pcm, sample => Assert.Equal(0, sample));
    }

    [Fact]
    public void Mode_five_toggles_every_divider_tick()
    {
        var pcm = FillTiaRate(audc0: 5, audf0: 0, audv0: 8, samples: 16);
        Assert.Equal(pcm[0], pcm[2]);
        Assert.Equal(pcm[1], pcm[3]);
        Assert.NotEqual(pcm[0], pcm[1]);
        Assert.Contains(pcm, sample => sample != 0);
        Assert.Contains(pcm, sample => sample == 0);
    }

    [Fact]
    public void Mode_twelve_has_period_six_at_divider_one()
    {
        var pcm = FillTiaRate(audc0: 12, audf0: 0, audv0: 8, samples: 24);
        Assert.Equal(6, Period(pcm));
    }

    [Fact]
    public void Mode_six_is_eighteen_high_then_thirteen_low()
    {
        var pcm = FillTiaRate(audc0: 6, audf0: 0, audv0: 8, samples: 62);
        var start = Array.FindIndex(pcm, sample => sample != 0);
        var high = RunLength(pcm, start, sample => sample != 0);
        var low = RunLength(pcm, start + high, sample => sample == 0);
        Assert.Equal(18, high);
        Assert.Equal(13, low);
    }

    [Fact]
    public void Mode_eight_follows_the_nine_bit_poly()
    {
        var pcm = FillTiaRate(audc0: 8, audf0: 0, audv0: 8, samples: 10);
        Assert.All(pcm.AsSpan(0, 9).ToArray(), sample => Assert.NotEqual(0, sample));
        Assert.Equal(0, pcm[9]);
    }

    [Fact]
    public void Channels_add()
    {
        var tia = new TiaAudio();
        tia.SetChannel0(5, 0, 8);
        tia.SetChannel1(5, 0, 8);
        var both = new short[8];
        tia.Fill(both, TiaAudio.NtscClockHz);

        var one = FillTiaRate(audc0: 5, audf0: 0, audv0: 8, samples: 8);
        Assert.Equal(one[0] * 2, both[0]);
    }

    [Fact]
    public void Alarm_registers_are_audible_at_device_rate()
    {
        var tia = new TiaAudio();
        tia.SetChannel0(12, 4, 8);
        tia.SetChannel1(0, 0, 0);
        var pcm = new short[44100 / 60];
        tia.Fill(pcm, 44100);
        Assert.Contains(pcm, sample => sample != 0);
    }

    [Fact]
    public void Device_rate_does_not_play_tia_clocks_one_for_one()
    {
        var tia = new TiaAudio();
        tia.SetChannel0(5, 0, 8);
        var pcm = new short[44100];
        tia.Fill(pcm, 44100);

        var crossings = 0;
        for (var i = 1; i < pcm.Length; i++)
        {
            if (pcm[i] != pcm[i - 1])
            {
                crossings++;
            }
        }

        Assert.InRange(crossings, 28000, 35000);
    }

    private static short[] FillTiaRate(byte audc0, byte audf0, byte audv0, int samples)
    {
        var tia = new TiaAudio();
        tia.SetChannel0(audc0, audf0, audv0);
        tia.SetChannel1(0, 0, 0);
        var pcm = new short[samples];
        tia.Fill(pcm, TiaAudio.NtscClockHz);
        return pcm;
    }

    private static int Period(short[] pcm)
    {
        var start = FirstTransition(pcm);
        var next = start + 1;
        while (next < pcm.Length && pcm[next] == pcm[start])
        {
            next++;
        }

        while (next < pcm.Length && pcm[next] != pcm[start])
        {
            next++;
        }

        return next - start;
    }

    private static int FirstTransition(short[] pcm)
    {
        for (var i = 1; i < pcm.Length; i++)
        {
            if (pcm[i] != pcm[i - 1])
            {
                return i;
            }
        }

        throw new InvalidOperationException("waveform never changed");
    }

    private static int RunLength(short[] pcm, int start, Func<short, bool> match)
    {
        var length = 0;
        for (var i = start; i < pcm.Length && match(pcm[i]); i++)
        {
            length++;
        }

        return length;
    }
}
