namespace MissileCommand.Core;

public static class CartridgeData
{
    public const byte MissileKernelHeight = 84;
    public const byte DestroyedIbmVertPos = MissileKernelHeight + 1;
    public const byte MaxGameSelection = 0x34;
    public const byte InitTargetControlPosition = 50;
    public const byte XMinTargetControl = 9;
    public const byte XMaxTargetControl = 151;
    public const byte YMinTargetControl = 10;
    public const byte YMaxTargetControl = MissileKernelHeight - 1;
    public const byte InitIbmVertDelay = 32;
    public const byte InitIbmVertDelayChild = 8;
    public const byte IbmVertDelayIncrement = 13;
    public const byte IbmVertDelayIncrementChild = 8;
    public const byte WaveTransitionNewWave = 176;
    public const byte WaveTransitionAbmTally = 232;
    public const byte WaveTransitionCityTally = 224;
    public const byte InitWaveTransitionTimerAlarm = 168;
    public const byte WaveTransitionInitTargetControl = 160;
    public const byte AttractWaveTimer = 255;
    public const byte InitAbmTallyVolume = 7;
    public const byte InitNumberLaunchAbm = 10;
    public const byte MaxCities = 6;
    public const byte MissileBaseIndex = 6;
    public const byte PlanetObjectCount = 7;
    public const byte CityHeight = 9;
    public const byte MaxLaunchedAbm = 3;
    public const byte MaxWaveNumber = 15;
    public const byte XMid = 79;
    public const byte InitAbmVertPosition = 1;
    public const byte IdleNusiz = 0xFF;
    public const byte UnusedAbmPointsOnes = 0x05;
    public const byte IbmPointsOnes = 0x25;
    public const byte SavedCityPointsHundreds = 0x01;
    public const byte EnemyCruiseMissilePointsOnes = 0x25;
    public const byte EnemyCruiseMissilePointsHundreds = 0x01;
    public const byte SoundTurnOffVolume = 0;
    public const byte SoundBeginningWaveAlarm = 1;
    public const byte SoundAbmExhaustion = 2;
    public const byte SoundEnemyCruiseMissile = 3;
    public const byte SoundRemainingAbmTally = 4;
    public const byte SoundRemainingCitiesTally = 5;
    public const byte SoundBonusCity = 6;
    public const byte SoundTheEnd = 7;
    public const byte SoundAbmLaunching = 16;
    public const byte SoundAbmExploding = 32;
    public const byte SoundWorldExplosion = 48;
    public const byte SoundCityExplosion = 64;
    public const byte SoundEngineLeftChannelMask = 0x0F;
    public const byte SoundEngineRightChannelMask = 0xF0;
    public const byte SoundBeginningWaveAlarmFrequency = 4;
    public const byte MaxBeginningWaveAlarmFrequency = 20;
    public const byte SoundPointTallyFrequency = 24;
    public const byte SoundAbmLaunchingTone = 8;
    public const byte SoundCruiseMissileTone = 5;
    public const byte SoundPointTallyTone = 8;
    public const byte SoundBonusCityTone = 12;
    public const byte SoundBeginningWaveAlarmTone = 12;
    public const byte SoundAbmExhaustionTone = 5;
    public const byte SoundTheEndTone = 8;
    public const byte SoundWorldOrCityExplosionTone = 8;
    public const byte SoundAbmExplodingTone = 8;
    public const byte SoundAbmLaunchingVolume = 6;
    public const byte SoundAbmExhaustionVolume = 8;
    public const byte SoundBonusCityVolume = 8;
    public const byte SoundBeginningWaveAlarmVolume = 8;
    public const byte InitCruiseMissileVolume = 2;
    public const byte MaxCruiseMissileVolume = 14;
    public const byte SoundAbmExplodingFrequency = 0x1F;
    public const byte IntactCityArray = 0x3F;
    public const byte CitySpriteLsb = 0x5A;
    public const byte CitySpriteMsb = 0xF0;
    public const byte DestroyedCityLsb = 0xA5;
    public const byte CityExplosion0Lsb = (byte)(DestroyedCityLsb - (5 * CityHeight));
    public const byte CityExplosion2Lsb = (byte)(DestroyedCityLsb - (3 * CityHeight));
    public const byte ProgrammerInitialsLsb = 0xC3;
    public const byte CityExplosionEnvelope = 80;
    public const byte AbmReserveMoveDelay = 32;
    public const byte ReservedMissileDumpMask = 0x03;
    public const byte BonusCitySoundIndex = 160;
    public const byte WorldExplosionEnvelope = 80;
    public const byte GameThirteenSelection = 0x13;

