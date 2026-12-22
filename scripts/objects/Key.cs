// скрипт отвечает за key
using Godot;

/// подбираемый ключ остаётся в инвентаре и может открывать несколько замков
public partial class Key : Area3D, ICollectible
{
    // хранит данные itemid
    [Export] public string ItemId { get; set; } = "master_key";
    // хранит данные collected
    private bool _collected;

    // обрабатывает взаимодействие с предметом
    public void Interact()
    {
        if (_collected) return;
        if (GetTree().GetFirstNodeInGroup("inventory_host") is IInventoryHost host)
            host.CollectItem(this);
    }

    // добавляет предмет в инвентарь
    public void Collect()
    {
        if (_collected) return;
        _collected = true;
        Hide();
        QueueFree();
    }
}
