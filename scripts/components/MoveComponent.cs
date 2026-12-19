using Godot;

/// Двигает CharacterBody3D к заданной точке в горизонтальной плоскости.
[GlobalClass]
public partial class MoveComponent : Node
{
    [Export] public float Speed { get; set; } = 3f;
    [Export] public float StopRadius { get; set; } = 1f;
    public float SpeedMultiplier { get; set; } = 1f;
    private CharacterBody3D _body;
    private Node3D _target;
    private Vector3? _destination;

    public override void _Ready() => _body = GetParent<CharacterBody3D>();

    public void SetTarget(Node3D target)
    {
        _target = target;
        _destination = null;
    }

    public void SetDestination(Vector3 destination)
    {
        _target = null;
        _destination = destination;
    }

    public void Stop()
    {
        _target = null;
        _destination = null;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3? destination = GodotObject.IsInstanceValid(_target)
            ? _target.GlobalPosition : _destination;
        Vector3 velocity = Vector3.Zero;
        if (destination.HasValue)
        {
            Vector3 offset = destination.Value - _body.GlobalPosition;
            offset.Y = 0;
            if (offset.Length() > StopRadius)
                velocity = offset.Normalized() * Mathf.Max(0f, Speed * SpeedMultiplier);
        }
        _body.Velocity = velocity;
        _body.MoveAndSlide();
    }
}