    public const byte GameOver = 0x80;
    public const byte ResetReleased = 0x40;
    public const byte GameSelectionScreen = 0x04;
    public const byte TwoPlayerGame = 0x80;
    public const byte SmartCruiseMissile = 0x40;
    public const byte StartingWaveMask = 0x0E;
    public const byte FastTargetControl = 0x01;
    public const byte ChildGame = 0x40;
    public const byte WorldExplosion = 0x80;
    public const byte AbmActive = 0x80;
    public const byte AbmDistanceMask = 0x40;
    public const byte AbmVertDistanceGreater = 0x40;
    public const byte AbmExplodingFlag = 0x20;
    public const byte ActionButtonDebounceMask = 0x08;
    public const byte AbmExpertMovementValue = 1;
    public const byte AbmAmateurMovementValue = 2;
    public const byte AbmLaunchingSoundIndex = 10;
    public const byte AbmExplosionAnimationLength = 16;
    public const byte AbmExplosionPositionOffset = 4;
    public const byte SmartCruiseEvadeBoxMinimum = 3;
    public const byte SmartCruiseVerticalDelay = 2;
    public const byte IbmCopyNusizTableOffset = 13;
    public const byte IbmCopyHorizTableOffset = 26;
    public const byte EnemyMissileTypeMask = 0x02;
    public const byte EnemyMissileTypeCruise = 0x02;
    public const byte HmoveLeft1 = 0x10;
    public const byte HmoveRight1 = 0xF0;
    public const byte MsblSize2 = 0x10;
    public const byte OneCopyNusiz = 0;
    public const byte XMax = 159;
    public const byte IbmSpawnVertPos = MissileKernelHeight - 1;
    public const byte IbmSlopeDivisor = MissileKernelHeight - 1;

    public const byte SelectRepeatMask = 31;
    public const byte SelectAndResetRepeatMask = 7;

    public const byte ColorHueMaskColor = 0xFF;
    public const byte ColorHueMaskBw = 0x0F;
    public const byte ColorHueMaskAttract = 0xF7;
    public const byte DigitBlank = 0xFF;
    public const byte FontHeight = 7;
    public const byte ExplosionSpriteHeight = 8;
    public const byte LargeExplosionHeight = 16;
    public const byte LargeExplosionVertAdjust = 4;
    public const byte LargeExplosionBitWidth = 2;
    public const byte LargeExplosionHorizAdjust = 5;
    public const byte LargeExplosionAnimationStart = 4;
    public const byte LargeExplosionAnimationEnd = 12;
    public const byte MissileDumpHeight = 4;
    public const byte MissileDumpBitWidth = 2;
    public const byte CityBandPf0 = 0x30;
    public const byte AbmDotWidth = 2;
    public const byte ScoreDigitCount = 6;
    public const byte IbmBlinkColor = 0x0F;
    public const byte ActiveLargeExplosion = 0x80;

    public const byte ColdStartGameState = GameOver | GameSelectionScreen | 3;

    // Index 23 is TargetControlFractionalDelayValues[0] (game 17 / 34).
    public static readonly byte[] GameVariationTable =
    [
        0x00,
        0x00, 0x01, 0x40, 0x41,
        0x06, 0x07, 0x46, 0x47,
        0x0A,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
        0x0B, 0x4A, 0x4B, 0x0E, 0x0F, 0x4E, 0x4F,
        0x00,
    ];

    public static readonly byte[] MaximumWaveIbmValues =
    [
        12, 15, 18, 12, 16, 14, 17, 10,
        13, 16, 19, 12, 14, 16, 18, 20,
    ];

    public static readonly byte[] MaximumWaveCruiseMissileValues =
    [
        0, 0, 0, 0, 0, 1, 1, 2, 3, 4, 4, 5, 5, 6, 6, 7,
    ];

