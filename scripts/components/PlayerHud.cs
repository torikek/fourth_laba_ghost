using Godot;

/// Отображает подсказки и прогресс без изменения игровой логики.
public partial class PlayerHud : CanvasLayer
{
    [Export] public float MessageDuration { get; set; } = 2.5f;
    private Label _hint;
    private Label _notes;
    private Label _message;
    private double _messageTimeLeft;
    public override void _Ready()
    {
        _hint = GetNode<Label>("CameraLabel");
        _notes = GetNode<Label>("LabelItemsNumber");
        _message = GetNode<Label>("MessageLabel");
        Clear();
    }
    public void SetHint(string text) => _hint.Text = text;
    public void SetNotes(int collected, int required) => _notes.Text = $"{collected}/{required}";
    public void ShowMessage(string text)
    {
        _message.Text = text;
        _messageTimeLeft = MessageDuration;
    }
    public void Clear()
    {
        _hint.Text = "";
        _message.Text = "";
        _messageTimeLeft = 0;
    }
    public override void _Process(double delta)
    {
        if (_messageTimeLeft <= 0) return;
        _messageTimeLeft -= delta;
        if (_messageTimeLeft <= 0) _message.Text = "";
    }
}
