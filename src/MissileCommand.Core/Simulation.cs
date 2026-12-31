namespace MissileCommand.Core;

public sealed class Simulation
{
    public const int RasterWidth = 160;
    public const int RasterHeight = 192;

    private enum VBlankNext
    {
        CheckForGameReset,
        CheckForGameSelect,
        ProcessSounds,
    }

    private readonly uint[] _raster = new uint[RasterWidth * RasterHeight];
    private readonly byte[] _playerScore = new byte[6];
    private readonly byte[] _cityGraphicPointers = new byte[12];
    private readonly byte[] _launchedAbmHorizPositions = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _launchedAbmVertPositions = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _launchedAbmAttributes = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _launchedAbmGreatestDistance = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _abmOriginToTargetDiffChange = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _abmDistanceChangeValues = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _abmOriginToTargetDifference = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _explodingAbmAnimationIndexes = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _explodingAbmHorizPos = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _explodingAbmVertPos = new byte[CartridgeData.MaxLaunchedAbm];
    private readonly byte[] _bonusCitiesRewarded = new byte[2];

    private byte _frameCount;
    private byte _colorCycleMode;
    private byte _gameState;
    private byte _gameSelection;
    private byte _selectDebounce;
    private byte _gameVariation;
    private byte _gameOptions;
    private byte _waveNumber;
    private byte _currentPlayerNumber;
    private byte _player1CityArray;
    private byte _player2CityArray;
    private byte _randomLo;
    private byte _randomHi;
    private byte _soundEngineValues;
    private byte _targetControlHorizIntPos;
    private byte _targetControlVertIntPos;
    private byte _targetControlHorizFracPos;
    private byte _targetControlVertFracPos;
    private byte _ibmFractionalDelay;
    private byte _waveTransitionTimerValue;
    private byte _remainingWaveCruiseMissiles;
    private byte _currentIbmVertPos;
    private byte _alternateIbmVertPos;
    private byte _currentIbmNusizValue;
    private byte _alternateIbmNusizValue;
    private byte _currentIbmHorizPos;
    private byte _alternateIbmHorizPos;
    private byte _currentIbmValues;
    private byte _alternateIbmValues;
    private byte _currentIbmSlopeFraction;
    private byte _alternateIbmSlopeFraction;
    private readonly byte[] _ibmVerticalDelay = new byte[2];
    private readonly byte[] _cruiseMissileVerticalDelay = new byte[2];
    private byte _launchingBaseAbms;
    private byte _abmMoveFromReserveDelay;
    private byte _launchedAbmIndex;
    private byte _explodingAbmState;
    private byte _leftAudioValues;
    private byte _explosionAudioValues;
    private byte _audc0;
    private byte _audf0;
    private byte _audv0;
    private byte _audc1;
    private byte _audf1;
    private byte _audv1;
    private readonly byte[] _objectColorValues = new byte[5];
    private readonly byte[] _digitGraphicPointers = new byte[CartridgeData.ScoreDigitCount];
    private byte _explodingAbmColor;
    private byte _enemyMissileColor;
    private byte _digitColor;
    private byte _hueMask;
    private byte _tmpColorXor;

    public Simulation()
    {
        Array.Fill(_raster, 0xFF000000u);
        ColdStart();
    }

    public ReadOnlySpan<uint> RasterArgb => _raster;

    public byte FrameCount => _frameCount;
    public byte ColorCycleMode => _colorCycleMode;
    public byte GameState => _gameState;
    public byte GameSelection => _gameSelection;
    public byte GameVariation => _gameVariation;
    public byte GameOptions => _gameOptions;
    public byte WaveNumber => _waveNumber;
    public byte CurrentPlayerNumber => _currentPlayerNumber;
    public byte Player1CityArray => _player1CityArray;
    public byte Player2CityArray => _player2CityArray;
    public byte SelectDebounce => _selectDebounce;
    public byte RandomLo => _randomLo;
    public byte RandomHi => _randomHi;
    public byte SoundEngineValues => _soundEngineValues;
    public byte TargetControlHoriz => _targetControlHorizIntPos;
    public byte TargetControlVert => _targetControlVertIntPos;
    public byte IbmFractionalDelay => _ibmFractionalDelay;
    public byte WaveTransitionTimer => _waveTransitionTimerValue;
    public byte RemainingWaveIbms => _waveTransitionTimerValue;
    public byte RemainingWaveCruiseMissiles => _remainingWaveCruiseMissiles;
    public byte CurrentIbmVertPos => _currentIbmVertPos;
    public byte AlternateIbmVertPos => _alternateIbmVertPos;
    public byte CurrentIbmNusiz => _currentIbmNusizValue;
    public byte AlternateIbmNusiz => _alternateIbmNusizValue;
    public byte CurrentIbmHorizPos => _currentIbmHorizPos;
    public byte AlternateIbmHorizPos => _alternateIbmHorizPos;
    public byte CurrentIbmValues => _currentIbmValues;
    public byte AlternateIbmValues => _alternateIbmValues;
    public byte CurrentIbmSlopeFraction => _currentIbmSlopeFraction;
    public byte AlternateIbmSlopeFraction => _alternateIbmSlopeFraction;
    public byte LaunchingBaseAbms => _launchingBaseAbms;
    public byte AbmMoveFromReserveDelay => _abmMoveFromReserveDelay;
    public byte LaunchedAbmIndex => _launchedAbmIndex;
    public byte ExplodingAbmState => _explodingAbmState;
    public byte LeftAudioValues => _leftAudioValues;
    public byte RemainingCityTallyIndex => _leftAudioValues;
    public byte ExplosionAudioValues => _explosionAudioValues;
    public byte Audc0 => _audc0;
    public byte Audf0 => _audf0;
    public byte Audv0 => _audv0;
    public byte Audc1 => _audc1;
    public byte Audf1 => _audf1;
    public byte Audv1 => _audv1;
    public byte CityColor => _objectColorValues[0];
    public byte IbmColor => _objectColorValues[1];
    public byte SkyColor => _objectColorValues[2];
    public byte MissileBaseColor => _objectColorValues[3];
    public byte ScoreColor => _objectColorValues[4];
    public byte ExplodingAbmColor => _explodingAbmColor;
    public byte EnemyMissileColor => _enemyMissileColor;
    public byte DigitColor => _digitColor;
    public byte HueMask => _hueMask;
    public IReadOnlyList<byte> Score => _playerScore;

    public byte ObjectHorizontalPosition(int index) => CartridgeData.ObjectHorizontalPositionValues[index];

    public byte CityGraphicLsb(int city) => _cityGraphicPointers[city * 2];

    public byte CityGraphicMsb(int city) => _cityGraphicPointers[city * 2 + 1];

    public byte BonusCitiesRewarded(int player) => _bonusCitiesRewarded[player];

    public byte DigitGraphic(int index) => _digitGraphicPointers[index];

    public byte AbmHoriz(int slot) => _launchedAbmHorizPositions[slot];

    public byte AbmVert(int slot) => _launchedAbmVertPositions[slot];

    public byte AbmAttributes(int slot) => _launchedAbmAttributes[slot];

    public byte AbmExplosionHoriz(int slot) => _explodingAbmHorizPos[slot];

    public byte AbmExplosionVert(int slot) => _explodingAbmVertPos[slot];

    public byte AbmAnimationIndex(int slot) => _explodingAbmAnimationIndexes[slot];

    public byte IbmVerticalDelay(int parity) => _ibmVerticalDelay[parity];

    public byte CruiseMissileVerticalDelay(int parity) => _cruiseMissileVerticalDelay[parity];

    public void Tick(in FrameInput input)
    {
        IncrementFrameCount();
        if (_abmMoveFromReserveDelay != 0)
        {
            _abmMoveFromReserveDelay--;
            if (_abmMoveFromReserveDelay == 0)
            {
                MoveAbmsFromReserve();
            }
        }

        VBlankNext next = TallyPointsForRemainingAbmsAndCities();
        if (next == VBlankNext.ProcessSounds)
        {
            FinishVblank(in input);
            return;
        }

        if (next == VBlankNext.CheckForGameSelect)
        {
            CheckForGameSelect(in input);
        }
        else
        {
            CheckForGameReset(in input);
        }

        if ((_gameOptions & CartridgeData.WorldExplosion) != 0)
        {
            FinishVblank(in input);
            return;
        }

        // The pointer can jump, so it lands before the button is read. The stick keeps the cartridge order.
        ApplyPointer(in input);
        CheckForActionButtonPressed(in input);
        ReadJoystickValues(in input);
        SwapEnemyMissileSlots();
        if (_currentIbmNusizValue == CartridgeData.IdleNusiz)
        {
            PickIbmTarget();
        }

        MoveEnemyMissileVertically();
        FinishVblank(in input);
    }

    internal void TestSetRandom(byte lo, byte hi)
    {
        _randomLo = lo;
        _randomHi = hi;
    }

    internal byte TestNextRandom() => NextRandom();

    internal void TestSetGameState(byte value) => _gameState = value;

    internal void TestSetGameVariation(byte value) => _gameVariation = value;

    internal void TestSetGameOptions(byte value) => _gameOptions = value;

    internal void TestSetWaveNumber(byte value) => _waveNumber = value;

    internal void TestSetWaveTimer(byte value) => _waveTransitionTimerValue = value;

    internal void TestSetLaunchingBaseAbms(byte value) => _launchingBaseAbms = value;

    internal void TestSetAbmMoveFromReserveDelay(byte value) => _abmMoveFromReserveDelay = value;

    internal void TestSetRemainingCruise(byte value) => _remainingWaveCruiseMissiles = value;

    internal void TestSetCurrentIbmNusiz(byte value) => _currentIbmNusizValue = value;

    internal void TestSetAlternateIbmNusiz(byte value) => _alternateIbmNusizValue = value;

    internal void TestSetCurrentIbmVertPos(byte value) => _currentIbmVertPos = value;

    internal void TestSetAlternateIbmVertPos(byte value) => _alternateIbmVertPos = value;

