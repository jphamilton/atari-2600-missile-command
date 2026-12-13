namespace MissileCommand.Core;

public readonly record struct PointerTarget(byte Horiz, byte Vert)
{
    public static PointerTarget FromRaster(int rasterX, int rasterY)
    {
        int row = (rasterY - Rasterizer.MissileFieldTop) / Rasterizer.MissileFieldRowHeight;
        int vert = CartridgeData.MissileKernelHeight - 1 - row;
        return new PointerTarget(ClampHoriz(rasterX), ClampVert(vert));
    }

    internal static byte ClampHoriz(int horiz)
    {
        if (horiz > CartridgeData.XMaxTargetControl)
        {
            return CartridgeData.XMaxTargetControl;
        }

        if (horiz < CartridgeData.XMinTargetControl)
        {
            return CartridgeData.XMinTargetControl;
        }

        return (byte)horiz;
    }

    internal static byte ClampVert(int vert)
    {
        if (vert < CartridgeData.YMinTargetControl)
        {
            return CartridgeData.YMinTargetControl;
        }

        if (vert > CartridgeData.YMaxTargetControl)
        {
            return CartridgeData.YMaxTargetControl;
        }

        return (byte)vert;
    }
}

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
    bool BlackAndWhite = false,
    PointerTarget? Pointer = null)
{
    public static FrameInput None { get; } = default;
}
