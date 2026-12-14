using Godot;

/// Отвечает за WASD и гравитацию, сохраняя падение во время чтения.
public partial class MovementComponent : Node
{
    [Export] public float Speed { get; set; } = 4f;
    public bool Enabled { get; set; }
    private CharacterBody3D _body;
    private float _gravity;
    public override void _Ready()
    {
        _body = GetParent<CharacterBody3D>();
        _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    }
    public override void _PhysicsProcess(double delta)
    {
        Vector2 input = Enabled ? Input.GetVector("left", "right", "forward", "backward") : Vector2.Zero;
        Vector3 direction = _body.Transform.Basis * new Vector3(input.X, 0, input.Y);
        Vector3 velocity = _body.Velocity;
        velocity.X = direction.X * Speed;
        velocity.Z = direction.Z * Speed;
        velocity.Y -= _gravity * (float)delta;
        _body.Velocity = velocity;
        _body.MoveAndSlide();
    }
}
