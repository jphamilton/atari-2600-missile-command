namespace Atari2600;

public sealed class TiaAudio
{
    public const int NtscClockHz = 31400;

    private const int SampleScale = 1024;

    private readonly Channel _channel0 = new();
    private readonly Channel _channel1 = new();
    private int _clockError;

    public void SetChannel0(byte audc, byte audf, byte audv) => _channel0.Set(audc, audf, audv);

    public void SetChannel1(byte audc, byte audf, byte audv) => _channel1.Set(audc, audf, audv);

    public void Fill(Span<short> destination, int sampleRate)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(sampleRate, 1);

        for (var i = 0; i < destination.Length; i++)
        {
            _clockError += NtscClockHz;
            while (_clockError >= sampleRate)
            {
                _channel0.Clock();
                _channel1.Clock();
                _clockError -= sampleRate;
            }

            destination[i] = (short)((_channel0.Level + _channel1.Level) * SampleScale);
        }
    }

    private sealed class Channel
    {
        private byte _audc;
        private byte _audf;
        private byte _audv;
        private int _divMax;
        private int _divCount;
        private int _wave31;
        private int _poly4 = 0x0F;
        private int _poly5 = 0x1F;
        private int _poly9 = 0x1FF;
        private bool _output;

        public int Level => _audv == 0 || _audc is 0 or 11 || !_output ? 0 : _audv;

        public void Set(byte audc, byte audf, byte audv)
        {
            _audc = (byte)(audc & 0x0F);
            _audf = (byte)(audf & 0x1F);
            _audv = (byte)(audv & 0x0F);

            var max = DividerCycles(_audc, _audf);
            if (max == _divMax)
            {
                return;
            }

            if (_divCount == 0 || max == 0)
            {
                _divCount = 0;
            }

            _divMax = max;
            if (_audc is 0 or 11)
            {
                _output = false;
            }
        }

        public void Clock()
        {
            if (_divMax == 0)
            {
                return;
            }

            _divCount++;
            if (_divCount < _divMax)
            {
                return;
            }

            _divCount = 0;
            ClockWaveform();
        }

        private void ClockWaveform()
        {
            switch (_audc)
            {
                case 1:
                    ClockPoly4();
                    break;
                case 2:
                    _wave31++;
                    if (_wave31 == 31)
                    {
                        _wave31 = 0;
                        ClockPoly4();
                    }

                    break;
                case 3:
                    if (ShiftPoly5() != 0)
                    {
                        ClockPoly4();
                    }

                    break;
                case 4:
                case 5:
                case 12:
                case 13:
                    _output = !_output;
                    break;
                case 6:
                case 10:
                case 14:
                    _output = _wave31 < 18;
                    _wave31++;
                    if (_wave31 == 31)
                    {
                        _wave31 = 0;
                    }

                    break;
                case 7:
                case 9:
                case 15:
                    ClockPoly5();
                    break;
                case 8:
                    ClockPoly9();
                    break;
            }
        }

        private void ClockPoly4()
        {
            _output = (_poly4 & 1) != 0;
            var feedback = ((_poly4 >> 1) ^ _poly4) & 1;
            _poly4 = (_poly4 >> 1) | (feedback << 3);
        }

        private void ClockPoly5()
        {
            _output = ShiftPoly5() != 0;
        }

        private int ShiftPoly5()
        {
            var bit = _poly5 & 1;
            var feedback = ((_poly5 >> 2) ^ _poly5) & 1;
            _poly5 = (_poly5 >> 1) | (feedback << 4);
            return bit;
        }

        private void ClockPoly9()
        {
            _output = (_poly9 & 1) != 0;
            var feedback = ((_poly9 >> 4) ^ _poly9) & 1;
            _poly9 = (_poly9 >> 1) | (feedback << 8);
        }

        private static int DividerCycles(byte audc, byte audf)
        {
            if (audc is 0 or 11)
            {
                return 0;
            }

            var cycles = audf + 1;
            if ((audc & 0x0C) == 0x0C && audc != 15)
            {
                cycles *= 3;
            }

            return cycles;
        }
    }
}
