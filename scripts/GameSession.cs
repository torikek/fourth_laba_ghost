using Godot;
using System;
using System.Collections.Generic;

/// Хранит прогресс и завершает игру независимо от конкретного игрока или врага.
public partial class GameSession : Node
{
    public enum GameState { Playing, Victory, Defeat }

    [Export] public int RequiredNotes { get; set; } = 8;
    public GameState State { get; private set; } = GameState.Playing;
    public bool IsPlaying => State == GameState.Playing;
    public int CollectedNotes => _noteIds.Count;
    public event Action GameEnded;
    public event Action NotesChanged;

    private readonly HashSet<string> _noteIds = new();

    public override void _Ready()
    {
        // Узел продолжает обрабатывать выход даже после остановки игрового мира.
        ProcessMode = ProcessModeEnum.Always;
    }

    /// Учитывает только новые записки; другие предметы инвентаря сюда не попадают.
    public void RegisterNote(string itemId)
    {
        if (!IsPlaying || !_noteIds.Add(itemId)) return;
        NotesChanged?.Invoke();
        if (CollectedNotes >= RequiredNotes) Win();
    }

    public void Win() => Finish(GameState.Victory);
    public void Lose() => Finish(GameState.Defeat);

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

        // Останавливает также будущих врагов и прочие узлы с обычным ProcessMode.
        GetTree().Paused = true;
    }

    public override void _Input(InputEvent @event)
    {
        if (!IsPlaying && @event.IsActionPressed("quit"))
        {
            GetViewport().SetInputAsHandled();
            GetTree().Quit();
        }
    }
}