    // Word offsets into cityGraphicPointers: cities 3, 4, 2, 0, 1, 5.
    public static readonly byte[] CityBonusTallyOrder = [6, 8, 4, 0, 2, 10];

    public static readonly byte[] BonusCityBitPositionValues =
    [
        0b0010_0000,
        0b0001_0000,
        0b0000_1000,
        0b0000_0100,
        0b0000_0010,
        0b0000_0001,
    ];

    public static readonly byte[] ObjectHorizontalPositionValues =
    [
        24, 40, 56, 106, 122, 138, 80, 80,
    ];

    // Slow (0, 1), fast (128, 1), child (128, 0).
    public static readonly byte[] TargetControlFractionalDelayValues =
    [
        0, 1, 128, 1, 128, 0,
    ];

    public static readonly byte[] MaximumMissileCountValues =
    [
        0, 1, 1, 2, 1, 0, 2, 1,
    ];

    // Animation 15 reads MaximumMissileCountValues[0].
    public static readonly byte[] ExplosionBoundingBoxArea =
    [
        1, 2, 3, 4, 2, 4, 6, 8, 6, 4, 2, 4, 3, 2, 1, 0,
    ];

    // Windows into IbmCopyTables by NUSIZ & 7. Index 7 is the byte after
    // IBMHorizOffsetIndexValues (IBMGroupingFarthestOffsetValues[0]).
    public static readonly byte[] IbmHorizOffsetWindows =
    [
        0, 1, 6, 3, 11, 0, 8, 0,
    ];

    // Offset bytes, NUSIZ at +13, origin deltas at +26.
    public static readonly byte[] IbmCopyTables =
    [
        0, 0, 16, 0, 16, 32, 0, 32, 0, 32, 64, 0, 64, 0xFF,
        0, 0, 1, 2, 1, 0, 0, 2, 4, 2, 0, 0, 0,
        16, 0, 16, 0, 0, 32, 0, 32, 0, 0, 64, 0,
    ];

    public static readonly byte[] IbmGroupingFarthestOffsetValues =
    [
        0, 16, 32, 32, 64, 0, 64, 0,
    ];

    public static readonly byte[] AbmExhaustionFrequencyValues =
    [
        12, 10, 8, 6, 4, 2, 0, 0,
    ];

    public static readonly byte[] ExplodingAbmVolumeValues =
    [
        15, 12, 10, 8, 10, 8, 8, 6, 4, 4, 8, 8, 6, 4, 2, 19,
    ];

    public static readonly byte[] WorldOrCityExplosionVolumeValues =
    [
        2, 4, 6, 8, 14,
    ];

    public static readonly byte[] InitialIbmNusizValues =
    [
        0, 1, 2, 3, 4, 0, 6, 4,
    ];

    // Index 3 is the shared CityBonusTallyOrder[0] byte (THREE_MED_COPIES).
    public static readonly byte[] IbmFinalGroupingNusizValues =
    [
        0, 0, 2, 6,
    ];

    public static byte MissileCopyCount(byte nusiz)
        => (byte)(MaximumMissileCountValues[nusiz & 7] + 1);

    public static bool TravelsRight(byte ibmValues)
        => ibmValues >= HmoveRight1;

    public static readonly byte[] GameColorTable =
    [
        0x84, 0x48, 0x00, 0x24, 0x47,
        0x84, 0xCE, 0x00, 0xD8, 0x0E,
        0xDA, 0x48, 0x00, 0x84, 0x88,
        0x8A, 0x1A, 0x00, 0x44, 0x24,
        0x28, 0x4C, 0x84, 0xDA, 0xDA,
        0x88, 0x0E, 0xC4, 0x00, 0x0E,
        0x1A, 0x0E, 0x74, 0xC8, 0xCA,
        0x44, 0x00, 0x1A, 0xC8, 0x44,
    ];

