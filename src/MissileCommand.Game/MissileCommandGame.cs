using Atari2600;
using MissileCommand.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MissileCommand.Game;

public sealed class MissileCommandGame : Microsoft.Xna.Framework.Game
{
    private const int SampleRate = 44100;
    private const int SamplesPerBuffer = SampleRate / 60;

    private readonly GraphicsDeviceManager _graphics;
    private readonly Simulation _simulation = new();
    private readonly TiaAudio _tiaAudio = new();
    private readonly Color[] _rasterColors = new Color[Simulation.RasterWidth * Simulation.RasterHeight];
    private readonly short[] _pcm = new short[SamplesPerBuffer];
    private readonly byte[] _pcmBytes = new byte[SamplesPerBuffer * sizeof(short)];
    private SpriteBatch _spriteBatch = null!;
    private Texture2D _rasterTexture = null!;
    private DynamicSoundEffectInstance? _sound;
    private KeyboardState _previousKeyboard;
    private MouseState _previousMouse;
    private bool _mouseSampled;
    private bool _blackAndWhite;
    private bool _leftDifficultyA;
    private bool _rightDifficultyA;
    private bool _enterUsedWithAlt;
    private Rectangle _destination;

    public MissileCommandGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 640,
            PreferredBackBufferHeight = 480,
            SynchronizeWithVerticalRetrace = true
        };
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1.0 / 60.0);
        IsMouseVisible = false;
        Window.Title = "Missile Command";
        Window.AllowUserResizing = true;
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _rasterTexture = new Texture2D(GraphicsDevice, Simulation.RasterWidth, Simulation.RasterHeight);
        CopyRaster();
        try
        {
            _sound = new DynamicSoundEffectInstance(SampleRate, AudioChannels.Mono);
            _sound.Play();
        }
        catch (NoAudioHardwareException)
        {
            _sound = null;
        }
    }

    protected override void UnloadContent()
    {
        if (_sound is not null)
        {
            _sound.Stop();
            _sound.Dispose();
            _sound = null;
        }

        _rasterTexture.Dispose();
        _spriteBatch.Dispose();
    }

    protected override void Update(GameTime gameTime)
    {
        var keyboard = Keyboard.GetState();
        _destination = DestinationRectangle(Window.ClientBounds.Width, Window.ClientBounds.Height);

        bool altDown = keyboard.IsKeyDown(Keys.LeftAlt) || keyboard.IsKeyDown(Keys.RightAlt);
        bool enterDown = keyboard.IsKeyDown(Keys.Enter);
        if (altDown && enterDown && !_previousKeyboard.IsKeyDown(Keys.Enter))
        {
            _graphics.ToggleFullScreen();
        }

        // Alt may be released first. Enter is not Reset again until it has been released.
        _enterUsedWithAlt = enterDown && (altDown || _enterUsedWithAlt);

        if (keyboard.IsKeyDown(Keys.F6) && !_previousKeyboard.IsKeyDown(Keys.F6))
        {
            _leftDifficultyA = !_leftDifficultyA;
        }

        if (keyboard.IsKeyDown(Keys.F7) && !_previousKeyboard.IsKeyDown(Keys.F7))
        {
            _rightDifficultyA = !_rightDifficultyA;
        }

        if (keyboard.IsKeyDown(Keys.F8) && !_previousKeyboard.IsKeyDown(Keys.F8))
        {
            _blackAndWhite = !_blackAndWhite;
        }

        var mouse = Mouse.GetState();
        PointerTarget? pointer = null;
        bool keyboardAim = true;
        if (_mouseSampled
            && IsActive
            && (mouse.X != _previousMouse.X || mouse.Y != _previousMouse.Y)
            && TryMapClientToRaster(mouse.X, mouse.Y, _destination, out int rasterX, out int rasterY))
        {
            pointer = PointerTarget.FromRaster(rasterX, rasterY);
            keyboardAim = false;
        }

        var input = new FrameInput(
            Up: keyboardAim && (keyboard.IsKeyDown(Keys.Up) || keyboard.IsKeyDown(Keys.W)),
            Down: keyboardAim && (keyboard.IsKeyDown(Keys.Down) || keyboard.IsKeyDown(Keys.S)),
            Left: keyboardAim && (keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A)),
            Right: keyboardAim && (keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D)),
            Fire: keyboard.IsKeyDown(Keys.Space)
                || (IsActive && (mouse.LeftButton == ButtonState.Pressed
                    || mouse.RightButton == ButtonState.Pressed)),
            Reset: enterDown && !_enterUsedWithAlt,
            Select: keyboard.IsKeyDown(Keys.Tab),
            Player0DifficultyA: _leftDifficultyA,
            Player1DifficultyA: _rightDifficultyA,
            BlackAndWhite: _blackAndWhite,
            Pointer: pointer);

        _simulation.Tick(in input);
        CopyRaster();
        SubmitAudio();
        _previousKeyboard = keyboard;
        _previousMouse = mouse;
        _mouseSampled = true;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _destination = DestinationRectangle(Window.ClientBounds.Width, Window.ClientBounds.Height);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_rasterTexture, _destination, Color.White);
        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void SubmitAudio()
    {
        if (_sound is null)
        {
            return;
        }

        _tiaAudio.SetChannel0(_simulation.Audc0, _simulation.Audf0, _simulation.Audv0);
        _tiaAudio.SetChannel1(_simulation.Audc1, _simulation.Audf1, _simulation.Audv1);
        _tiaAudio.Fill(_pcm, SampleRate);
        if (_sound.PendingBufferCount >= 3)
        {
            return;
        }

        Buffer.BlockCopy(_pcm, 0, _pcmBytes, 0, _pcmBytes.Length);
        _sound.SubmitBuffer(_pcmBytes);
    }

    private void CopyRaster()
    {
        var raster = _simulation.RasterArgb;
        for (var i = 0; i < raster.Length; i++)
        {
            var argb = raster[i];
            _rasterColors[i] = new Color(
                (byte)(argb >> 16),
                (byte)(argb >> 8),
                (byte)argb,
                (byte)(argb >> 24));
        }

        _rasterTexture.SetData(_rasterColors);
    }

    internal static Rectangle DestinationRectangle(int clientWidth, int clientHeight)
    {
        if (clientWidth <= 0 || clientHeight <= 0)
        {
            return Rectangle.Empty;
        }

        var renderWidth = Math.Min(clientWidth, clientHeight * 4.0 / 3.0);
        var renderHeight = renderWidth * 3.0 / 4.0;
        var offsetX = (clientWidth - renderWidth) / 2.0;
        var offsetY = (clientHeight - renderHeight) / 2.0;
        return new Rectangle(
            (int)Math.Round(offsetX),
            (int)Math.Round(offsetY),
            Math.Max(1, (int)Math.Round(renderWidth)),
            Math.Max(1, (int)Math.Round(renderHeight)));
    }

    internal static bool TryMapClientToRaster(
        int clientX,
        int clientY,
        Rectangle dest,
        out int rasterX,
        out int rasterY)
    {
        rasterX = 0;
        rasterY = 0;
        if (dest.Width <= 0 || dest.Height <= 0)
        {
            return false;
        }

        int cx = Math.Clamp(clientX, dest.Left, dest.Right - 1);
        int cy = Math.Clamp(clientY, dest.Top, dest.Bottom - 1);
        rasterX = Math.Clamp(
            (cx - dest.X) * Simulation.RasterWidth / dest.Width,
            0,
            Simulation.RasterWidth - 1);
        rasterY = Math.Clamp(
            (cy - dest.Y) * Simulation.RasterHeight / dest.Height,
            0,
            Simulation.RasterHeight - 1);
        return true;
    }
}