    internal void TestSetCurrentIbmHorizPos(byte value) => _currentIbmHorizPos = value;

    internal void TestSetAlternateIbmHorizPos(byte value) => _alternateIbmHorizPos = value;

    internal void TestSetCurrentIbmValues(byte value) => _currentIbmValues = value;

    internal void TestSetAlternateIbmValues(byte value) => _alternateIbmValues = value;

    internal void TestSetCurrentIbmSlopeFraction(byte value) => _currentIbmSlopeFraction = value;

    internal void TestSetAlternateIbmSlopeFraction(byte value) => _alternateIbmSlopeFraction = value;

    internal void TestSetIbmFractionalDelay(byte value) => _ibmFractionalDelay = value;

    internal void TestSetIbmVerticalDelay(int parity, byte value) => _ibmVerticalDelay[parity] = value;

    internal void TestSetCruiseMissileVerticalDelay(int parity, byte value)
        => _cruiseMissileVerticalDelay[parity] = value;

    internal byte TestSpawnedIbmSlope(byte aimedX, byte targetX)
        => SpawnedIbmSlope(aimedX, targetX);

    internal byte TestHorizontalAdjustment(byte deltaY, byte slope)
        => DetermineIbmHorizontalAdjustment(deltaY, slope);

    internal byte TestCollisionBoxArea(byte abmX, byte abmY, byte copyX, byte copyY)
        => ComputeAbmAndIbmCollisionBoxArea(abmX, abmY, copyX, copyY);

    internal void TestSetFrameCount(byte value) => _frameCount = value;

    internal void TestSetColorCycleMode(byte value) => _colorCycleMode = value;

    internal void TestSetLaunchedAbmIndex(byte value) => _launchedAbmIndex = value;

    internal void TestSetAbmExploding(int slot, byte horiz, byte vert, byte animation)
    {
        _launchedAbmAttributes[slot] = (byte)(CartridgeData.AbmActive | CartridgeData.AbmExplodingFlag);
        _launchedAbmHorizPositions[slot] = horiz;
        _launchedAbmVertPositions[slot] = vert;
        _explodingAbmAnimationIndexes[slot] = animation;
    }

    internal void TestSetCurrentPlayer(byte value) => _currentPlayerNumber = value;

    internal void TestSetPlayer1CityArray(byte value) => _player1CityArray = value;

    internal void TestSetPlayer2CityArray(byte value) => _player2CityArray = value;

    internal void TestSetSoundEngineValues(byte value) => _soundEngineValues = value;

    internal void TestSetLeftAudioValues(byte value) => _leftAudioValues = value;

    internal void TestSetExplosionAudio(byte value) => _explosionAudioValues = value;

    internal void TestSetBonusCitiesRewarded(int player, byte value) => _bonusCitiesRewarded[player] = value;

    internal void TestCheckToRewardBonusCities() => CheckToRewardBonusCities();

    internal void TestSetCityGraphicLsb(int city, byte lsb) => _cityGraphicPointers[city * 2] = lsb;

    internal void TestSetScore(int player, byte ones, byte hundreds, byte tenThousands)
    {
        _playerScore[player] = ones;
        _playerScore[player + 2] = hundreds;
        _playerScore[player + 4] = tenThousands;
    }

    internal void TestIncrementScore(byte ones, byte hundreds) => IncrementScore(ones, hundreds);

    internal void TestHitCity(int city) => HitCity(city);

    internal void TestHitMissileBase() => HitMissileBase();

    internal void TestHitPlanetObjectsAt(byte copyX) => HitPlanetObjectsAt(copyX);

    internal bool TestCopyHitsPlanetObject(byte copyX, int objectIndex)
        => CopyHitsPlanetObject(copyX, objectIndex);

    internal void TestSetCityGraphicPointerLsbValues() => SetCityGraphicPointerLsbValues();

    internal void TestSetTargetControl(byte horiz, byte vert, byte horizFrac = 0, byte vertFrac = 0)
    {
        _targetControlHorizIntPos = horiz;
        _targetControlVertIntPos = vert;
        _targetControlHorizFracPos = horizFrac;
        _targetControlVertFracPos = vertFrac;
    }

    internal void TestSetAbmAnimationIndex(int slot, byte value) => _explodingAbmAnimationIndexes[slot] = value;

    internal byte TestTargetControlHorizFrac => _targetControlHorizFracPos;

    internal byte TestTargetControlVertFrac => _targetControlVertFracPos;

    private void ColdStart()
    {
        _gameState = CartridgeData.ColdStartGameState;
        _gameSelection = 1;
    }

    private void IncrementFrameCount()
    {
        _frameCount++;
        if (_frameCount != 0)
        {
            return;
        }

        _colorCycleMode++;
        if ((_gameState & CartridgeData.GameOver) == 0)
        {
            return;
        }

        if ((_gameVariation & CartridgeData.TwoPlayerGame) == 0)
        {
            return;
        }

        _currentPlayerNumber ^= 1;
    }

    private VBlankNext TallyPointsForRemainingAbmsAndCities()
    {
        if ((_gameState & CartridgeData.GameOver) != 0)
        {
            _waveTransitionTimerValue = CartridgeData.AttractWaveTimer;
        }

        if (_waveTransitionTimerValue == CartridgeData.WaveTransitionAbmTally)
        {
            if (_leftAudioValues != 0)
            {
                return VBlankNext.CheckForGameReset;
            }

            _leftAudioValues = CartridgeData.InitAbmTallyVolume;
            if (_launchingBaseAbms == 0)
            {
                MoveAbmsFromReserve();
                if (_launchingBaseAbms == 0)
                {
                    return TallyPointsForRemainingCities();
                }
            }

            _soundEngineValues = CartridgeData.SoundRemainingAbmTally;
            _launchingBaseAbms--;
            IncrementScore(CartridgeData.UnusedAbmPointsOnes, 0);
            return VBlankNext.CheckForGameReset;
        }

        if (_waveTransitionTimerValue == CartridgeData.WaveTransitionCityTally)
        {
            return TallySavedCities();
        }

        return DecrementWaveTransitionTimer();
    }

    private VBlankNext TallyPointsForRemainingCities()
    {
        _waveTransitionTimerValue = CartridgeData.WaveTransitionCityTally;
        _soundEngineValues = CartridgeData.SoundTurnOffVolume;
        _leftAudioValues = 0;
        return TallySavedCities();
    }

    private VBlankNext TallySavedCities()
    {
        if (_waveTransitionTimerValue != CartridgeData.WaveTransitionCityTally)
        {
            return DecrementWaveTransitionTimer();
        }

        if ((_frameCount & 0x0F) != 0)
        {
            return VBlankNext.CheckForGameReset;
        }

        byte index = _leftAudioValues;
        while (index < CartridgeData.MaxCities)
        {
            byte pointerOffset = CartridgeData.CityBonusTallyOrder[index];
            if (_cityGraphicPointers[pointerOffset] == CartridgeData.CitySpriteLsb)
            {
                _cityGraphicPointers[pointerOffset] = CartridgeData.DestroyedCityLsb;
                index++;
                _leftAudioValues = index;
                IncrementScore(0, CartridgeData.SavedCityPointsHundreds);
                _soundEngineValues = CartridgeData.SoundRemainingCitiesTally;
                return VBlankNext.CheckForGameReset;
            }

            index++;
        }

        _waveTransitionTimerValue = CartridgeData.InitWaveTransitionTimerAlarm;
        _leftAudioValues = CartridgeData.SoundBeginningWaveAlarmFrequency;
        _soundEngineValues = CartridgeData.SoundBeginningWaveAlarm;
        CheckToRewardBonusCities();
        return VBlankNext.ProcessSounds;
    }

    private VBlankNext DecrementWaveTransitionTimer()
    {
        if (_soundEngineValues == CartridgeData.SoundBonusCity)
        {
            return VBlankNext.CheckForGameReset;
        }

        if ((sbyte)_waveTransitionTimerValue >= 0)
        {
            return VBlankNext.CheckForGameReset;
        }

        if ((_frameCount & 3) != 0)
        {
            return VBlankNext.CheckForGameReset;
        }

        _waveTransitionTimerValue--;
        if ((sbyte)_waveTransitionTimerValue >= 0)
        {
            InitializeWaveValues();
            return VBlankNext.CheckForGameSelect;
        }

        if (_waveTransitionTimerValue != CartridgeData.WaveTransitionInitTargetControl)
        {
            return VBlankNext.CheckForGameReset;
        }

        _targetControlHorizIntPos = CartridgeData.InitTargetControlPosition;
        _targetControlVertIntPos = CartridgeData.InitTargetControlPosition;
        CheckToIncrementWaveNumber();
        return VBlankNext.CheckForGameReset;
    }

    private void InitializeWaveValues()
    {
        byte waveIndex = CartridgeData.MaxWaveNumber;
        if (_waveNumber < CartridgeData.MaxWaveNumber + 1)
        {
            waveIndex = _waveNumber;
        }

        byte ibms = CartridgeData.MaximumWaveIbmValues[waveIndex];
        if ((_gameOptions & CartridgeData.ChildGame) != 0)
        {
            ibms >>= 1;
        }

        _waveTransitionTimerValue = ibms;
        _remainingWaveCruiseMissiles = CartridgeData.MaximumWaveCruiseMissileValues[waveIndex];
        _launchingBaseAbms = CartridgeData.InitNumberLaunchAbm;
        for (var i = CartridgeData.MaxLaunchedAbm - 1; i >= 0; i--)
        {
            _launchedAbmHorizPositions[i] = CartridgeData.XMid;
            _launchedAbmVertPositions[i] = CartridgeData.InitAbmVertPosition;
            _launchedAbmAttributes[i] = 0;
        }

        _currentIbmNusizValue = CartridgeData.IdleNusiz;
        _alternateIbmNusizValue = CartridgeData.IdleNusiz;
        _soundEngineValues = CartridgeData.SoundTurnOffVolume;
        _gameState = CartridgeData.ResetReleased;
    }

