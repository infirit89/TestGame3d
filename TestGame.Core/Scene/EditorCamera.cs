using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using TestGame.Core.Input;
using Vector3 = Microsoft.Xna.Framework.Vector3;

namespace TestGame.Core.Scene;

public class EditorCamera
{
    public EditorCamera(Vector3 position, float aspectRatio)
    {
        _position = position;
        UpdateViewMatrix();
        UpdateProjectMatrix(aspectRatio);
    }

    public void Update(GameTime gameTime)
    {
        Vector3 direction = Vector3.Zero;
        
        if (TestGameGame.Input.Mouse.IsButtonDown(MouseButton.Right))
        {
            _yaw -= (TestGameGame.Input.Mouse.PositionDelta.X * LookSensitivity);
            _pitch -= TestGameGame.Input.Mouse.PositionDelta.Y * LookSensitivity;

            _yaw %= 360f;

            _pitch = MathHelper.Clamp(_pitch, -PitchMax, PitchMax);
            _isDirty = true;
        }
        
        if (TestGameGame.Input.Keyboard.IsKeyDown(Keys.W))
        {
            direction += Forward;
        }
        else if (TestGameGame.Input.Keyboard.IsKeyDown(Keys.S))
        {
            direction -= Forward;
        }
        
        if (TestGameGame.Input.Keyboard.IsKeyDown(Keys.A))
        {
            direction -= Right;
        }
        else if (TestGameGame.Input.Keyboard.IsKeyDown(Keys.D))
        {
            direction += Right;
        }

        if (TestGameGame.Input.Mouse.IsButtonDown(MouseButton.Middle))
        {
            Vector2 positionDelta = new(-TestGameGame.Input.Mouse.PositionDelta.X,
                TestGameGame.Input.Mouse.PositionDelta.Y);
            Position += Right * positionDelta.X * PanSensitivity + Up * positionDelta.Y * PanSensitivity;
        }

        if (TestGameGame.Input.Mouse.ScrollWheelDelta != 0)
        {
            Position += Forward * TestGameGame.Input.Mouse.ScrollWheelDelta * ZoomSensitivity;
        }
        
        if (direction != Vector3.Zero)
        {
            direction = Vector3.Normalize(direction);
            Position += direction * (float)gameTime.ElapsedGameTime.TotalSeconds * Speed;
        }
        
        UpdateViewMatrix();
    }
    
    public void UpdateViewMatrix()
    {
        if (!_isDirty)
            return;
        
        ViewMatrix = Matrix.CreateLookAt(_position, _position + Forward, Up);
        _isDirty = false;
    }

    public void UpdateProjectMatrix(float aspectRatio)
    {
        ProjectionMatrix = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(45),
            aspectRatio, 0.1f, 1000f);
    }
    
    public Matrix ViewMatrix { get; private set; }
    public Matrix ProjectionMatrix { get; private set; }

    public Vector3 Forward => Vector3.Normalize(Vector3.Transform(Vector3.Forward,
        Matrix.CreateFromYawPitchRoll(MathHelper.ToRadians(_yaw), MathHelper.ToRadians(_pitch), 0.0f)));
    public Vector3 Right => Vector3.Normalize(Vector3.Cross(Forward, Vector3.Up));
    public Vector3 Up =>  Vector3.Normalize(Vector3.Cross(Right, Forward));

    private Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            _isDirty = true;
        }
    }

    private bool _isDirty = true;
    private float _yaw = 0.0f;
    private float _pitch = 0.0f;
    private Vector3 _position;
    private const float Speed = 10.0f;
    private const float PanSensitivity = 0.01f;
    private const float ZoomSensitivity = 0.01f;
    private const float LookSensitivity = 0.1f;
    private const float PitchMax = 89.0f;
}