// скрипт отвечает за readingcontroller
using Godot;
using System;

/// управляет чтением; подбор предметов относится к инвентарю
public partial class ReadingController : Node, IReadingHost
{
    public event Action ReadingChanged;
    // хранит данные isreading
    public bool IsReading { get; private set; }
    // хранит данные source
    private IReadable _source;
    // хранит данные panel
    private ReadingPanel _panel;
    // хранит данные session
    private GameSession _session;
    // подготавливает узел и подключает компоненты
    public override void _Ready()
    {
        _session = GetNode<GameSession>("/root/GameSession");
        _panel = GD.Load<PackedScene>("res://scenes/ReadingPanel.tscn").Instantiate<ReadingPanel>();
        AddChild(_panel);
        _panel.CloseRequested += CloseReading;
        AddToGroup("reading_host");
    }
    // показывает текст для чтения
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
    // обрабатывает ввод игрока
    public override void _Input(InputEvent @event)
    {
        if (!IsReading || !_session.IsPlaying) return;
        if (@event.IsActionPressed("quit") || @event.IsActionPressed("interact"))
        {
            GetViewport().SetInputAsHandled();
            CloseReading();
        }
    }
    // закрывает окно и завершает чтение
    private void CloseReading()
    {
        if (!IsReading || !_session.IsPlaying) return;
        IReadable source = _source;
        CancelReading();
        if (source is GodotObject instance && GodotObject.IsInstanceValid(instance)) source.CloseText();
    }
    /// отмена при завершении игры не засчитывает открытую записку
    public void CancelReading()
    {
        _source = null;
        IsReading = false;
        _panel.Hide();
        ReadingChanged?.Invoke();
    }
}