    private void CheckForGameReset(in FrameInput input)
    {
        if ((_gameState & CartridgeData.ResetReleased) == 0)
        {
            ResetCityAndDigitSprites(in input);
            return;
        }

        if (input.Reset && !input.Select)
        {
            StartNewGame(in input);
            return;
        }

        CheckForGameSelect(in input);
    }

    private void StartNewGame(in FrameInput input)
    {
        _gameState = 0;
        ResetCityAndDigitSprites(in input);
    }

    private void ResetCityAndDigitSprites(in FrameInput input)
    {
        for (var i = 0; i < 6; i++)
        {
            _cityGraphicPointers[i * 2] = CartridgeData.CitySpriteLsb;
            _cityGraphicPointers[i * 2 + 1] = CartridgeData.CitySpriteMsb;
        }

        Array.Clear(_playerScore);
        _player2CityArray = 0;
        _currentPlayerNumber = 0;
        _gameOptions = 0;
        _bonusCitiesRewarded[0] = 0;
        _bonusCitiesRewarded[1] = 0;

        byte selection = _gameSelection;
        byte variation = GameVariationAt(selection);
        _player1CityArray = CartridgeData.IntactCityArray;
        if (selection >= 0x18)
        {
            selection = BcdSubtract(selection, 0x17);
            variation = GameVariationAt(selection);
            variation |= CartridgeData.TwoPlayerGame;
            _player2CityArray = CartridgeData.IntactCityArray;
            _currentPlayerNumber = 1;
        }

        _gameVariation = variation;
        if (selection == 0x17)
        {
            _gameOptions = CartridgeData.ChildGame;
        }

        _waveNumber = (byte)((variation & CartridgeData.StartingWaveMask) - 1);
        _currentIbmVertPos = CartridgeData.MissileKernelHeight;
        _alternateIbmVertPos = CartridgeData.MissileKernelHeight;
        _gameState |= CartridgeData.ResetReleased;
        if ((_gameState & CartridgeData.GameOver) == 0)
        {
            _targetControlVertIntPos = CartridgeData.InitTargetControlPosition;
            _targetControlHorizIntPos = CartridgeData.InitTargetControlPosition;
            _soundEngineValues = CartridgeData.SoundBeginningWaveAlarm;
            _leftAudioValues = CartridgeData.SoundBeginningWaveAlarmFrequency;
            byte delay = (_gameOptions & CartridgeData.ChildGame) == 0
                ? (byte)(CartridgeData.InitIbmVertDelay - CartridgeData.IbmVertDelayIncrement)
                : unchecked((byte)(CartridgeData.InitIbmVertDelayChild - CartridgeData.IbmVertDelayIncrement));
            byte y = (byte)(_waveNumber + 1);
            do
            {
                delay += CartridgeData.IbmVertDelayIncrement;
                y--;
            } while ((sbyte)y >= 0);

            _ibmFractionalDelay = delay;
            _waveTransitionTimerValue = CartridgeData.WaveTransitionNewWave;
            byte seed = (byte)(_frameCount | 2);
            _randomLo = seed;
            _randomHi = seed;
        }

        CheckForGameSelect(in input);
    }

    private void CheckForGameSelect(in FrameInput input)
    {
        byte delay = input.Select && input.Reset
            ? CartridgeData.SelectAndResetRepeatMask
            : CartridgeData.SelectRepeatMask;
        if (!input.Select)
        {
            _selectDebounce = 0xFF;
            return;
        }

        _gameState = 0xFF;
        if ((_selectDebounce & 0x80) == 0)
        {
            if (((_selectDebounce ^ _frameCount) & delay) != 0)
            {
                return;
            }
        }

        _selectDebounce = (byte)(_frameCount & delay);
        byte next = BcdAdd(_gameSelection, 1);
        _gameSelection = next == CartridgeData.MaxGameSelection + 1 ? (byte)1 : next;
        _soundEngineValues = CartridgeData.SoundTurnOffVolume;
        _colorCycleMode = 0;
        _waveNumber = 0;
        _targetControlVertIntPos = 0;
        _targetControlHorizIntPos = 0;
    }

    private void MoveAbmsFromReserve()
    {
        byte used = (byte)(_gameState & CartridgeData.ReservedMissileDumpMask);
        if (used == 0)
        {
            _gameState |= 1;
            _launchingBaseAbms = CartridgeData.InitNumberLaunchAbm;
            return;
        }

        if (used == 1)
        {
            _gameState |= 2;
            _launchingBaseAbms = CartridgeData.InitNumberLaunchAbm;
            return;
        }

        _launchingBaseAbms = 0;
    }

    private void CheckForActionButtonPressed(in FrameInput input)
    {
        NextRandom();
        if (!input.Fire)
        {
            _explodingAbmState = (byte)(_explodingAbmState & ~CartridgeData.ActionButtonDebounceMask);
            DetermineAbmMovementValue(in input);
            return;
        }

        if ((_explodingAbmState & CartridgeData.ActionButtonDebounceMask) != 0)
        {
            DetermineAbmMovementValue(in input);
            return;
        }

        for (var slot = CartridgeData.MaxLaunchedAbm - 1; slot >= 0; slot--)
        {
            if ((_launchedAbmAttributes[slot] & CartridgeData.AbmActive) == 0)
            {
                LaunchAbm(slot, in input);
                return;
            }
        }

        PlayAbmExhaustionIfIdle();
        DetermineAbmMovementValue(in input);
    }

    private void LaunchAbm(int slot, in FrameInput input)
    {
        _explodingAbmState |= CartridgeData.ActionButtonDebounceMask;
        if ((sbyte)_waveTransitionTimerValue < 0)
        {
            DetermineAbmMovementValue(in input);
            return;
        }

        if (_launchingBaseAbms == 0)
        {
            PlayAbmExhaustionIfIdle();
            DetermineAbmMovementValue(in input);
            return;
        }

        _launchingBaseAbms--;
        if (_launchingBaseAbms == 0)
        {
            MoveAbmsFromReserve();
        }

        if (_soundEngineValues < CartridgeData.SoundAbmExploding)
        {
            _soundEngineValues = (byte)((_soundEngineValues & CartridgeData.SoundEngineLeftChannelMask)
                | CartridgeData.SoundAbmLaunching);
            _explosionAudioValues = CartridgeData.AbmLaunchingSoundIndex;
        }

        DetermineLaunchedAbmTargetValues(slot);
        DetermineAbmMovementValue(in input);
    }

    private void PlayAbmExhaustionIfIdle()
    {
        if ((_soundEngineValues & CartridgeData.SoundEngineLeftChannelMask) != 0)
        {
            return;
        }

        _leftAudioValues = 0;
        _soundEngineValues |= CartridgeData.SoundAbmExhaustion;
    }

    private void DetermineLaunchedAbmTargetValues(int slot)
    {
        int horizDelta = CartridgeData.XMid - _targetControlHorizIntPos;
        byte dx;
        if (horizDelta < 0)
        {
            _launchedAbmHorizPositions[slot]++;
            dx = (byte)(_targetControlHorizIntPos - CartridgeData.XMid);
        }
        else
        {
            dx = (byte)horizDelta;
        }

        byte dy = (byte)(_targetControlVertIntPos - CartridgeData.InitAbmVertPosition);
        byte major;
        byte minor;
        byte attributes;
        if (dy < dx)
        {
            major = dx;
            minor = dy;
            attributes = CartridgeData.AbmActive;
        }
        else
        {
            major = dy;
            minor = dx;
            attributes = CartridgeData.AbmActive | CartridgeData.AbmVertDistanceGreater;
        }

        _launchedAbmAttributes[slot] = attributes;
        _launchedAbmGreatestDistance[slot] = major;
        _abmOriginToTargetDiffChange[slot] = major;
        _abmDistanceChangeValues[slot] = minor;
        _abmOriginToTargetDifference[slot] = 0;
    }

    private void DetermineAbmMovementValue(in FrameInput input)
    {
        bool expert = _currentPlayerNumber == 0 ? input.Player0DifficultyA : input.Player1DifficultyA;
        byte increment = expert ? CartridgeData.AbmExpertMovementValue : CartridgeData.AbmAmateurMovementValue;
        for (var slot = CartridgeData.MaxLaunchedAbm - 1; slot >= 0; slot--)
        {
            if ((_launchedAbmAttributes[slot] & CartridgeData.AbmActive) != 0)
            {
                MoveActiveAbm(slot, increment);
            }
        }
    }

    private void MoveActiveAbm(int slot, byte increment)
    {
        byte attributes = _launchedAbmAttributes[slot];
        if ((attributes & CartridgeData.AbmExplodingFlag) != 0)
        {
            return;
        }

        byte error = (byte)(_abmOriginToTargetDifference[slot] + _abmDistanceChangeValues[slot]);
        _abmOriginToTargetDifference[slot] = error;
        if (error >= _abmOriginToTargetDiffChange[slot])
        {
            _abmOriginToTargetDifference[slot] -= _abmOriginToTargetDiffChange[slot];
            if ((attributes & CartridgeData.AbmDistanceMask) != 0)
            {
                StepAbmHoriz(slot, increment);
            }
            else
            {
                StepAbmVert(slot, increment);
            }
        }

        if ((attributes & CartridgeData.AbmDistanceMask) != 0)
        {
            StepAbmVert(slot, increment);
        }
        else
        {
            StepAbmHoriz(slot, increment);
        }

        int remaining = _launchedAbmGreatestDistance[slot] - increment;
        _launchedAbmGreatestDistance[slot] = (byte)remaining;
        if (remaining < 0 || _launchedAbmGreatestDistance[slot] == 0)
        {
            ExplodeAbm(slot);
        }
    }

    private void StepAbmHoriz(int slot, byte increment)
    {
        if (CartridgeData.XMid >= _launchedAbmHorizPositions[slot])
        {
            _launchedAbmHorizPositions[slot] -= increment;
        }
        else
        {
            _launchedAbmHorizPositions[slot] += increment;
        }
    }

