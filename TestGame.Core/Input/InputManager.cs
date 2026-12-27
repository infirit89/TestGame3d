using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace TestGame.Core.Input;

public class InputManager
{
    public InputManager()
    {
        for (int i = 0; i < Gamepads.Length; i++)
        {
            Gamepads[i] = new GamepadInfo((PlayerIndex)i);
        }
    }
    
    public void Update(GameTime gameTime)
    {
        Keyboard.Update();
        Mouse.Update();

        foreach (var gamepad in Gamepads)
        {
            gamepad.Update(gameTime);
        }
    }
    
    public KeyboardInfo Keyboard { get; private set; } = new();
    public MouseInfo Mouse { get; private set; } = new();
    public GamepadInfo[] Gamepads { get; private set; } = new GamepadInfo[GamePad.MaximumGamePadCount];
}