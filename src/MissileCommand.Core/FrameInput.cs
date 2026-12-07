namespace MissileCommand.Core;

public readonly record struct FrameInput(
    bool Up = false,
    bool Down = false,
    bool Left = false,
    bool Right = false,
    bool Fire = false,
    bool Reset = false,
    bool Select = false,
    bool Player0DifficultyA = false,
    bool Player1DifficultyA = false,
    bool BlackAndWhite = false)
{
    public static FrameInput None { get; } = default;
}