    private void StepAbmVert(int slot, byte increment)
    {
        _launchedAbmVertPositions[slot] += increment;
    }

    private void ExplodeAbm(int slot)
    {
        _launchedAbmAttributes[slot] |= CartridgeData.AbmExplodingFlag;
        _explodingAbmAnimationIndexes[slot] = 0;
        byte horiz = _launchedAbmHorizPositions[slot];
        bool borrow = horiz < CartridgeData.AbmExplosionPositionOffset;
        _explodingAbmHorizPos[slot] = (byte)(horiz - CartridgeData.AbmExplosionPositionOffset);
        byte vert = _launchedAbmVertPositions[slot];
        _explodingAbmVertPos[slot] = (byte)(vert - CartridgeData.AbmExplosionPositionOffset - (borrow ? 1 : 0));
    }

    private void DetermineCurrentLaunchedAbmIndex()
    {
        if (_launchedAbmIndex == 0)
        {
            _launchedAbmIndex = CartridgeData.MaxLaunchedAbm - 1;
        }
        else
        {
            _launchedAbmIndex--;
        }

        byte nibble = (byte)(_frameCount & 0x0F);
        _explodingAbmColor = (byte)((nibble << 4) | nibble);

        if ((_frameCount & 7) != 0)
        {
            return;
        }

        for (var slot = CartridgeData.MaxLaunchedAbm - 1; slot >= 0; slot--)
        {
            _explodingAbmAnimationIndexes[slot]++;
            if (_explodingAbmAnimationIndexes[slot] != CartridgeData.AbmExplosionAnimationLength)
            {
                continue;
            }

            _launchedAbmAttributes[slot] = 0;
            _launchedAbmHorizPositions[slot] = CartridgeData.XMid;
            _launchedAbmVertPositions[slot] = CartridgeData.InitAbmVertPosition;
        }
    }

    private void ApplyPointer(in FrameInput input)
    {
        if (_waveTransitionTimerValue >= CartridgeData.WaveTransitionInitTargetControl
            || input.Pointer is not { } pointer)
        {
            return;
        }

        _targetControlHorizIntPos = pointer.Horiz;
        _targetControlVertIntPos = pointer.Vert;
        _targetControlHorizFracPos = 0;
        _targetControlVertFracPos = 0;
        ClampTargetControl();
    }

    private void ReadJoystickValues(in FrameInput input)
    {
        if (_waveTransitionTimerValue >= CartridgeData.WaveTransitionInitTargetControl
            || input.Pointer is not null)
        {
            return;
        }

        byte index = 0;
        if ((_gameOptions & CartridgeData.ChildGame) != 0)
        {
            index = 4;
        }
        else if ((_gameVariation & CartridgeData.FastTargetControl) != 0)
        {
            index = 2;
        }

        byte fracAdd = CartridgeData.TargetControlFractionalDelayValues[index];
        byte intAdd = CartridgeData.TargetControlFractionalDelayValues[index + 1];
        if (input.Right)
        {
            AddTargetControl(ref _targetControlHorizFracPos, ref _targetControlHorizIntPos, fracAdd, intAdd);
        }

        if (input.Left)
        {
            SubtractTargetControl(ref _targetControlHorizFracPos, ref _targetControlHorizIntPos, fracAdd, intAdd);
        }

        if (input.Down)
        {
            SubtractTargetControl(ref _targetControlVertFracPos, ref _targetControlVertIntPos, fracAdd, intAdd);
        }

        if (input.Up)
        {
            AddTargetControl(ref _targetControlVertFracPos, ref _targetControlVertIntPos, fracAdd, intAdd);
        }

        ClampTargetControl();
    }

    private void ClampTargetControl()
    {
        _targetControlHorizIntPos = PointerTarget.ClampHoriz(_targetControlHorizIntPos);
        _targetControlVertIntPos = PointerTarget.ClampVert(_targetControlVertIntPos);
    }

    private static void AddTargetControl(ref byte frac, ref byte integer, byte fracAdd, byte intAdd)
    {
        int fracSum = frac + fracAdd;
        frac = (byte)fracSum;
        integer = (byte)(integer + intAdd + (fracSum >> 8));
    }

    private static void SubtractTargetControl(ref byte frac, ref byte integer, byte fracAdd, byte intAdd)
    {
        int fracDiff = frac - fracAdd;
        frac = (byte)fracDiff;
        integer = (byte)(integer - intAdd - (fracDiff < 0 ? 1 : 0));
    }

    private void FinishVblank(in FrameInput input)
    {
        DetermineCurrentLaunchedAbmIndex();
        AnimateCityExplosions();
        ProcessSounds();
        SetObjectColors(input.BlackAndWhite);
        DisplayGameSelectionValues();
        ApplyPostDigitColors();
        Overscan();
        DrawRaster();
    }

    private void AnimateCityExplosions()
    {
        for (var x = 10; x >= 0; x -= 2)
        {
            byte lsb = _cityGraphicPointers[x];
            if (lsb == CartridgeData.CitySpriteLsb
                || lsb == CartridgeData.DestroyedCityLsb
                || lsb == CartridgeData.ProgrammerInitialsLsb)
            {
                continue;
            }

            if ((_frameCount & 0x0F) != 0)
            {
                continue;
            }

            _cityGraphicPointers[x] += CartridgeData.CityHeight;
        }
    }

    private void HitPlanetObjectsAt(byte copyX)
    {
        for (var i = 0; i < CartridgeData.PlanetObjectCount; i++)
        {
            if (!CopyHitsPlanetObject(copyX, i))
            {
                continue;
            }

            if (i == CartridgeData.MissileBaseIndex)
            {
                HitMissileBase();
            }
            else
            {
                HitCity(i);
            }

            return;
        }
    }

    private void HitCity(int city)
    {
        int offset = city * 2;
        if (_cityGraphicPointers[offset] == CartridgeData.DestroyedCityLsb)
        {
            _cityGraphicPointers[offset] = CartridgeData.CityExplosion2Lsb;
            return;
        }

        _cityGraphicPointers[offset] = CartridgeData.CityExplosion0Lsb;
        _soundEngineValues = (byte)((_soundEngineValues & CartridgeData.SoundEngineLeftChannelMask)
            | CartridgeData.SoundCityExplosion);
        _explosionAudioValues = CartridgeData.CityExplosionEnvelope;
    }

    private void HitMissileBase()
    {
        _abmMoveFromReserveDelay = CartridgeData.AbmReserveMoveDelay;
        _soundEngineValues = (byte)((_soundEngineValues & CartridgeData.SoundEngineLeftChannelMask)
            | CartridgeData.SoundWorldExplosion);
        _explosionAudioValues = CartridgeData.WorldExplosionEnvelope;
        _launchingBaseAbms = 0;
    }

    private static bool CopyHitsPlanetObject(byte copyX, int objectIndex)
    {
        byte left = (byte)(CartridgeData.ObjectHorizontalPositionValues[objectIndex] - 4);
        if (left >= copyX)
        {
            return false;
        }

        byte right = (byte)(left + 8);
        return right >= copyX;
    }

    private void DisplayGameSelectionValues()
    {
        int player = _currentPlayerNumber;
        if ((_gameState & CartridgeData.GameSelectionScreen) != 0)
        {
            _playerScore[player + 4] = _gameSelection;
            _playerScore[player + 2] = 0;
            _playerScore[player] = (byte)(_gameSelection >= 0x18 ? 2 : 1);
        }

        ConvertBcdToDigitPointers(player);
    }

    private void ConvertBcdToDigitPointers(int player)
    {
        _digitGraphicPointers[0] = (byte)(_playerScore[player + 4] >> 4);
        _digitGraphicPointers[1] = (byte)(_playerScore[player + 4] & 0x0F);
        _digitGraphicPointers[2] = (byte)(_playerScore[player + 2] >> 4);
        _digitGraphicPointers[3] = (byte)(_playerScore[player + 2] & 0x0F);
        _digitGraphicPointers[4] = (byte)(_playerScore[player] >> 4);
        _digitGraphicPointers[5] = (byte)(_playerScore[player] & 0x0F);
        for (var i = 0; i < CartridgeData.ScoreDigitCount - 1; i++)
        {
            if (_digitGraphicPointers[i] != 0)
            {
                break;
            }

            _digitGraphicPointers[i] = CartridgeData.DigitBlank;
        }

        if ((_gameState & CartridgeData.GameSelectionScreen) == 0)
        {
            return;
        }

        _digitGraphicPointers[2] = CartridgeData.DigitBlank;
        _digitGraphicPointers[3] = CartridgeData.DigitBlank;
        _digitGraphicPointers[4] = CartridgeData.DigitBlank;
    }

    private void SetObjectColors(bool blackAndWhite)
    {
        _hueMask = blackAndWhite ? CartridgeData.ColorHueMaskBw : CartridgeData.ColorHueMaskColor;
        _tmpColorXor = 0;
        if ((_gameState & CartridgeData.GameOver) != 0)
        {
            _hueMask &= CartridgeData.ColorHueMaskAttract;
            _tmpColorXor = _colorCycleMode;
        }

        int index = 0;
        if (_waveNumber != 255)
        {
            int cluster = (_waveNumber & 0x0E) >> 1;
            index = cluster * 5;
        }

        for (var i = 0; i < _objectColorValues.Length; i++)
        {
            _objectColorValues[i] = (byte)((CartridgeData.GameColorTable[index + i] ^ _tmpColorXor) & _hueMask);
        }

        if ((_gameOptions & CartridgeData.WorldExplosion) != 0)
        {
            return;
        }

        byte right = (byte)(_soundEngineValues & CartridgeData.SoundEngineRightChannelMask);
        if (right < CartridgeData.SoundWorldExplosion)
        {
            return;
        }

        byte explosionColor = (byte)(_explosionAudioValues & _hueMask);
        if (right < CartridgeData.SoundCityExplosion)
        {
            _objectColorValues[3] = explosionColor;
        }
        else
        {
            _objectColorValues[0] = explosionColor;
        }
    }

