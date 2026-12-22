// скрипт отвечает за player
using Godot;

/// координирует компоненты и доступность управления
[GlobalClass]
public partial class Player : CharacterBody3D
{
    // хранит данные session
    private GameSession _session;
    // хранит данные movement
    private MovementComponent _movement;
    // хранит данные look
    private LookComponent _look;
    // хранит данные interaction
    private InteractionComponent _interaction;
    // хранит данные reading
    private ReadingController _reading;
    // хранит данные inventory
    private InventoryComponent _inventory;
    // хранит данные hud
    private PlayerHud _hud;
    // хранит данные cancontrol
    public bool CanControl => _session.IsPlaying && !_reading.IsReading;

    // подготавливает узел и подключает компоненты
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

    // обновляет доступность управления
    private void UpdateControl()
    {
        _movement.Enabled = CanControl;
        _look.Enabled = CanControl;
        _interaction.Enabled = CanControl;
        Input.MouseMode = CanControl ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
    }

    // обновляет счётчик записок
    private void UpdateNotes() => _hud.SetNotes(_session.CollectedNotes, _session.RequiredNotes);
    // обновляет подсказки после подбора предмета
    private void OnItemCollected()
    {
        _interaction.ClearTarget();
        if (_session.IsPlaying) _hud.ShowMessage("Предмет добавлен в инвентарь.");
    }
    // останавливает управление после завершения игры
    private void OnGameEnded()
    {
        Velocity = Vector3.Zero;
        _reading.CancelReading();
        UpdateControl();
        _hud.Clear();
    }
    // обрабатывает ввод игрока
    public override void _Input(InputEvent @event)
    {
        if (_session.IsPlaying && !_reading.IsReading && @event.IsActionPressed("quit"))
            GetTree().Quit();
    }
    // отключает обработчики при удалении узла
    public override void _ExitTree()
    {
        if (!GodotObject.IsInstanceValid(_session)) return;
        _session.GameEnded -= OnGameEnded;
        _session.NotesChanged -= UpdateNotes;
        // дочерние компоненты освобождаются вместе с игроком
    }
}
