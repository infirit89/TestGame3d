using System.Diagnostics;
using Microsoft.Xna.Framework;

namespace TestGame.Core.Scene;

public struct Transform
{
    public Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            IsDirty = true;
        }
    }

    public Vector3 Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            IsDirty = true;
        }
    }

    public Vector3 Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            IsDirty = true;
        }
    }

    public bool IsDirty { get; private set; } = true;
    public Matrix TransformMatrix { get; private set; }
    
    private Vector3 _position = Vector3.Zero;
    private Vector3 _rotation = Vector3.Zero;
    private Vector3 _scale =  Vector3.One;

    public Transform()
    {
        UpdateTransformMatrix();
    }

    public void UpdateTransformMatrix()
    {
        Debug.WriteLineIf(IsDirty, "UpdateTransformMatrix");
        if (!IsDirty)
        {
            return;
        }

        TransformMatrix = Matrix.CreateTranslation(_position) *
                          Matrix.CreateFromQuaternion(Quaternion.CreateFromYawPitchRoll(
                              MathHelper.ToRadians(_rotation.Y), MathHelper.ToRadians(_rotation.X),
                              MathHelper.ToRadians(_rotation.Z))) * Matrix.CreateScale(_scale);
        IsDirty = false;
    }
}