// скрипт отвечает за playerhud
using Godot;

/// отображает подсказки и прогресс без изменения игровой логики
public partial class PlayerHud : CanvasLayer
{
    // хранит данные messageduration
    [Export] public float MessageDuration { get; set; } = 2.5f;
    // хранит данные hint
    private Label _hint;
    // хранит данные notes
    private Label _notes;
    // хранит данные message
    private Label _message;
    // хранит данные messagetimeleft
    private double _messageTimeLeft;
    // подготавливает узел и подключает компоненты
    public override void _Ready()
    {
        _hint = GetNode<Label>("CameraLabel");
        _notes = GetNode<Label>("LabelItemsNumber");
        _message = GetNode<Label>("MessageLabel");
        Clear();
    }
    // обновляет подсказку на экране
    public void SetHint(string text) => _hint.Text = text;
    // обновляет счётчик записок
    public void SetNotes(int collected, int required) => _notes.Text = $"{collected}/{required}";
    // показывает временное сообщение
    public void ShowMessage(string text)
    {
        _message.Text = text;
        _messageTimeLeft = MessageDuration;
    }
    // очищает сообщения и подсказки
    public void Clear()
    {
        _hint.Text = "";
        _message.Text = "";
        _messageTimeLeft = 0;
    }
    // обновляет состояние каждый кадр
    public override void _Process(double delta)
    {
        if (_messageTimeLeft <= 0) return;
        _messageTimeLeft -= delta;
        if (_messageTimeLeft <= 0) _message.Text = "";
    }
}
