namespace MissileCommand.Core;

internal static class Rasterizer
{
    public const int ScoreTop = 0;
    public const int MissileFieldTop = 8;
    public const int MissileFieldRowHeight = 2;
    public const int PlayfieldPixelWidth = 4;
    public const int MissileFieldDrawnRows = CartridgeData.MissileKernelHeight - 1;
    public const int CityTop = MissileFieldTop + (MissileFieldDrawnRows * MissileFieldRowHeight);
    public const int GroundTop = CityTop + CartridgeData.CityHeight;
    public const int DumpTop = GroundTop + 1;
    public const int ScoreLeft = 56;
    public const int Pf2LeftOrigin = 48;
    public const int MissileDumpLeft = 72;

    public static int MissileFieldRasterY(byte simY)
        => MissileFieldTop + ((CartridgeData.MissileKernelHeight - 1 - simY) * MissileFieldRowHeight);

    public static void Fill(uint[] raster, uint color) => Array.Fill(raster, color);

    public static void FillRect(uint[] raster, int x, int y, int width, int height, uint color)
    {
        for (var row = 0; row < height; row++)
        {
            int py = y + row;
            if ((uint)py >= Simulation.RasterHeight)
            {
                continue;
            }

            int offset = py * Simulation.RasterWidth;
            for (var col = 0; col < width; col++)
            {
                int px = x + col;
                if ((uint)px < Simulation.RasterWidth)
                {
                    raster[offset + px] = color;
                }
            }
        }
    }

    public static void Plot(uint[] raster, int x, int y, int width, int height, uint color)
        => FillRect(raster, x, y, width, height, color);

    public static void DrawBitmap(
        uint[] raster,
        int x,
        int top,
        ReadOnlySpan<byte> rowsBottomFirst,
        uint color,
        int rowHeight = 1,
        int bitWidth = 1)
    {
        for (var i = 0; i < rowsBottomFirst.Length; i++)
        {
            byte bits = rowsBottomFirst[rowsBottomFirst.Length - 1 - i];
            for (var dy = 0; dy < rowHeight; dy++)
            {
                int py = top + (i * rowHeight) + dy;
                if ((uint)py >= Simulation.RasterHeight)
                {
                    continue;
                }

                int offset = py * Simulation.RasterWidth;
                for (var col = 0; col < 8; col++)
                {
                    if ((bits & (0x80 >> col)) == 0)
                    {
                        continue;
                    }

                    int px = x + (col * bitWidth);
                    for (var w = 0; w < bitWidth; w++)
                    {
                        int drawX = px + w;
                        if ((uint)drawX < Simulation.RasterWidth)
                        {
                            raster[offset + drawX] = color;
                        }
                    }
                }
            }
        }
    }

    public static void DrawReflectedPlayfield(uint[] raster, int y, byte pf0, byte pf1, byte pf2, uint color)
    {
        if ((uint)y >= Simulation.RasterHeight)
        {
            return;
        }

        int offset = y * Simulation.RasterWidth;
        DrawPlayfieldBits(raster, offset, 0, pf0, 4, 7, 1, color);
        DrawPlayfieldBits(raster, offset, 16, pf1, 7, 0, -1, color);
        DrawPlayfieldBits(raster, offset, Pf2LeftOrigin, pf2, 0, 7, 1, color);
        DrawPlayfieldBits(raster, offset, 80, pf2, 7, 0, -1, color);
        DrawPlayfieldBits(raster, offset, 112, pf1, 0, 7, 1, color);
        DrawPlayfieldBits(raster, offset, 144, pf0, 7, 4, -1, color);
    }

    public static void DrawPlayfieldNibble(uint[] raster, int y, int height, byte pf0, uint color, bool reflectRight = true)
    {
        for (var row = 0; row < height; row++)
        {
            int py = y + row;
            if ((uint)py >= Simulation.RasterHeight)
            {
                continue;
            }

            int offset = py * Simulation.RasterWidth;
            DrawPlayfieldBits(raster, offset, 0, pf0, 4, 7, 1, color);
            if (reflectRight)
            {
                DrawPlayfieldBits(raster, offset, 144, pf0, 7, 4, -1, color);
            }
        }
    }

    private static void DrawPlayfieldBits(
        uint[] raster,
        int rowOffset,
        int x,
        byte bits,
        int startBit,
        int endBit,
        int step,
        uint color)
    {
        int px = x;
        for (int bit = startBit; step > 0 ? bit <= endBit : bit >= endBit; bit += step)
        {
            if ((bits & (1 << bit)) != 0)
            {
                for (var col = 0; col < PlayfieldPixelWidth; col++)
                {
                    int drawX = px + col;
                    if ((uint)drawX < Simulation.RasterWidth)
                    {
                        raster[rowOffset + drawX] = color;
                    }
                }
            }

            px += PlayfieldPixelWidth;
        }
    }
}
