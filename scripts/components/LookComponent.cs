using Godot;

/// Отвечает за поворот тела и камеры мышью.
public partial class LookComponent : Node
{
    [Export] public float MouseSensitivity { get; set; } = 0.002f;
    [Export] public float MaxPitchDegrees { get; set; } = 70f;
    public bool Enabled { get; set; }
    private Camera3D _camera;
    private Node3D _body;
    public override void _Ready()
    {
        _camera = GetParent<Camera3D>();
        _body = _camera.GetParent<Node3D>();
    }
    public override void _Input(InputEvent @event)
    {
        if (!Enabled || @event is not InputEventMouseMotion motion) return;
        _body.RotateY(-motion.Relative.X * MouseSensitivity);
        Vector3 rotation = _camera.Rotation;
        rotation.X = Mathf.Clamp(rotation.X - motion.Relative.Y * MouseSensitivity,
            -Mathf.DegToRad(MaxPitchDegrees), Mathf.DegToRad(MaxPitchDegrees));
        _camera.Rotation = rotation;
    }
}
