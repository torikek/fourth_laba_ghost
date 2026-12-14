using Godot;
using System;

/// Управляет чтением; подбор предметов относится к инвентарю.
public partial class ReadingController : Node, IReadingHost
{
    public event Action ReadingChanged;
    public bool IsReading { get; private set; }
    private IReadable _source;
    private ReadingPanel _panel;
    private GameSession _session;
    public override void _Ready()
    {
        _session = GetNode<GameSession>("/root/GameSession");
        _panel = GD.Load<PackedScene>("res://scenes/ReadingPanel.tscn").Instantiate<ReadingPanel>();
        AddChild(_panel);
        _panel.CloseRequested += CloseReading;
        AddToGroup("reading_host");
    }
    public bool ShowText(IReadable source, string text)
    {
        if (IsReading || !_session.IsPlaying) return false;
        _source = source;
        IsReading = true;
        string title = source is Node item ? item.Name.ToString().Replace('_', ' ') : "Чтение";
        _panel.ShowText(text, title);
        ReadingChanged?.Invoke();
        return true;
    }
    public override void _Input(InputEvent @event)
    {
        if (!IsReading || !_session.IsPlaying) return;
        if (@event.IsActionPressed("quit") || @event.IsActionPressed("interact"))
        {
            GetViewport().SetInputAsHandled();
            CloseReading();
        }
    }
    private void CloseReading()
    {
        if (!IsReading || !_session.IsPlaying) return;
        IReadable source = _source;
        CancelReading();
        if (source is GodotObject instance && GodotObject.IsInstanceValid(instance)) source.CloseText();
    }
    /// Отмена при завершении игры не засчитывает открытую записку.
    public void CancelReading()
    {
        _source = null;
        IsReading = false;
        _panel.Hide();
        ReadingChanged?.Invoke();
    }
}