    public static readonly byte[] NumberFonts =
    [
        0x7C, 0xC6, 0xE6, 0xD6, 0xCE, 0xC6, 0x7C,
        0xFC, 0x30, 0x30, 0x30, 0x30, 0x70, 0x30,
        0xFE, 0xE0, 0x78, 0x3C, 0x0E, 0xC6, 0x7C,
        0x7C, 0xC6, 0x06, 0x3C, 0x18, 0x0C, 0x7E,
        0x0C, 0x0C, 0xFE, 0xCC, 0x6C, 0x3C, 0x1C,
        0x7C, 0xC6, 0x06, 0x06, 0xFC, 0xC0, 0xFC,
        0x7C, 0xC6, 0xC6, 0xFC, 0xC0, 0x60, 0x3C,
        0x30, 0x30, 0x30, 0x18, 0x0C, 0xC6, 0xFE,
        0x7C, 0xC6, 0xC6, 0x7C, 0xC6, 0xC6, 0x7C,
        0x78, 0x0C, 0x06, 0x7E, 0xC6, 0xC6, 0x7C,
    ];

    public static readonly byte[] CitySprite =
    [
        0xFF, 0xFF, 0xFF, 0x7E, 0x7E, 0x76, 0x36, 0x26, 0x22,
    ];

    public static readonly byte[] CityExplosionSprites =
    [
        0xFF, 0xFF, 0xFF, 0x7E, 0x7E, 0x76, 0x36, 0x26, 0x22,
        0xFF, 0xFF, 0xFF, 0x7E, 0xFF, 0xFF, 0x7E, 0x7E, 0x00,
        0xFF, 0xFF, 0x3C, 0x3C, 0xFF, 0xFF, 0x7E, 0x00, 0x00,
        0xFF, 0x18, 0x18, 0x18, 0xDB, 0xFF, 0xFF, 0x7E, 0x00,
        0xFF, 0x18, 0x18, 0x18, 0x18, 0x00, 0x81, 0xC3, 0x7E,
        0xFF, 0x6D, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
    ];

    public static readonly byte[] ProgrammerInitials =
    [
        0x98, 0xA8, 0xC8, 0xAE, 0x98, 0x98, 0xEF, 0x00, 0x00,
    ];

    public static readonly byte[] LaunchingMissileBase =
    [
        0xE0, 0xE0, 0xE0, 0xC0, 0xC0, 0xC0, 0x80, 0x80, 0x80,
    ];

    public static readonly byte[] AbmExplosionSprites =
    [
        0x00, 0x00, 0x00, 0x18, 0x18, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x18, 0x3C, 0x3C, 0x18, 0x00, 0x00,
        0x00, 0x18, 0x3C, 0x7E, 0x7E, 0x3C, 0x18, 0x00,
        0x18, 0x3C, 0x7E, 0xFF, 0xFF, 0x7E, 0x3C, 0x18,
    ];

    public static readonly byte[] AbmExplosionAnimationFrames =
    [
        0, 1, 2, 3, 0, 1, 2, 3, 3, 2, 1, 0, 3, 2, 1, 0,
    ];

    public static readonly byte[] MissileDumpSprites =
    [
        0x00, 0x00, 0x00, 0x00,
        0x00, 0x00, 0x00, 0x10,
        0x00, 0x00, 0x20, 0x10,
        0x00, 0x00, 0x28, 0x10,
        0x00, 0x40, 0x28, 0x10,
        0x00, 0x50, 0x28, 0x10,
        0x00, 0x54, 0x28, 0x10,
        0x80, 0x54, 0x28, 0x10,
        0xA0, 0x54, 0x28, 0x10,
        0xA8, 0x54, 0x28, 0x10,
        0xAA, 0x54, 0x28, 0x10,
    ];

    public static readonly byte[] ReservedMissileDumpGraphicValues =
    [
        0xA0, 0x80, 0x00, 0x00,
    ];

    public static ReadOnlySpan<byte> CityGraphicRows(byte lsb)
    {
        if (lsb == CitySpriteLsb)
        {
            return CitySprite;
        }

        if (lsb == ProgrammerInitialsLsb)
        {
            return ProgrammerInitials;
        }

        int frame = (lsb - CityExplosion0Lsb) / CityHeight;
        if ((uint)frame >= 6)
        {
            return CityExplosionSprites.AsSpan(5 * CityHeight, CityHeight);
        }

        return CityExplosionSprites.AsSpan(frame * CityHeight, CityHeight);
    }
}
