using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace TestGame.Core.Input;

public class GamepadInfo(PlayerIndex playerIndex)
{
    public void Update(GameTime gameTime)
    {
        _oldGamePadState = _currentGamePadState;
        _currentGamePadState = GamePad.GetState(playerIndex);
        
        if (_vibrationTimeSpan > TimeSpan.Zero)
        {
            _vibrationTimeSpan -= gameTime.ElapsedGameTime;
        }

        if (_vibrationTimeSpan <= TimeSpan.Zero)
        {
            StopVibration();
        }
    }
    
    public bool IsConnected => _currentGamePadState.IsConnected;
    
    public PlayerIndex PlayerIndex => playerIndex;
    
    public void StartVibration(float strength, TimeSpan duration)
    {
        _vibrationTimeSpan = duration;
        GamePad.SetVibration(playerIndex, strength, strength);
    }
    
    public void StopVibration()
    {
        GamePad.SetVibration(playerIndex, 0.0f, 0.0f);
    }
    
    public Vector2 LeftStick => _currentGamePadState.ThumbSticks.Left;
    
    public Vector2 RightStick => _currentGamePadState.ThumbSticks.Right;
    
    public Vector2 LeftStickDelta => _currentGamePadState.ThumbSticks.Left - _oldGamePadState.ThumbSticks.Left;
    public Vector2 RightStickDelta => _currentGamePadState.ThumbSticks.Right - _oldGamePadState.ThumbSticks.Right;
    
    public float LeftTrigger => _currentGamePadState.Triggers.Left;
    public float RightTrigger => _currentGamePadState.Triggers.Right;

    public bool IsButtonDown(Buttons button) => _currentGamePadState.IsButtonDown(button);
    public bool IsButtonUp(Buttons button) => _currentGamePadState.IsButtonUp(button);
    
    public bool IsButtonPressed(Buttons button) => _currentGamePadState.IsButtonDown(button) && _oldGamePadState.IsButtonUp(button);
    public bool IsButtonReleased(Buttons button) => _currentGamePadState.IsButtonUp(button) && _oldGamePadState.IsButtonDown(button);
    
    private GamePadState _currentGamePadState = GamePad.GetState(playerIndex);
    private GamePadState _oldGamePadState = new();
    private TimeSpan _vibrationTimeSpan = TimeSpan.Zero;
}