    private void ApplyPostDigitColors()
    {
        _explodingAbmColor &= _hueMask;
        if ((_gameOptions & CartridgeData.WorldExplosion) != 0
            && (_soundEngineValues & CartridgeData.SoundEngineRightChannelMask) == CartridgeData.SoundWorldExplosion)
        {
            _objectColorValues[2] = (byte)(_explosionAudioValues & _hueMask);
        }

        _digitColor = (byte)((_objectColorValues[4] ^ _tmpColorXor) & _hueMask);

        byte missileColor = _objectColorValues[4];
        if ((_currentIbmValues & CartridgeData.EnemyMissileTypeMask) == 0)
        {
            missileColor = 0;
            if ((_frameCount & 8) == 0)
            {
                missileColor = CartridgeData.IbmBlinkColor;
            }
        }

        _enemyMissileColor = (byte)(missileColor & _hueMask);
    }

    private void DrawRaster()
    {
        uint sky = AtariPalette.Argb(SkyColor);
        uint city = AtariPalette.Argb(CityColor);
        uint baseColor = AtariPalette.Argb(MissileBaseColor);
        uint abm = AtariPalette.Argb(_explodingAbmColor);
        uint enemy = AtariPalette.Argb(_enemyMissileColor);
        uint digits = AtariPalette.Argb(_digitColor);
        uint target = AtariPalette.Argb((byte)(_frameCount & 0x0F));
        Rasterizer.Fill(_raster, sky);
        DrawScore(digits);
        DrawMissileField(abm, enemy, AtariPalette.Argb(IbmColor), target);
        DrawCities(city);
        Rasterizer.FillRect(
            _raster,
            0,
            Rasterizer.GroundTop,
            RasterWidth,
            RasterHeight - Rasterizer.GroundTop,
            baseColor);
        DrawMissileBase(baseColor, sky);
    }

    private void DrawScore(uint color)
    {
        for (var i = 0; i < CartridgeData.ScoreDigitCount; i++)
        {
            byte digit = _digitGraphicPointers[i];
            if (digit == CartridgeData.DigitBlank || digit > 9)
            {
                continue;
            }

            ReadOnlySpan<byte> glyph = CartridgeData.NumberFonts.AsSpan(digit * CartridgeData.FontHeight, CartridgeData.FontHeight);
            Rasterizer.DrawBitmap(_raster, Rasterizer.ScoreLeft + (i * 8), Rasterizer.ScoreTop, glyph, color);
        }
    }

    private void DrawMissileField(uint abmColor, uint enemyColor, uint ibmTrailColor, uint targetColor)
    {
        DrawEnemyMissileField(enemyColor, ibmTrailColor);

        var parkedAbm = false;
        for (var slot = 0; slot < CartridgeData.MaxLaunchedAbm; slot++)
        {
            byte attributes = _launchedAbmAttributes[slot];
            if ((attributes & CartridgeData.AbmActive) == 0)
            {
                if (_launchedAbmVertPositions[slot] == CartridgeData.InitAbmVertPosition)
                {
                    parkedAbm = true;
                }

                continue;
            }

            if ((attributes & CartridgeData.AbmExplodingFlag) != 0)
            {
                DrawAbmExplosion(slot, abmColor);
                continue;
            }

            int y = Rasterizer.MissileFieldRasterY(_launchedAbmVertPositions[slot]);
            Rasterizer.Plot(
                _raster,
                _launchedAbmHorizPositions[slot],
                y,
                CartridgeData.AbmDotWidth,
                Rasterizer.MissileFieldRowHeight,
                abmColor);
        }

        if (parkedAbm)
        {
            int siloY = Rasterizer.MissileFieldRasterY(CartridgeData.InitAbmVertPosition);
            Rasterizer.Plot(
                _raster,
                CartridgeData.XMid,
                siloY,
                CartridgeData.AbmDotWidth,
                Rasterizer.MissileFieldRowHeight,
                abmColor);
        }

        int targetY = Rasterizer.MissileFieldRasterY(_targetControlVertIntPos);
        Rasterizer.Plot(_raster, _targetControlHorizIntPos, targetY, 4, Rasterizer.MissileFieldRowHeight, targetColor);
    }

    private void DrawEnemyMissileField(uint headColor, uint trailColor)
    {
        if (_currentIbmNusizValue == CartridgeData.IdleNusiz
            || _currentIbmVertPos >= CartridgeData.MissileKernelHeight)
        {
            return;
        }

        bool cruise = (_currentIbmValues & CartridgeData.EnemyMissileTypeMask) != 0;
        int width = cruise ? 2 : 1;
        byte nusiz = (byte)(_currentIbmNusizValue & 7);
        byte window = CartridgeData.IbmHorizOffsetWindows[nusiz];
        int copies = CartridgeData.MissileCopyCount(nusiz);
        byte headRow = _currentIbmVertPos;
        if (cruise)
        {
            if (headRow > 0)
            {
                DrawIbmCopies(headRow, window, copies, width, headColor);
            }

            return;
        }

        byte bottom = headRow == 0 ? (byte)1 : headRow;
        for (int row = bottom; row <= CartridgeData.IbmSpawnVertPos; row++)
        {
            uint color = row == headRow ? headColor : trailColor;
            DrawIbmCopies((byte)row, window, copies, width, color);
        }
    }

    private void DrawIbmCopies(byte row, byte window, int copies, int width, uint color)
    {
        int y = Rasterizer.MissileFieldRasterY(row);
        byte deltaY = (byte)(CartridgeData.IbmSlopeDivisor - row);
        byte adjustment = DetermineIbmHorizontalAdjustment(deltaY, _currentIbmSlopeFraction);
        for (var i = 0; i < copies; i++)
        {
            byte copyX = ReconstructCopyX(window, (byte)i, adjustment);
            Rasterizer.Plot(_raster, copyX, y, width, Rasterizer.MissileFieldRowHeight, color);
        }
    }

    private void DrawAbmExplosion(int slot, uint color)
    {
        byte animation = _explodingAbmAnimationIndexes[slot];
        if (animation >= CartridgeData.AbmExplosionAnimationFrames.Length)
        {
            return;
        }

        int frame = CartridgeData.AbmExplosionAnimationFrames[animation];
        ReadOnlySpan<byte> sprite = CartridgeData.AbmExplosionSprites.AsSpan(
            frame * CartridgeData.ExplosionSpriteHeight,
            CartridgeData.ExplosionSpriteHeight);
        bool large = animation is >= CartridgeData.LargeExplosionAnimationStart
            and < CartridgeData.LargeExplosionAnimationEnd;
        byte origin = _explodingAbmVertPos[slot];
        int x = _explodingAbmHorizPos[slot];
        int bitWidth = 1;
        if (large)
        {
            origin -= CartridgeData.LargeExplosionVertAdjust;
            x -= CartridgeData.LargeExplosionHorizAdjust;
            bitWidth = CartridgeData.LargeExplosionBitWidth;
        }

        byte heightMask = large
            ? unchecked((byte)~(CartridgeData.LargeExplosionHeight - 1))
            : unchecked((byte)~(CartridgeData.ExplosionSpriteHeight - 1));
        for (byte kernelY = 1; kernelY < CartridgeData.MissileKernelHeight; kernelY++)
        {
            byte diff = (byte)(kernelY - origin);
            if ((diff & heightMask) != 0)
            {
                continue;
            }

            int graphicRow = large ? diff >> 1 : diff;
            byte bits = sprite[graphicRow];
            if (bits == 0)
            {
                continue;
            }

            int y = Rasterizer.MissileFieldRasterY(kernelY);
            for (var col = 0; col < 8; col++)
            {
                if ((bits & (0x80 >> col)) == 0)
                {
                    continue;
                }

                Rasterizer.Plot(_raster, x + (col * bitWidth), y, bitWidth, Rasterizer.MissileFieldRowHeight, color);
            }
        }
    }

    private void DrawCities(uint color)
    {
        for (var i = 0; i < CartridgeData.MaxCities; i++)
        {
            ReadOnlySpan<byte> rows = CartridgeData.CityGraphicRows(_cityGraphicPointers[i * 2]);
            Rasterizer.DrawBitmap(
                _raster,
                CartridgeData.ObjectHorizontalPositionValues[i],
                Rasterizer.CityTop,
                rows,
                color);
        }
    }

    private void DrawMissileBase(uint baseColor, uint skyColor)
    {
        for (var row = 0; row < CartridgeData.CityHeight; row++)
        {
            byte pf2 = CartridgeData.LaunchingMissileBase[CartridgeData.CityHeight - 1 - row];
            Rasterizer.DrawReflectedPlayfield(
                _raster,
                Rasterizer.CityTop + row,
                CartridgeData.CityBandPf0,
                0,
                pf2,
                baseColor);
        }

        int dump = Math.Min(_launchingBaseAbms, (byte)10);
        ReadOnlySpan<byte> missiles = CartridgeData.MissileDumpSprites.AsSpan(
            dump * CartridgeData.MissileDumpHeight,
            CartridgeData.MissileDumpHeight);
        Rasterizer.DrawBitmap(
            _raster,
            Rasterizer.MissileDumpLeft,
            Rasterizer.DumpTop,
            missiles,
            skyColor,
            bitWidth: CartridgeData.MissileDumpBitWidth);
        byte pf0 = CartridgeData.ReservedMissileDumpGraphicValues[_gameState & CartridgeData.ReservedMissileDumpMask];
        Rasterizer.DrawPlayfieldNibble(
            _raster,
            Rasterizer.DumpTop,
            CartridgeData.MissileDumpHeight,
            pf0,
            skyColor,
            reflectRight: false);
    }

