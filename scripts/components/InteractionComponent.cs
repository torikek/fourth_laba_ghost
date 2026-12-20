using Godot;
using System;

/// Выбирает цель лучом и взаимодействует с ней через интерфейсы.
public partial class InteractionComponent : Node
{
    [Export] public float AttackDamage { get; set; } = 10f;
    [Export] public float InteractionDistance { get; set; } = 2f;
    public event Action<string> TargetChanged;
    public event Action<string> MessageRequested;
    private bool _enabled;
    public bool Enabled
    {
        get => _enabled;
        set { _enabled = value; if (!value) ClearTarget(); }
    }
    private RayCast3D _ray;
    private IInventoryHost _inventory;
    private Node _targetNode;
    private IInteractable _target;
    public override void _Ready()
    {
        _ray = GetNode<RayCast3D>("../Camera3D/RayCast3D");
        _ray.AddException(GetParent<CharacterBody3D>());
        _inventory = GetNode<InventoryComponent>("../InventoryComponent");
    }
    public void ClearTarget()
    {
        _target = null;
        _targetNode = null;
        TargetChanged?.Invoke("");
    }
    public override void _Process(double delta) => UpdateTarget();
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
            // Чтение синхронно блокирует компонент и очищает его текущую цель.
            IInteractable target = _target;
            target.Interact();
        }
        else if (_target is IDamageable damageable) damageable.ReceiveDamage(AttackDamage);
    }
}
