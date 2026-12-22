// скрипт отвечает за lockeddiary
using Godot;

/// дневник открывает текст только после снятия блокировки подходящим ключом
public partial class LockedDiary : Node3D, IReadable, ILockable
{
    // хранит данные startslocked
    [Export] public bool StartsLocked { get; set; } = true;
    // хранит данные requiredkeyid
    [Export] public string RequiredKeyId { get; set; } = "master_key";
    [Export(PropertyHint.MultilineText)]
    // хранит данные text
    public string Text { get; set; } = "Дневник владельца квартиры.\n\nЭтот ключ открывает и мой дневник, и дверь.";
    // хранит данные islocked
    public bool IsLocked { get; private set; }

    // подготавливает узел и подключает компоненты
    public override void _Ready() => IsLocked = StartsLocked;

    // проверяет ключ и снимает блокировку
    public bool TryUnlock(string keyId)
    {
        if (!IsLocked) return true;
        if (string.IsNullOrWhiteSpace(RequiredKeyId) || keyId != RequiredKeyId) return false;
        IsLocked = false;
        return true;
    }

    // обрабатывает взаимодействие с предметом
    public void Interact() => OpenText();

    // открывает текст для чтения
    public void OpenText()
    {
        if (IsLocked) return;
        if (GetTree().GetFirstNodeInGroup("reading_host") is IReadingHost host)
            host.ShowText(this, Text);
    }

    // завершает чтение предмета
    public void CloseText()
    {
        // разблокированный дневник остаётся на месте и доступен для повторного чтения
    }
}