    private void IncrementScore(byte ones, byte hundreds)
    {
        byte multiplier = 5;
        if (_waveNumber < 12)
        {
            multiplier = (byte)(_waveNumber >> 1);
        }

        do
        {
            int index = _currentPlayerNumber;
            (byte onesSum, bool carry) = BcdAdc(_playerScore[index], ones, false);
            _playerScore[index] = onesSum;
            (byte hundredsSum, carry) = BcdAdc(_playerScore[index + 2], hundreds, carry);
            _playerScore[index + 2] = hundredsSum;
            (byte tenThousandsSum, _) = BcdAdc(_playerScore[index + 4], 0, carry);
            _playerScore[index + 4] = tenThousandsSum;
            multiplier--;
        } while ((sbyte)multiplier >= 0);
    }

    private void CheckToIncrementWaveNumber()
    {
        if ((_gameVariation & CartridgeData.TwoPlayerGame) == 0)
        {
            if (_player1CityArray != 0)
            {
                CheckToAlternatePlayersForWave();
                return;
            }

            InitiateTheEnd();
            return;
        }

        byte player = _currentPlayerNumber;
        if (PlayerCityArray(player) != 0)
        {
            byte other = (byte)(player ^ 1);
            if (PlayerCityArray(other) == 0)
            {
                IncrementWaveNumber();
                return;
            }

            _currentPlayerNumber = other;
            CheckToAlternatePlayersForWave();
            return;
        }

        byte otherPlayer = (byte)(player ^ 1);
        if (PlayerCityArray(otherPlayer) == 0)
        {
            InitiateTheEnd();
            return;
        }

        _currentPlayerNumber = otherPlayer;
        CheckToAlternatePlayersForWave();
    }

    private void CheckToAlternatePlayersForWave()
    {
        if (_currentPlayerNumber != 0)
        {
            SetCityGraphicPointerLsbValues();
            return;
        }

        IncrementWaveNumber();
    }

    private void IncrementWaveNumber()
    {
        _waveNumber++;
        if (_waveNumber >= 16)
        {
            SetCityGraphicPointerLsbValues();
            return;
        }

        byte delay = (byte)(_ibmFractionalDelay + CartridgeData.IbmVertDelayIncrementChild);
        if ((_gameOptions & CartridgeData.ChildGame) == 0)
        {
            delay += (byte)(CartridgeData.IbmVertDelayIncrement - CartridgeData.IbmVertDelayIncrementChild);
        }

        _ibmFractionalDelay = delay;
        SetCityGraphicPointerLsbValues();
    }

    private void InitiateTheEnd()
    {
        _soundEngineValues = CartridgeData.SoundTheEnd;
        _gameOptions = 0xFF;
        if (_gameSelection == CartridgeData.GameThirteenSelection
            && _playerScore[2] == 0
            && _playerScore[4] == 0)
        {
            _cityGraphicPointers[10] = CartridgeData.ProgrammerInitialsLsb;
            _cityGraphicPointers[11]--;
        }

        InitWaveTransitionTimer();
    }

    private void SetCityArrayValues()
    {
        byte bits = 0;
        for (var x = 0; x < 12; x += 2)
        {
            bits <<= 1;
            if (_cityGraphicPointers[x] == CartridgeData.CitySpriteLsb)
            {
                bits |= 1;
            }
        }

        SetPlayerCityArray(_currentPlayerNumber, bits);
        InitWaveTransitionTimer();
    }

    private void InitWaveTransitionTimer()
    {
        _waveTransitionTimerValue = CartridgeData.AttractWaveTimer;
        _targetControlHorizIntPos = 0;
        _targetControlVertIntPos = 0;
        _leftAudioValues = 0;
    }

    private void SetCityGraphicPointerLsbValues()
    {
        byte bits = PlayerCityArray(_currentPlayerNumber);
        for (var x = 10; x >= 0; x -= 2)
        {
            _cityGraphicPointers[x] = (bits & 1) != 0
                ? CartridgeData.CitySpriteLsb
                : CartridgeData.DestroyedCityLsb;
            bits >>= 1;
        }
    }

    private void CheckToRewardBonusCities()
    {
        while (true)
        {
            int player = _currentPlayerNumber;
            if (_playerScore[player + 4] == _bonusCitiesRewarded[player])
            {
                return;
            }

            if (PlayerCityArray((byte)player) == CartridgeData.IntactCityArray)
            {
                return;
            }

            _soundEngineValues = CartridgeData.SoundBonusCity;
            _leftAudioValues = CartridgeData.BonusCitySoundIndex;
            byte index = (byte)(_randomLo & 7);
            if (index >= CartridgeData.MaxCities)
            {
                index -= 4;
            }

            byte bit = CartridgeData.BonusCityBitPositionValues[index];
            byte array = PlayerCityArray((byte)player);
            while ((bit & array) != 0)
            {
                bool wrap = (bit & 1) != 0;
                bit >>= 1;
                if (wrap)
                {
                    bit = 0b0010_0000;
                }
            }

            SetPlayerCityArray((byte)player, (byte)(array | bit));
            _bonusCitiesRewarded[player] = BcdAdd(_bonusCitiesRewarded[player], 1);
        }
    }

    private void ProcessSounds()
    {
        byte left = (byte)(_soundEngineValues & CartridgeData.SoundEngineLeftChannelMask);
        if (left == CartridgeData.SoundTheEnd)
        {
            PlayTheEndSounds();
            return;
        }

        switch (left)
        {
            case CartridgeData.SoundBeginningWaveAlarm:
                PlayBeginningWaveAlarm();
                break;
            case CartridgeData.SoundAbmExhaustion:
                PlayAbmExhaustionSounds();
                break;
            case CartridgeData.SoundEnemyCruiseMissile:
                PlayEnemyCruiseMissileSounds();
                break;
            case CartridgeData.SoundRemainingAbmTally:
                PlayRemainingAbmTallySounds();
                break;
            case CartridgeData.SoundRemainingCitiesTally:
                PlayRemainingCitiesPointTallySounds();
                break;
            case CartridgeData.SoundBonusCity:
                PlayBonusCitySounds();
                break;
            default:
                MuteLeftAudio();
                break;
        }

        byte right = (byte)(_soundEngineValues & CartridgeData.SoundEngineRightChannelMask);
        if (right == CartridgeData.SoundAbmLaunching)
        {
            PlayAbmLaunchingSound();
        }
        else if (right == CartridgeData.SoundAbmExploding)
        {
            PlayAbmExplodingSound();
        }
        else if (right >= CartridgeData.SoundWorldExplosion)
        {
            PlayWorldOrCityExplosionSound();
        }
        else
        {
            MuteRightAudio();
        }
    }

    private void PlayBeginningWaveAlarm()
    {
        if (_waveTransitionTimerValue >= CartridgeData.WaveTransitionInitTargetControl)
        {
            MuteLeftAudio();
            return;
        }

        byte frequency = _leftAudioValues;
        byte next = (byte)(frequency + 1);
        _leftAudioValues = next == CartridgeData.MaxBeginningWaveAlarmFrequency
            ? CartridgeData.SoundBeginningWaveAlarmFrequency
            : next;
        StoreLeftAudio(
            CartridgeData.SoundBeginningWaveAlarmVolume,
            CartridgeData.SoundBeginningWaveAlarmTone,
            frequency);
    }

    private void PlayAbmExhaustionSounds()
    {
        byte index = _leftAudioValues;
        byte frequency = CartridgeData.AbmExhaustionFrequencyValues[index];
        index++;
        _leftAudioValues = index;
        if (index == 8)
        {
            _soundEngineValues &= CartridgeData.SoundEngineRightChannelMask;
            _leftAudioValues = 0;
            MuteLeftAudio();
            return;
        }

        StoreLeftAudio(
            CartridgeData.SoundAbmExhaustionVolume,
            CartridgeData.SoundAbmExhaustionTone,
            frequency);
    }

    private void PlayEnemyCruiseMissileSounds()
    {
        if ((_frameCount & 0x1F) == 0 && _leftAudioValues < CartridgeData.MaxCruiseMissileVolume)
        {
            _leftAudioValues++;
        }

        StoreLeftAudio(
            _leftAudioValues,
            CartridgeData.SoundCruiseMissileTone,
            (byte)((_frameCount & 3) | 8));
    }

    private void PlayRemainingAbmTallySounds()
    {
        _leftAudioValues--;
        StoreLeftAudio(
            (byte)(_leftAudioValues * 2),
            CartridgeData.SoundPointTallyTone,
            CartridgeData.SoundPointTallyFrequency);
    }

    private void PlayRemainingCitiesPointTallySounds()
    {
        byte step = (byte)(_frameCount & 0x0F);
        if (step >= 3)
        {
            MuteLeftAudio();
            return;
        }

        StoreLeftAudio(
            (byte)((step ^ 7) * 2),
            CartridgeData.SoundPointTallyTone,
            CartridgeData.SoundPointTallyFrequency);
    }

    private void PlayBonusCitySounds()
    {
        if ((_leftAudioValues & 3) == 0)
        {
            _explosionAudioValues = (byte)(_randomLo & 7);
        }

        byte frequency = _explosionAudioValues;
        _leftAudioValues--;
        if (_leftAudioValues == 0)
        {
            _soundEngineValues = CartridgeData.SoundBeginningWaveAlarm;
            _leftAudioValues = CartridgeData.SoundBeginningWaveAlarmFrequency;
            frequency = CartridgeData.SoundBeginningWaveAlarmFrequency;
        }

        StoreLeftAudio(
            CartridgeData.SoundBonusCityVolume,
            CartridgeData.SoundBonusCityTone,
            frequency);
    }

    private void PlayTheEndSounds()
    {
        if ((_frameCount & 0x0F) == 0)
        {
            _leftAudioValues++;
            if (_leftAudioValues == 16)
            {
                _soundEngineValues = CartridgeData.SoundWorldExplosion;
                _explosionAudioValues = CartridgeData.WorldExplosionEnvelope;
            }
        }

        StoreLeftAudio(_leftAudioValues, CartridgeData.SoundTheEndTone, _leftAudioValues);
        StoreRightAudio(
            _leftAudioValues,
            CartridgeData.SoundTheEndTone,
            (byte)(_leftAudioValues ^ 0xFF));
    }

