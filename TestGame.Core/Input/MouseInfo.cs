using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace TestGame.Core.Input;

public class MouseInfo
{
    public void Update()
    {
        _oldMouseState = _currentMouseState;
        _currentMouseState = Mouse.GetState();
    }

    public bool IsButtonDown(MouseButton button)
    {
        return button switch
        {
            MouseButton.Left => _currentMouseState.LeftButton == ButtonState.Pressed,
            MouseButton.Right => _currentMouseState.RightButton == ButtonState.Pressed,
            MouseButton.Middle => _currentMouseState.MiddleButton == ButtonState.Pressed,
            MouseButton.XButton1 => _currentMouseState.XButton1 == ButtonState.Pressed,
            MouseButton.XButton2 => _currentMouseState.XButton2 == ButtonState.Pressed,
            _ => false
        };
    }

    private bool IsButtonUp(MouseButton button)
    {
        return button switch
        {
            MouseButton.Left => _currentMouseState.LeftButton == ButtonState.Released,
            MouseButton.Right => _currentMouseState.RightButton == ButtonState.Released,
            MouseButton.Middle => _currentMouseState.MiddleButton == ButtonState.Released,
            MouseButton.XButton1 => _currentMouseState.XButton1 == ButtonState.Released,
            MouseButton.XButton2 => _currentMouseState.XButton2 == ButtonState.Released,
            _ => false
        };
    }

    private bool IsButtonPressed(MouseButton button)
    {
        return button switch
        {
            MouseButton.Left => _currentMouseState.LeftButton == ButtonState.Pressed && _oldMouseState.LeftButton == ButtonState.Released,
            MouseButton.Right => _currentMouseState.RightButton == ButtonState.Pressed && _oldMouseState.RightButton == ButtonState.Released,
            MouseButton.Middle => _currentMouseState.MiddleButton == ButtonState.Pressed && _oldMouseState.MiddleButton == ButtonState.Released,
            MouseButton.XButton1 => _currentMouseState.XButton1 == ButtonState.Pressed && _oldMouseState.XButton1 == ButtonState.Released,
            MouseButton.XButton2 => _currentMouseState.XButton2 == ButtonState.Pressed && _oldMouseState.XButton2 == ButtonState.Released,
            _ => false
        };
    }

    private bool IsButtonReleased(MouseButton button)
    {
        return button switch
        {
            MouseButton.Left => _currentMouseState.LeftButton == ButtonState.Released && _oldMouseState.LeftButton == ButtonState.Pressed,
            MouseButton.Right => _currentMouseState.RightButton == ButtonState.Released && _oldMouseState.RightButton == ButtonState.Pressed,
            MouseButton.Middle => _currentMouseState.MiddleButton == ButtonState.Released && _oldMouseState.MiddleButton == ButtonState.Pressed,
            MouseButton.XButton1 => _currentMouseState.XButton1 == ButtonState.Released && _oldMouseState.XButton1 == ButtonState.Pressed,
            MouseButton.XButton2 => _currentMouseState.XButton2 == ButtonState.Released && _oldMouseState.XButton2 == ButtonState.Pressed,
            _ => false
        };
    }
    
    public Point Position => _currentMouseState.Position;
    public Point PositionDelta => _currentMouseState.Position -  _oldMouseState.Position;
    
    public bool WasMoved => PositionDelta != Point.Zero;
    
    public int ScrollWheelValue => _currentMouseState.ScrollWheelValue;
    public int ScrollWheelDelta => _currentMouseState.ScrollWheelValue - _oldMouseState.ScrollWheelValue;
    
    private MouseState _currentMouseState = Mouse.GetState();
    private MouseState _oldMouseState = new();
}