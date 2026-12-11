using Godot;

/// Подбираемый ключ остаётся в инвентаре и может открывать несколько замков.
public partial class Key : Area3D, ICollectible
{
    [Export] public string ItemId { get; set; } = "master_key";
    private bool _collected;

    public void Interact()
    {
        if (_collected) return;
        if (GetTree().GetFirstNodeInGroup("inventory_host") is IInventoryHost host)
            host.CollectItem(this);
    }

    public void Collect()
    {
        if (_collected) return;
        _collected = true;
        Hide();
        QueueFree();
    }
}
