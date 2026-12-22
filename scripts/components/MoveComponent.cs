// скрипт отвечает за movecomponent
using Godot;

/// двигает CharacterBody3D к заданной точке в горизонтальной плоскости
[GlobalClass]
public partial class MoveComponent : Node
{
    // хранит данные speed
    [Export] public float Speed { get; set; } = 3f;
    // хранит данные stopradius
    [Export] public float StopRadius { get; set; } = 1f;
    // хранит данные speedmultiplier
    public float SpeedMultiplier { get; set; } = 1f;
    // хранит данные limittopatrolarea
    [Export] public bool LimitToPatrolArea { get; set; } = true;
    // хранит данные patrolareamargin
    [Export(PropertyHint.Range, "0,20,0.1,or_greater")] public float PatrolAreaMargin { get; set; } = 1f;
    // хранит данные patrolpoints
    public Godot.Collections.Array<Marker3D> PatrolPoints { get; set; } = new();
    // хранит данные patrolarrivalradius
    public float PatrolArrivalRadius { get; set; } = 0.5f;
    // хранит данные patrolwaittime
    public float PatrolWaitTime { get; set; } = 1f;
    // хранит данные body
    private CharacterBody3D _body;
    // хранит данные target
    private Node3D _target;
    // хранит данные destination
    private Vector3? _destination;
    // хранит данные patroltarget
    private Marker3D _patrolTarget;
    // хранит данные patrolwaitremaining
    private float _patrolWaitRemaining;
    // хранит данные random
    private readonly RandomNumberGenerator _random = new();

    // подготавливает узел и подключает компоненты
    public override void _Ready()
    {
        _body = GetParent<CharacterBody3D>();
        _random.Randomize();
    }

    /// выбирает точки прогулки и возвращает точку для поворота модели
    public Vector3? Patrol(float delta)
    {
        if (_patrolWaitRemaining > 0f)
        {
            _patrolWaitRemaining = Mathf.Max(0f, _patrolWaitRemaining - delta);
            Stop();
            return null;
        }
        if (!GodotObject.IsInstanceValid(_patrolTarget) || !_patrolTarget.IsInsideTree())
        {
            var available = new System.Collections.Generic.List<Marker3D>();
            foreach (Marker3D point in PatrolPoints)
                if (GodotObject.IsInstanceValid(point) && point.IsInsideTree()) available.Add(point);
            if (available.Count == 0) { Stop(); return null; }
            _patrolTarget = available[_random.RandiRange(0, available.Count - 1)];
        }
        Vector3 offset = _patrolTarget.GlobalPosition - _body.GlobalPosition;
        offset.Y = 0f;
        if (offset.Length() <= Mathf.Max(Mathf.Max(0.1f, PatrolArrivalRadius), StopRadius))
        {
            Stop();
            _patrolTarget = null;
            _patrolWaitRemaining = Mathf.Max(0f, PatrolWaitTime);
            return null;
        }
        SetDestination(_patrolTarget.GlobalPosition);
        return _patrolTarget.GlobalPosition;
    }

    // задаёт объект для преследования
    public void SetTarget(Node3D target)
    {
        _target = target;
        _destination = null;
    }

    // задаёт точку назначения
    public void SetDestination(Vector3 destination)
    {
        _target = null;
        _destination = destination;
    }

    // останавливает движение к цели
    public void Stop()
    {
        _target = null;
        _destination = null;
    }

    // обновляет состояние на физическом шаге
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
        Vector3 previousPosition = _body.GlobalPosition;
        _body.MoveAndSlide();
        LimitPosition(previousPosition);
    }

    // ограничиваем движение прямоугольником вокруг маркеров, не включая коллизии стен
    private void LimitPosition(Vector3 previousPosition)
    {
        if (!LimitToPatrolArea) return;
        float minX = float.PositiveInfinity, maxX = float.NegativeInfinity;
        float minZ = float.PositiveInfinity, maxZ = float.NegativeInfinity;
        int count = 0;
        foreach (Marker3D point in PatrolPoints)
        {
            if (!GodotObject.IsInstanceValid(point) || !point.IsInsideTree()) continue;
            Vector3 p = point.GlobalPosition;
            minX = Mathf.Min(minX, p.X); maxX = Mathf.Max(maxX, p.X);
            minZ = Mathf.Min(minZ, p.Z); maxZ = Mathf.Max(maxZ, p.Z);
            count++;
        }
        if (count < 2) return;
        float margin = Mathf.Max(0f, PatrolAreaMargin);
        minX -= margin; maxX += margin; minZ -= margin; maxZ += margin;
        Vector3 position = _body.GlobalPosition;
        // если монстр уже снаружи, разрешаем ему вернуться, не телепортируя его
        position.X = Mathf.Clamp(position.X, Mathf.Min(minX, previousPosition.X), Mathf.Max(maxX, previousPosition.X));
        position.Z = Mathf.Clamp(position.Z, Mathf.Min(minZ, previousPosition.Z), Mathf.Max(maxZ, previousPosition.Z));
        _body.GlobalPosition = position;
    }
}
