// скрипт отвечает за monster
using Godot;
/// выбирает видимую цель и завершает игру при столкновении с игроком
public partial class Monster : CharacterBody3D, IDamageable
{
    // хранит данные contactradius
    [Export] public float ContactRadius { get; set; } = 0.6f;
    // хранит данные contactoffset
    [Export] public Vector3 ContactOffset { get; set; } = new(-0.33f, 0.4f, -0.53f);
    // хранит данные chasestopradius
    [Export] public float ChaseStopRadius { get; set; } = 0.1f;
    // хранит данные slowedspeedmultiplier
    [Export(PropertyHint.Range, "0,1,0.05")] public float SlowedSpeedMultiplier { get; set; } = 0.5f;
    // хранит данные slowduration
    [Export(PropertyHint.Range, "0,60,0.1,or_greater")] public float SlowDuration { get; set; } = 3f;
    // хранит данные attackrange
    [Export(PropertyHint.Range, "0.1,10,0.1,or_greater")] public float AttackRange { get; set; } = 1.5f;
    // хранит данные attackinterval
    [Export(PropertyHint.Range, "0.1,60,0.1,or_greater")] public float AttackInterval { get; set; } = 1f;
    // хранит данные attackdamage
    [Export(PropertyHint.Range, "0,100,1,or_greater")] public float AttackDamage { get; set; } = 10f;
    // хранит данные patrolpoints
    [Export] public Godot.Collections.Array<Marker3D> PatrolPoints { get; set; } = new();
    // хранит данные patrolarrivalradius
    [Export(PropertyHint.Range, "0.1,5,0.1,or_greater")] public float PatrolArrivalRadius { get; set; } = 0.5f;
    // хранит данные patrolwaittime
    [Export(PropertyHint.Range, "0,60,0.1,or_greater")] public float PatrolWaitTime { get; set; } = 1f;
    // хранит данные move
    private MoveComponent _move;
    // хранит данные visibility
    private VisibilityComponent _visibility;
    // хранит данные contactarea
    private Area3D _contactArea;
    // хранит данные session
    private GameSession _session;
    // хранит данные model
    private Node3D _model;
    // хранит данные hurtsound
    private AudioStreamPlayer3D _hurtSound;
    // хранит данные slowtimeremaining
    private float _slowTimeRemaining;
    // хранит данные attackcooldown
    private float _attackCooldown;

    // подготавливает узел и подключает компоненты
    public override void _Ready()
    {
        _move = GetNode<MoveComponent>("MoveComponent");
        _move.PatrolPoints = PatrolPoints;
        _move.PatrolArrivalRadius = PatrolArrivalRadius;
        _move.PatrolWaitTime = PatrolWaitTime;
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

    // обновляет состояние на физическом шаге
    public override void _PhysicsProcess(double delta)
    {
        _attackCooldown = Mathf.Max(0f, _attackCooldown - (float)delta);
        if (_slowTimeRemaining > 0f)
        {
            _slowTimeRemaining = Mathf.Max(0f, _slowTimeRemaining - (float)delta);
            if (_slowTimeRemaining == 0f) _move.SpeedMultiplier = 1f;
        }
        // игрок важнее предметов; без видимых целей монстр гуляет по точкам
        Node3D target = _visibility.VisiblePlayer ?? _visibility.VisibleDamageable;
        if (GodotObject.IsInstanceValid(target) && !target.IsQueuedForDeletion())
        {
            FacePosition(target.GlobalPosition);
        }
        if (!GodotObject.IsInstanceValid(target) || target.IsQueuedForDeletion())
        {
            Vector3? patrolPosition = _move.Patrol((float)delta);
            if (patrolPosition.HasValue) FacePosition(patrolPosition.Value);
            return;
        }

        // игрок имеет приоритет: предмет атакуется только при отсутствии игрока
        Vector3 offset = target.GlobalPosition - GlobalPosition;
        offset.Y = 0f;
        if (target != _visibility.VisiblePlayer && target is IDamageable damageable
            && offset.Length() <= Mathf.Max(0f, AttackRange))
        {
            _move.Stop();
            if (_attackCooldown <= 0f)
            {
                _attackCooldown = Mathf.Max(0.1f, AttackInterval);
                damageable.ReceiveDamage(AttackDamage);
            }
        }
        else _move.SetTarget(target);
    }

    // поворачивает модель к указанной точке
    private void FacePosition(Vector3 position)
    {
        Vector3 direction = position - _model.GlobalPosition;
        direction.Y = 0f;
        if (direction.LengthSquared() <= 0.0001f) return;
        _model.LookAt(_model.GlobalPosition + direction, Vector3.Up);
        _model.RotateY(Mathf.Pi);
    }

    /// повторное попадание обновляет длительность замедления
    public void ReceiveDamage(float damage)
    {
        if (_hurtSound.Stream != null) _hurtSound.Play();
        _slowTimeRemaining = Mathf.Max(0f, SlowDuration);
        _move.SpeedMultiplier = _slowTimeRemaining > 0f
            ? Mathf.Clamp(SlowedSpeedMultiplier, 0f, 1f) : 1f;
    }

    // призрак не уничтожается даже при прямом вызове Die
    public void Die() { }

    // iInteractable входит в контракт IDamageable; действие по E не предусмотрено
    public void Interact() { }

    /// включает отображение модели поверх стен
    public void SetAlwaysVisible() => SetDepthTestDisabled(_model, true);

    /// возвращает обычное перекрытие модели стенами
    public void SetHidden() => SetDepthTestDisabled(_model, false);

    // настраивает видимость модели сквозь стены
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

    // завершает игру при столкновении с игроком
    private void OnContactBodyEntered(Node3D body)
    {
        if (body is Player && _session.IsPlaying)
            _session.Lose();
    }

    // отключает обработчики при удалении узла
    public override void _ExitTree()
    {
        if (GodotObject.IsInstanceValid(_contactArea))
            _contactArea.BodyEntered -= OnContactBodyEntered;
    }
}
