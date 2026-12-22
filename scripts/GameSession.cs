// скрипт отвечает за gamesession
using Godot;
using System;
using System.Collections.Generic;

/// хранит прогресс и завершает игру независимо от конкретного игрока или врага
public partial class GameSession : Node
{
    public enum GameState { Playing, Victory, Defeat }

    // хранит данные requirednotes
    [Export] public int RequiredNotes { get; set; } = 8;
    // хранит данные state
    public GameState State { get; private set; } = GameState.Playing;
    // хранит данные isplaying
    public bool IsPlaying => State == GameState.Playing;
    // хранит данные collectednotes
    public int CollectedNotes => _noteIds.Count;
    public event Action GameEnded;
    public event Action NotesChanged;

    // хранит данные noteids
    private readonly HashSet<string> _noteIds = new();

    // подготавливает узел и подключает компоненты
    public override void _Ready()
    {
        // узел продолжает обрабатывать выход даже после остановки игрового мира
        ProcessMode = ProcessModeEnum.Always;
    }

    /// учитывает только новые записки; другие предметы инвентаря сюда не попадают
    public void RegisterNote(string itemId)
    {
        if (!IsPlaying || !_noteIds.Add(itemId)) return;
        NotesChanged?.Invoke();
        if (CollectedNotes >= RequiredNotes) Win();
    }

    // завершает игру победой
    public void Win() => Finish(GameState.Victory);
    // завершает игру поражением
    public void Lose() => Finish(GameState.Defeat);

    // останавливает игру и показывает результат
    private void Finish(GameState result)
    {
        if (!IsPlaying) return;
        State = result;
        GameEnded?.Invoke();
        Input.MouseMode = Input.MouseModeEnum.Visible;

        var overlay = new CanvasLayer { Layer = 100 };
        AddChild(overlay);
        var background = new ColorRect { Color = new Color(0, 0, 0, 0.85f) };
        overlay.AddChild(background);
        background.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var message = new Label
        {
            Text = result == GameState.Victory
                ? "Победа! Все записки собраны.\nEsc — выход"
                : "Поражение.\nEsc — выход",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        message.AddThemeFontSizeOverride("font_size", 32);
        background.AddChild(message);
        message.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        // останавливает также будущих врагов и прочие узлы с обычным ProcessMode
        GetTree().Paused = true;
    }

    // обрабатывает ввод игрока
    public override void _Input(InputEvent @event)
    {
        if (!IsPlaying && @event.IsActionPressed("quit"))
        {
            GetViewport().SetInputAsHandled();
            GetTree().Quit();
        }
    }
}
