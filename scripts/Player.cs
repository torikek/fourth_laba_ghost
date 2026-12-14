using Godot;

/// Координирует компоненты и доступность управления.
[GlobalClass]
public partial class Player : CharacterBody3D
{
    private GameSession _session;
    private MovementComponent _movement;
    private LookComponent _look;
    private InteractionComponent _interaction;
    private ReadingController _reading;
    private InventoryComponent _inventory;
    private PlayerHud _hud;
    public bool CanControl => _session.IsPlaying && !_reading.IsReading;

    public override void _Ready()
    {
        _session = GetNode<GameSession>("/root/GameSession");
        _movement = GetNode<MovementComponent>("MovementComponent");
        _look = GetNode<LookComponent>("Camera3D/LookComponent");
        _interaction = GetNode<InteractionComponent>("InteractionComponent");
        _reading = GetNode<ReadingController>("ReadingController");
        _inventory = GetNode<InventoryComponent>("InventoryComponent");
        _hud = GetNode<PlayerHud>("CanvasLayer");
        _reading.ReadingChanged += UpdateControl;
        _session.GameEnded += OnGameEnded;
        _session.NotesChanged += UpdateNotes;
        _inventory.ItemCollected += OnItemCollected;
        _interaction.TargetChanged += _hud.SetHint;
        _interaction.MessageRequested += _hud.ShowMessage;
        UpdateNotes();
        UpdateControl();
    }

    private void UpdateControl()
    {
        _movement.Enabled = CanControl;
        _look.Enabled = CanControl;
        _interaction.Enabled = CanControl;
        Input.MouseMode = CanControl ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
    }

    private void UpdateNotes() => _hud.SetNotes(_session.CollectedNotes, _session.RequiredNotes);
    private void OnItemCollected()
    {
        _interaction.ClearTarget();
        if (_session.IsPlaying) _hud.ShowMessage("Предмет добавлен в инвентарь.");
    }
    private void OnGameEnded()
    {
        Velocity = Vector3.Zero;
        _reading.CancelReading();
        UpdateControl();
        _hud.Clear();
    }
    public override void _Input(InputEvent @event)
    {
        if (_session.IsPlaying && !_reading.IsReading && @event.IsActionPressed("quit"))
            GetTree().Quit();
    }
    public override void _ExitTree()
    {
        if (!GodotObject.IsInstanceValid(_session)) return;
        _session.GameEnded -= OnGameEnded;
        _session.NotesChanged -= UpdateNotes;
        // Дочерние компоненты освобождаются вместе с игроком.
    }
}