    private void PlayAbmLaunchingSound()
    {
        if ((_frameCount & 3) == 0)
        {
            _explosionAudioValues--;
            if (_explosionAudioValues == 0)
            {
                _soundEngineValues &= CartridgeData.SoundEngineLeftChannelMask;
                MuteRightAudio();
                return;
            }
        }

        StoreRightAudio(
            CartridgeData.SoundAbmLaunchingVolume,
            CartridgeData.SoundAbmLaunchingTone,
            _explosionAudioValues);
    }

    private void PlayAbmExplodingSound()
    {
        byte volume = CartridgeData.ExplodingAbmVolumeValues[_explosionAudioValues];
        if ((_frameCount & 7) == 0)
        {
            _explosionAudioValues++;
            if (_explosionAudioValues == 16)
            {
                _soundEngineValues &= CartridgeData.SoundEngineLeftChannelMask;
                MuteRightAudio();
                return;
            }
        }

        StoreRightAudio(
            volume,
            CartridgeData.SoundAbmExplodingTone,
            CartridgeData.SoundAbmExplodingFrequency);
    }

    private void PlayWorldOrCityExplosionSound()
    {
        _explosionAudioValues--;
        if (_explosionAudioValues == 0)
        {
            _soundEngineValues &= CartridgeData.SoundEngineLeftChannelMask;
            MuteRightAudio();
            if ((_gameOptions & CartridgeData.WorldExplosion) == 0)
            {
                return;
            }

            _gameState = CartridgeData.GameOver | CartridgeData.ResetReleased | 3;
            _gameOptions = 0;
            _waveNumber = 0;
            _colorCycleMode = 0;
            return;
        }

        StoreRightAudio(
            CartridgeData.WorldOrCityExplosionVolumeValues[_explosionAudioValues >> 4],
            CartridgeData.SoundWorldOrCityExplosionTone,
            (byte)((_explosionAudioValues & 0x0F) | 16));
    }

    private void MuteLeftAudio() => StoreLeftAudio(0, 0, 0);

    private void MuteRightAudio() => StoreRightAudio(0, 0, 0);

    private void StoreLeftAudio(byte volume, byte control, byte frequency)
    {
        _audv0 = (byte)(volume & 0x0F);
        _audc0 = (byte)(control & 0x0F);
        _audf0 = (byte)(frequency & 0x1F);
    }

    private void StoreRightAudio(byte volume, byte control, byte frequency)
    {
        _audv1 = (byte)(volume & 0x0F);
        _audc1 = (byte)(control & 0x0F);
        _audf1 = (byte)(frequency & 0x1F);
    }

    private void SwapEnemyMissileSlots()
    {
        byte alternateNusiz = _alternateIbmNusizValue;
        if ((_alternateIbmValues & CartridgeData.EnemyMissileTypeMask) != 0)
        {
            alternateNusiz |= CartridgeData.MsblSize2;
        }

        (_currentIbmNusizValue, _alternateIbmNusizValue) = (alternateNusiz, _currentIbmNusizValue);
        (_currentIbmVertPos, _alternateIbmVertPos) = (_alternateIbmVertPos, _currentIbmVertPos);
        (_currentIbmValues, _alternateIbmValues) = (_alternateIbmValues, _currentIbmValues);
        (_currentIbmSlopeFraction, _alternateIbmSlopeFraction) =
            (_alternateIbmSlopeFraction, _currentIbmSlopeFraction);
        (_currentIbmHorizPos, _alternateIbmHorizPos) = (_alternateIbmHorizPos, _currentIbmHorizPos);
    }

    private void PickIbmTarget()
    {
        bool anyLiving = false;
        for (var x = 10; x >= 0; x -= 2)
        {
            if (_cityGraphicPointers[x] == CartridgeData.CitySpriteLsb)
            {
                anyLiving = true;
                break;
            }
        }

        if (!anyLiving)
        {
            _currentIbmSlopeFraction = (byte)(_randomLo & 7);
            return;
        }

        byte index = (byte)(_randomLo & 7);
        if (index >= CartridgeData.MaxCities)
        {
            _currentIbmSlopeFraction = index;
            return;
        }

        int pointer = index * 2;
        while (true)
        {
            if (_cityGraphicPointers[pointer] == CartridgeData.CitySpriteLsb)
            {
                _currentIbmSlopeFraction = (byte)(pointer / 2);
                return;
            }

            pointer += 2;
            if (pointer == 12)
            {
                pointer = 0;
            }
        }
    }

    private void MoveEnemyMissileVertically()
    {
        int parity = _frameCount & 1;
        int sum = _ibmVerticalDelay[parity] + _ibmFractionalDelay;
        _ibmVerticalDelay[parity] = (byte)sum;
        if (sum < 256)
        {
            return;
        }

        if (_currentIbmVertPos == CartridgeData.MissileKernelHeight)
        {
            return;
        }

        if ((_currentIbmValues & CartridgeData.EnemyMissileTypeMask) != 0
            && (_gameVariation & CartridgeData.SmartCruiseMissile) != 0
            && _cruiseMissileVerticalDelay[parity] != 0)
        {
            _currentIbmVertPos += 2;
            _cruiseMissileVerticalDelay[parity]--;
            return;
        }

        _currentIbmVertPos--;
    }

    private void Overscan()
    {
        if (_currentIbmNusizValue != CartridgeData.IdleNusiz
            || (sbyte)_waveTransitionTimerValue < 0)
        {
            DetermineIbmCollisions();
            return;
        }

        if (TrySpawnNextGroupOfMissiles())
        {
            return;
        }

        if (_alternateIbmVertPos != CartridgeData.MissileKernelHeight)
        {
            return;
        }

        SetCityArrayValues();
    }

    private void DetermineIbmCollisions()
    {
        if (_currentIbmVertPos == 0)
        {
            DetermineIbmCollisionWithPlanetObjects();
            return;
        }

        DetermineIfIbmCollidedWithExplosion();
    }

    private void DetermineIfIbmCollidedWithExplosion()
    {
        byte nusiz = (byte)(_currentIbmNusizValue & 7);
        byte window = CartridgeData.IbmHorizOffsetWindows[nusiz];
        int copyIndex = CartridgeData.MaximumMissileCountValues[nusiz];
        byte deltaY = (byte)(CartridgeData.IbmSlopeDivisor - _currentIbmVertPos);
        byte adjustment = DetermineIbmHorizontalAdjustment(deltaY, _currentIbmSlopeFraction);
        while (true)
        {
            byte copyX = ReconstructCopyX(window, (byte)copyIndex, adjustment);
            if (TryDestroyCopyWithExplosion(copyX, window, (byte)copyIndex))
            {
                return;
            }

            copyIndex--;
            if (copyIndex < 0)
            {
                return;
            }
        }
    }

    private bool TryDestroyCopyWithExplosion(byte copyX, byte window, byte copyIndex)
    {
        int slot = _launchedAbmIndex;
        if ((_launchedAbmAttributes[slot] & CartridgeData.AbmExplodingFlag) == 0)
        {
            return false;
        }

        byte box = ComputeAbmAndIbmCollisionBoxArea(
            _launchedAbmHorizPositions[slot],
            _launchedAbmVertPositions[slot],
            copyX,
            _currentIbmVertPos);
        byte animation = _explodingAbmAnimationIndexes[slot];
        byte area = animation < CartridgeData.ExplosionBoundingBoxArea.Length
            ? CartridgeData.ExplosionBoundingBoxArea[animation]
            : (byte)0;
        bool isCruise = (_currentIbmValues & CartridgeData.EnemyMissileTypeMask) != 0;
        if (isCruise && (_gameVariation & CartridgeData.SmartCruiseMissile) != 0)
        {
            if (area < box)
            {
                return false;
            }

            if (box >= CartridgeData.SmartCruiseEvadeBoxMinimum)
            {
                _cruiseMissileVerticalDelay[_frameCount & 1] = CartridgeData.SmartCruiseVerticalDelay;
                return false;
            }
        }
        else if (area < box)
        {
            return false;
        }

        ScorePointsForDestroyingEnemyMissile();
        return PeelDestroyedCopy(window, copyIndex);
    }

    private void ScorePointsForDestroyingEnemyMissile()
    {
        byte hundreds = 0;
        if ((_currentIbmValues & CartridgeData.EnemyMissileTypeMask) != 0)
        {
            hundreds = CartridgeData.EnemyCruiseMissilePointsHundreds;
        }

        IncrementScore(CartridgeData.IbmPointsOnes, hundreds);
        if (_soundEngineValues >= CartridgeData.SoundWorldExplosion)
        {
            return;
        }

        _soundEngineValues = (byte)((_soundEngineValues & CartridgeData.SoundEngineLeftChannelMask)
            | CartridgeData.SoundAbmExploding);
        _explosionAudioValues = 0;
    }

    private bool PeelDestroyedCopy(byte window, byte copyIndex)
    {
        byte nusiz = CartridgeData.IbmCopyTables[window + CartridgeData.IbmCopyNusizTableOffset + copyIndex];
        _currentIbmNusizValue = nusiz;
        if (nusiz == CartridgeData.IdleNusiz)
        {
            _currentIbmVertPos = CartridgeData.DestroyedIbmVertPos;
            return true;
        }

        _currentIbmHorizPos = (byte)(_currentIbmHorizPos
            + CartridgeData.IbmCopyTables[window + CartridgeData.IbmCopyHorizTableOffset + copyIndex]);
        return false;
    }

    private void DetermineIbmCollisionWithPlanetObjects()
    {
        byte nusiz = (byte)(_currentIbmNusizValue & 7);
        byte window = CartridgeData.IbmHorizOffsetWindows[nusiz];
        int copyIndex = CartridgeData.MaximumMissileCountValues[nusiz];
        byte adjustment = DetermineIbmHorizontalAdjustment(
            CartridgeData.IbmSlopeDivisor,
            _currentIbmSlopeFraction);
        while (copyIndex >= 0)
        {
            byte copyX = ReconstructCopyX(window, (byte)copyIndex, adjustment);
            HitPlanetObjectsAt(copyX);
            copyIndex--;
        }

        _currentIbmNusizValue = CartridgeData.IdleNusiz;
        _currentIbmVertPos = CartridgeData.DestroyedIbmVertPos;
    }

