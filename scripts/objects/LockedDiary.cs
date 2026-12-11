using Godot;

/// Дневник открывает текст только после снятия блокировки подходящим ключом.
public partial class LockedDiary : Node3D, IReadable, ILockable
{
    [Export] public bool StartsLocked { get; set; } = true;
    [Export] public string RequiredKeyId { get; set; } = "master_key";
    [Export(PropertyHint.MultilineText)]
    public string Text { get; set; } = "Дневник владельца квартиры.\n\nЭтот ключ открывает и мой дневник, и дверь.";
    public bool IsLocked { get; private set; }

    public override void _Ready() => IsLocked = StartsLocked;

    public bool TryUnlock(string keyId)
    {
        if (!IsLocked) return true;
        if (string.IsNullOrWhiteSpace(RequiredKeyId) || keyId != RequiredKeyId) return false;
        IsLocked = false;
        return true;
    }

    public void Interact() => OpenText();

    public void OpenText()
    {
        if (IsLocked) return;
        if (GetTree().GetFirstNodeInGroup("reading_host") is IReadingHost host)
            host.ShowText(this, Text);
    }

    public void CloseText()
    {
        // Разблокированный дневник остаётся на месте и доступен для повторного чтения.
    }
}
