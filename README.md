# Missile Command

A C# port of *Missile Command* for the Atari 2600. 

![Screenshot description](assets/screenshot-1.png)![Screenshot description](assets/screenshot-2.png)![Screenshot description](assets/screenshot-3.png)

## Play

```text
dotnet run --project src/MissileCommand.Game
```

The game targets .NET 10 and MonoGame DesktopGL. Tests:

```text
dotnet test src/MissileCommand.Core.Tests
```

| Key | 2600 control |
| --- | --- |
| Arrows or WASD | Joystick |
| Space | Button |
| Enter | Reset |
| Tab | Select |
| F8 | Color / B&W |

F8 toggles Color / B&W. Alt+Enter toggles fullscreen. The window can also be resized or maximized.