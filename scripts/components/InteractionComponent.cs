// скрипт отвечает за interactioncomponent
using Godot;
using System;

/// выбирает цель лучом и взаимодействует с ней через интерфейсы
public partial class InteractionComponent : Node
{
    // хранит данные attackdamage
    [Export] public float AttackDamage { get; set; } = 10f;
    // хранит данные interactiondistance
    [Export] public float InteractionDistance { get; set; } = 2f;
    public event Action<string> TargetChanged;
    public event Action<string> MessageRequested;
    // хранит данные enabled
    private bool _enabled;
    public bool Enabled
    {
        get => _enabled;
        set { _enabled = value; if (!value) ClearTarget(); }
    }
    // хранит данные ray
    private RayCast3D _ray;
    // хранит данные inventory
    private IInventoryHost _inventory;
    // хранит данные targetnode
    private Node _targetNode;
    // хранит данные target
    private IInteractable _target;
    // подготавливает узел и подключает компоненты
    public override void _Ready()
    {
        _ray = GetNode<RayCast3D>("../Camera3D/RayCast3D");
        _ray.AddException(GetParent<CharacterBody3D>());
        _inventory = GetNode<InventoryComponent>("../InventoryComponent");
    }
    // сбрасывает текущую цель
    public void ClearTarget()
    {
        _target = null;
        _targetNode = null;
        TargetChanged?.Invoke("");
    }
    // обновляет состояние каждый кадр
    public override void _Process(double delta) => UpdateTarget();
    // находит доступную цель с помощью луча
    private void UpdateTarget()
    {
        ClearTarget();
        if (!Enabled) return;
        _ray.TargetPosition = new Vector3(0, 0, -InteractionDistance);
        _ray.ForceRaycastUpdate();
        Node candidate = _ray.GetCollider() as Node;
        while (GodotObject.IsInstanceValid(candidate))
        {
            if (candidate.IsQueuedForDeletion()) return;
            if (candidate is IInteractable interactable)
            {
                _target = interactable;
                _targetNode = candidate;
                string hint = candidate is Monster
                    ? "ЛКМ — ударить"
                    : candidate is ILockable locked && locked.IsLocked
                    ? (_inventory.HasItem(locked.RequiredKeyId) ? "E — открыть ключом" : "Заперто. Нужен ключ")
                    : $"E — взаимодействовать: {candidate.Name}";
                TargetChanged?.Invoke(hint);
                return;
            }
            candidate = candidate.GetParent();
        }
    }
    // обрабатывает ввод игрока
    public override void _Input(InputEvent @event)
    {
        if (!Enabled) return;
        bool interact = @event.IsActionPressed("interact");
        bool attack = @event.IsActionPressed("attack");
        if (!interact && !attack) return;
        UpdateTarget();
        if (_target == null || !GodotObject.IsInstanceValid(_targetNode) || _targetNode.IsQueuedForDeletion()) return;
        if (interact)
        {
            if (_target is ILockable locked && locked.IsLocked)
            {
                if (!_inventory.HasItem(locked.RequiredKeyId) || !locked.TryUnlock(locked.RequiredKeyId))
                {
                    MessageRequested?.Invoke("Заперто. Найдите подходящий ключ.");
                    return;
                }
                MessageRequested?.Invoke("Замок открыт.");
            }
            // чтение синхронно блокирует компонент и очищает его текущую цель
            IInteractable target = _target;
            target.Interact();
        }
        else if (_target is IDamageable damageable) damageable.ReceiveDamage(AttackDamage);
    }
}