    private byte ReconstructCopyX(byte window, byte copyIndex, byte adjustment)
    {
        byte copyX = (byte)(_currentIbmHorizPos + CartridgeData.IbmCopyTables[window + copyIndex]);
        if (CartridgeData.TravelsRight(_currentIbmValues))
        {
            return (byte)(copyX + adjustment);
        }

        return (byte)(copyX - adjustment);
    }

    private static byte ComputeAbmAndIbmCollisionBoxArea(byte abmX, byte abmY, byte copyX, byte copyY)
    {
        byte deltaX = AbsDiff(abmX, copyX);
        byte deltaY = AbsDiff(abmY, copyY);
        byte min = deltaY;
        byte max = deltaX;
        if (deltaY >= deltaX)
        {
            min = deltaX;
            max = deltaY;
        }

        byte box = (byte)(min >> 2);
        byte div4 = box;
        box = (byte)((box << 1) + div4);
        box >>= 1;
        return (byte)(box + max);
    }

    private static byte AbsDiff(byte left, byte right)
        => left >= right ? (byte)(left - right) : (byte)(right - left);

    private bool TrySpawnNextGroupOfMissiles()
    {
        if ((_currentIbmValues & CartridgeData.EnemyMissileTypeMask) != 0
            && (_alternateIbmValues & CartridgeData.EnemyMissileTypeMask) == 0)
        {
            _soundEngineValues &= CartridgeData.SoundEngineRightChannelMask;
        }

        _currentIbmValues = 0;
        if ((sbyte)_waveTransitionTimerValue < 0)
        {
            _currentIbmVertPos = CartridgeData.MissileKernelHeight;
            return false;
        }

        if (_waveTransitionTimerValue == 0 && _remainingWaveCruiseMissiles == 0)
        {
            _currentIbmVertPos = CartridgeData.MissileKernelHeight;
            return false;
        }

        if (_waveTransitionTimerValue == 0 || ShouldSpawnCruiseMissile())
        {
            SpawnCruiseMissile();
        }

        SpawnEnemyMissiles();
        return true;
    }

    private bool ShouldSpawnCruiseMissile()
    {
        if (_remainingWaveCruiseMissiles == 0)
        {
            return false;
        }

        return (_randomLo & 0x18) == 0;
    }

    private void SpawnCruiseMissile()
    {
        _currentIbmValues = 0xFF;
        _cruiseMissileVerticalDelay[_frameCount & 1] = 0;
        _remainingWaveCruiseMissiles--;
        _leftAudioValues = CartridgeData.InitCruiseMissileVolume;
        _soundEngineValues = (byte)((_soundEngineValues & CartridgeData.SoundEngineRightChannelMask)
            | CartridgeData.SoundEnemyCruiseMissile);
    }

    private void SpawnEnemyMissiles()
    {
        byte targetIndex = _currentIbmSlopeFraction;
        byte targetX = CartridgeData.ObjectHorizontalPositionValues[targetIndex];
        byte nusiz;
        if ((sbyte)_currentIbmValues < 0)
        {
            nusiz = CartridgeData.OneCopyNusiz;
        }
        else if (_waveTransitionTimerValue < 4)
        {
            nusiz = CartridgeData.IbmFinalGroupingNusizValues[_waveTransitionTimerValue];
        }
        else if (targetIndex >= 6)
        {
            nusiz = CartridgeData.OneCopyNusiz;
        }
        else
        {
            nusiz = CartridgeData.InitialIbmNusizValues[(_randomLo >> 3) & 7];
        }

        _currentIbmNusizValue = nusiz;
        byte farthest = CartridgeData.IbmGroupingFarthestOffsetValues[nusiz];
        byte origin = _randomLo;
        if (origin >= CartridgeData.XMax + 1)
        {
            origin >>= 1;
        }

        int farthestEnd = origin + farthest;
        if (farthestEnd >= CartridgeData.XMax + 1)
        {
            farthestEnd >>= 1;
        }

        origin = (byte)(farthestEnd - farthest);
        _currentIbmHorizPos = origin;

        byte direction;
        byte aimedX;
        if (origin >= targetX)
        {
            direction = CartridgeData.HmoveLeft1;
            aimedX = origin;
        }
        else if ((byte)(origin + farthest) < targetX)
        {
            direction = CartridgeData.HmoveRight1;
            aimedX = (byte)(origin + farthest);
        }
        else
        {
            (direction, aimedX) = DirectionWhenTargetInsideSpan(origin, farthest, targetX);
        }

        _currentIbmValues = (byte)((_currentIbmValues & CartridgeData.EnemyMissileTypeMask) | direction);
        _currentIbmVertPos = CartridgeData.IbmSpawnVertPos;
        _currentIbmSlopeFraction = SpawnedIbmSlope(aimedX, targetX);
        if ((_currentIbmValues & CartridgeData.EnemyMissileTypeMask) == 0)
        {
            int remaining = _waveTransitionTimerValue
                - CartridgeData.MaximumMissileCountValues[nusiz]
                - 1;
            _waveTransitionTimerValue = (byte)remaining;
        }
    }

    private static (byte Direction, byte AimedX) DirectionWhenTargetInsideSpan(
        byte origin,
        byte farthest,
        byte targetX)
    {
        if (targetX + farthest < CartridgeData.XMax + 1)
        {
            byte midpoint = (byte)(origin + (farthest >> 1));
            if (midpoint >= targetX)
            {
                return (CartridgeData.HmoveRight1, origin);
            }
        }

        if (targetX < farthest)
        {
            return (CartridgeData.HmoveRight1, origin);
        }

        return (CartridgeData.HmoveLeft1, (byte)(origin + farthest));
    }

    private static byte SpawnedIbmSlope(byte aimedX, byte targetX)
    {
        bool aimedAtOrRight = aimedX >= targetX;
        byte deltaX = aimedAtOrRight ? (byte)(aimedX - targetX) : (byte)(targetX - aimedX);
        var first = RestoringDivide(0, deltaX, CartridgeData.IbmSlopeDivisor, aimedAtOrRight);
        var second = RestoringDivide(first.Remainder, first.Remainder, CartridgeData.IbmSlopeDivisor, first.Carry);
        return second.Quotient;
    }

    private static (byte Quotient, byte Remainder, bool Carry) RestoringDivide(
        byte accumulator,
        byte deltaX,
        byte divisor,
        bool carry)
    {
        for (var i = 7; i >= 0; i--)
        {
            bool deltaCarry = (deltaX & 0x80) != 0;
            deltaX = (byte)((deltaX << 1) | (carry ? 1 : 0));
            bool accumulatorCarry = (accumulator & 0x80) != 0;
            accumulator = (byte)((accumulator << 1) | (deltaCarry ? 1 : 0));
            if (accumulatorCarry)
            {
                accumulator = (byte)(accumulator - divisor);
                carry = true;
            }
            else if (accumulator >= divisor)
            {
                accumulator -= divisor;
                carry = true;
            }
            else
            {
                carry = false;
            }
        }

        bool extraCarry = (deltaX & 0x80) != 0;
        deltaX = (byte)((deltaX << 1) | (carry ? 1 : 0));
        return (deltaX, accumulator, extraCarry);
    }

    private static byte DetermineIbmHorizontalAdjustment(byte deltaY, byte slope)
    {
        byte adjustment = 0;
        byte product = 0;
        for (var i = 0; i < 8; i++)
        {
            bool productCarry = (product & 0x80) != 0;
            product <<= 1;
            adjustment = (byte)((adjustment << 1) | (productCarry ? 1 : 0));
            bool dyCarry = (deltaY & 0x80) != 0;
            deltaY <<= 1;
            if (!dyCarry)
            {
                continue;
            }

            int sum = product + slope;
            product = (byte)sum;
            if (sum >= 256)
            {
                adjustment++;
            }
        }

        return adjustment;
    }

    private byte PlayerCityArray(byte player) => player == 0 ? _player1CityArray : _player2CityArray;

    private void SetPlayerCityArray(byte player, byte value)
    {
        if (player == 0)
        {
            _player1CityArray = value;
        }
        else
        {
            _player2CityArray = value;
        }
    }

    private byte NextRandom()
    {
        bool carry = (_randomLo & 0x80) != 0;
        _randomLo <<= 1;
        _randomHi = (byte)((_randomHi << 1) | (carry ? 1 : 0));
        if ((_randomHi & 0x80) != 0)
        {
            _randomLo++;
        }

        if ((_randomLo & 2) != 0)
        {
            _randomLo ^= 1;
        }

        if (_randomLo == 0 && _randomHi == 0)
        {
            _randomLo++;
        }

        return _randomLo;
    }

    private static byte GameVariationAt(byte index)
        => index < CartridgeData.GameVariationTable.Length
            ? CartridgeData.GameVariationTable[index]
            : (byte)0;

    private static byte BcdAdd(byte value, byte addend)
        => BcdAdc(value, addend, false).Result;

    private static (byte Result, bool Carry) BcdAdc(byte value, byte addend, bool carry)
    {
        int lo = (value & 0x0F) + (addend & 0x0F) + (carry ? 1 : 0);
        int hi = (value >> 4) + (addend >> 4);
        if (lo >= 10)
        {
            lo -= 10;
            hi++;
        }

        bool outCarry = false;
        if (hi >= 10)
        {
            hi -= 10;
            outCarry = true;
        }

        return ((byte)((hi << 4) | lo), outCarry);
    }

    private static byte BcdSubtract(byte value, byte subtrahend)
    {
        int lo = (value & 0x0F) - (subtrahend & 0x0F);
        int hi = (value >> 4) - (subtrahend >> 4);
        if (lo < 0)
        {
            lo += 10;
            hi--;
        }

        if (hi < 0)
        {
            hi += 10;
        }

        return (byte)((hi << 4) | lo);
    }
}
