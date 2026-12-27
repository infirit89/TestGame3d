using Microsoft.Xna.Framework.Input;

namespace TestGame.Core.Input;

public class KeyboardInfo
{
    public bool IsKeyDown(Keys key)
    {
        return _currentKeyboardState.IsKeyDown(key);
    }

    public bool IsKeyUp(Keys key)
    {
        return _currentKeyboardState.IsKeyUp(key);
    }

    public bool IsKeyPressed(Keys key)
    {
        return _currentKeyboardState.IsKeyDown(key) &&  _oldKeyboardState.IsKeyUp(key);
    }

    public bool IsKeyReleased(Keys key)
    {
        return _currentKeyboardState.IsKeyUp(key) && _oldKeyboardState.IsKeyDown(key);
    }
    
    public void Update()
    {
        _oldKeyboardState = _currentKeyboardState;
        _currentKeyboardState = Keyboard.GetState();
    }

    private KeyboardState _currentKeyboardState = Keyboard.GetState();
    private KeyboardState _oldKeyboardState = new();
}