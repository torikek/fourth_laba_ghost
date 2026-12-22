// скрипт отвечает за note
using Godot;

///записка собирается только после закрытия текста
public partial class Note : Area3D, IReadable, ICollectible
{
    // идентификатор определяет уникальность записки в инвентаре
    [Export] public string ItemId { get; set; } = "note";
    // содержимое записки редактируется как многострочный текст
    [Export(PropertyHint.MultilineText)]
    // хранит данные text
    public string Text { get; set; } = "Текст записки";

    // сохраняем игрока и защищаемся от повторного чтения или подбора
    private IReadingHost _host;
    // хранит данные reading
    private bool _reading;
    // хранит данные collected
    private bool _collected;

    // взаимодействие сначала открывает текст записки
    public void Interact() => OpenText();

    // начинаем чтение только если игрок смог открыть окно
    public void OpenText()
    {
        if (_collected || _reading) return;
        _host = GetTree().GetFirstNodeInGroup("reading_host") as IReadingHost;
        _reading = _host != null && _host.ShowText(this, Text);
    }

    // после завершения чтения просим игрока добавить записку в инвентарь
    public void CloseText()
    {
        if (!_reading || _collected) return;
        _reading = false;
        if (GetTree().GetFirstNodeInGroup("inventory_host") is IInventoryHost inventory)
            inventory.CollectItem(this);
    }

    // успешный подбор скрывает записку и ставит её в очередь на удаление
    public void Collect()
    {
        if (_collected) return;
        _collected = true;
        GetNode<GameSession>("/root/GameSession").RegisterNote(ItemId);
        Hide();
        QueueFree();
    }
}
