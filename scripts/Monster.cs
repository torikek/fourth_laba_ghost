using Godot;
/// Выбирает видимую цель и завершает игру при столкновении с игроком.
public partial class Monster : CharacterBody3D, IDamageable
{
    [Export] public float ContactRadius { get; set; } = 0.6f;
    [Export] public Vector3 ContactOffset { get; set; } = new(-0.33f, 0.4f, -0.53f);
    [Export] public float ChaseStopRadius { get; set; } = 0.1f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float SlowedSpeedMultiplier { get; set; } = 0.5f;
    [Export(PropertyHint.Range, "0,60,0.1,or_greater")] public float SlowDuration { get; set; } = 3f;
    private MoveComponent _move;
    private VisibilityComponent _visibility;
    private Area3D _contactArea;
    private GameSession _session;
    private Node3D _model;
    private AudioStreamPlayer3D _hurtSound;
    private float _slowTimeRemaining;

    public override void _Ready()
    {
        _move = GetNode<MoveComponent>("MoveComponent");
        _visibility = GetNode<VisibilityComponent>("VisibilityComponent");
        _model = GetNode<Node3D>("labubu");
        _hurtSound = new AudioStreamPlayer3D
        {
            Stream = GD.Load<AudioStream>("res://resources/audio/groan.wav"),
            MaxDistance = 15f,
            VolumeDb = -5f
        };
        AddChild(_hurtSound);
        SetAlwaysVisible();
        _move.StopRadius = ChaseStopRadius;
        _contactArea = new Area3D { Name = "ContactArea", CollisionLayer = 0, CollisionMask = 1 };
        _contactArea.AddChild(new CollisionShape3D
        {
            Position = ContactOffset,
            Shape = new SphereShape3D { Radius = ContactRadius }
        });
        AddChild(_contactArea);
        _session = GetNode<GameSession>("/root/GameSession");
        _contactArea.BodyEntered += OnContactBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_slowTimeRemaining > 0f)
        {
            _slowTimeRemaining = Mathf.Max(0f, _slowTimeRemaining - (float)delta);
            if (_slowTimeRemaining == 0f) _move.SpeedMultiplier = 1f;
        }
        // Игрок важнее предметов; при потере всех целей монстр останавливается.
        Node3D target = _visibility.VisiblePlayer ?? _visibility.VisibleDamageable;
        if (GodotObject.IsInstanceValid(_visibility.VisiblePlayer))
        {
            Vector3 direction = _visibility.VisiblePlayer.GlobalPosition - _model.GlobalPosition;
            direction.Y = 0;
            if (direction.LengthSquared() > 0.0001f)
            {
                _model.LookAt(_model.GlobalPosition + direction, Vector3.Up);
                // Передняя сторона импортированной модели направлена вдоль +Z.
                _model.RotateY(Mathf.Pi);
            }
        }
        if (GodotObject.IsInstanceValid(target)) _move.SetTarget(target);
        else _move.Stop();
    }

    /// Повторное попадание обновляет длительность замедления.
    public void ReceiveDamage(float damage)
    {
        if (_hurtSound.Stream != null) _hurtSound.Play();
        _slowTimeRemaining = Mathf.Max(0f, SlowDuration);
        _move.SpeedMultiplier = _slowTimeRemaining > 0f
            ? Mathf.Clamp(SlowedSpeedMultiplier, 0f, 1f) : 1f;
    }

    // Призрак не уничтожается даже при прямом вызове Die.
    public void Die() { }

    // IInteractable входит в контракт IDamageable; действие по E не предусмотрено.
    public void Interact() { }

    /// Включает отображение модели поверх стен.
    public void SetAlwaysVisible() => SetDepthTestDisabled(_model, true);

    /// Возвращает обычное перекрытие модели стенами.
    public void SetHidden() => SetDepthTestDisabled(_model, false);

    private static void SetDepthTestDisabled(Node node, bool disabled)
    {
        if (node is MeshInstance3D mesh && mesh.Mesh != null)
        {
            if (mesh.MaterialOverride is BaseMaterial3D overrideMaterial)
            {
                var copy = (BaseMaterial3D)overrideMaterial.Duplicate();
                copy.NoDepthTest = disabled;
                mesh.MaterialOverride = copy;
            }
            else
            {
                for (int i = 0; i < mesh.Mesh.GetSurfaceCount(); i++)
                {
                    if (mesh.GetActiveMaterial(i) is BaseMaterial3D material)
                    {
                        var copy = (BaseMaterial3D)material.Duplicate();
                        copy.NoDepthTest = disabled;
                        mesh.SetSurfaceOverrideMaterial(i, copy);
                    }
                    else
                    {
                        GD.PushWarning($"Не удалось настроить материал поверхности {i} узла {mesh.Name}.");
                    }
                }
            }
        }

        foreach (Node child in node.GetChildren())
            SetDepthTestDisabled(child, disabled);
    }

    private void OnContactBodyEntered(Node3D body)
    {
        if (body is Player && _session.IsPlaying)
            _session.Lose();
    }

    public override void _ExitTree()
    {
        if (GodotObject.IsInstanceValid(_contactArea))
            _contactArea.BodyEntered -= OnContactBodyEntered;
    }
}
