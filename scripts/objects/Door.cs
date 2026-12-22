// скрипт отвечает за door
using Godot;

/// дверь открывается одной анимацией и разрушается от урона
public partial class Door : Node3D, IDamageable, ILockable
{
    // настраиваем прочность, автоматическое закрытие и последующее запирание
    [Export] public float MaxHealth { get; set; } = 50f;
    // хранит данные autocloseafterpassage
    [Export] public bool AutoCloseAfterPassage { get; set; }
    // хранит данные autoclosedelay
    [Export] public float AutoCloseDelay { get; set; } = 0.4f;
    // хранит данные lockafterautoclose
    [Export] public bool LockAfterAutoClose { get; set; }
    // хранит данные startslocked
    [Export] public bool StartsLocked { get; set; }
    // хранит данные requiredkeyid
    [Export] public string RequiredKeyId { get; set; } = "master_key";
    // хранит данные islocked
    public bool IsLocked { get; private set; }
    // хранит данные unlockedwithkey
    private bool _unlockedWithKey;
    // хранит данные lockonanimationfinished
    private bool _lockOnAnimationFinished;
    // хранит данные passagearea
    private Area3D _passageArea;
    // запоминаем сторону входа каждого игрока, чтобы отличать проход от возврата
    private readonly System.Collections.Generic.Dictionary<Player, float> _entrySides = new();
    // отслеживаем отложенное закрытие и текущее состояние двери
    private bool _closePending;
    // хранит данные closecountdown
    private double _closeCountdown;
    // хранит данные health
    private float _health;
    // хранит данные isopen
    private bool _isOpen;
    // хранит данные destroyed
    private bool _destroyed;
    // хранит данные isdestroyed
    public bool IsDestroyed => _destroyed;
    // хранит данные animationplayer
    private AnimationPlayer _animationPlayer;

    // устанавливаем здоровье и подключаем события анимации и зоны прохода
    public override void _Ready()
    {
        _health = MaxHealth;
        IsLocked = StartsLocked;
        _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        _animationPlayer.AnimationFinished += OnAnimationFinished;
        _passageArea = GetNode<Area3D>("PassageArea");
        _passageArea.BodyEntered += OnPassageEntered;
        _passageArea.BodyExited += OnPassageExited;
    }

    // успешная разблокировка постоянна: автоматическое закрытие больше не запирает дверь
    public bool TryUnlock(string keyId)
    {
        if (_destroyed) return false;
        if (!IsLocked) return true;
        if (string.IsNullOrWhiteSpace(RequiredKeyId) || keyId != RequiredKeyId) return false;
        IsLocked = false;
        _unlockedWithKey = true;
        _lockOnAnimationFinished = false;
        return true;
    }

    // переключаем открытие и закрытие одной анимацией, если дверь доступна
    public void Interact()
    {
        if (_destroyed || IsLocked || _animationPlayer.IsPlaying()) return;
        _closePending = false;
        _entrySides.Clear();
        if (_isOpen) _animationPlayer.PlayBackwards("Open");
        else _animationPlayer.Play("Open");
        _isOpen = !_isOpen;
        // учитываем игрока, который вошёл в зону прохода ещё до открытия двери
        if (_isOpen && AutoCloseAfterPassage)
        {
            foreach (Node3D body in _passageArea.GetOverlappingBodies())
                OnPassageEntered(body);
        }
    }

    // фиксируем сторону входа относительно локальной оси двери
    private void OnPassageEntered(Node3D body)
    {
        if (!AutoCloseAfterPassage || _destroyed || !_isOpen || body is not Player player) return;
        _entrySides[player] = Mathf.Sign(ToLocal(player.GlobalPosition).Z);
        // возвращение в проём сбрасывает задержку ожидающего закрытия
        _closeCountdown = AutoCloseDelay;
    }

    // запускаем задержку закрытия только после выхода на противоположную сторону
    private void OnPassageExited(Node3D body)
    {
        if (body is not Player player || !_entrySides.Remove(player, out float entrySide)) return;
        if (!AutoCloseAfterPassage || _destroyed || !_isOpen) return;
        float exitSide = Mathf.Sign(ToLocal(player.GlobalPosition).Z);
        if (entrySide * exitSide >= 0) return;
        _closePending = true;
        _closeCountdown = AutoCloseDelay;
    }

    // ждём освобождения проёма, окончания анимации и заданной задержки
    public override void _PhysicsProcess(double delta)
    {
        if (!_closePending || _destroyed || !_isOpen || !AutoCloseAfterPassage) return;
        foreach (Node3D body in _passageArea.GetOverlappingBodies())
        {
            if (body is Player) return;
        }
        if (_animationPlayer.IsPlaying()) return;
        _closeCountdown -= delta;
        if (_closeCountdown > 0) return;
        _closePending = false;
        _isOpen = false;
        // откладываем запирание до полного завершения закрытия
        _lockOnAnimationFinished = LockAfterAutoClose && !_unlockedWithKey;
        _animationPlayer.PlayBackwards("Open");
    }

    // запираем дверь после завершения автоматического закрытия
    private void OnAnimationFinished(StringName animation)
    {
        if (animation != "Open" || !_lockOnAnimationFinished || _destroyed) return;
        _lockOnAnimationFinished = false;
        IsLocked = true;
    }

    // уменьшаем здоровье от положительного урона и проверяем разрушение
    public void ReceiveDamage(float damage)
    {
        if (_destroyed || damage <= 0) return;
        ObjectSound.Hit(this);
        _health -= damage;
        if (_health <= 0) Die();
    }

    // защищаемся от повторного разрушения и отменяем работу механизмов двери
    public void Die()
    {
        if (_destroyed) return;
        _destroyed = true;
        ObjectSound.Break(this);
        _lockOnAnimationFinished = false;
        IsLocked = false;
        _closePending = false;
        _entrySides.Clear();
        _animationPlayer.Stop();
        // полотно удаляется вместе с коллизиями; рама остаётся
        var hinge = GetNode<Node3D>("DoorHinge");
        DestructionEffect.Spawn(hinge);
        hinge.QueueFree();
    }
}
