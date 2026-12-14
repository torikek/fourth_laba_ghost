using Godot;
using System;
using System.Collections.Generic;

/// Хранит уникальные предметы независимо от их конкретных классов.
public partial class InventoryComponent : Node, IInventoryHost
{
    public event Action ItemCollected;
    private readonly HashSet<string> _items = new();
    private GameSession _session;
    public override void _Ready()
    {
        _session = GetNode<GameSession>("/root/GameSession");
        AddToGroup("inventory_host");
    }
    public bool HasItem(string itemId) => !string.IsNullOrWhiteSpace(itemId) && _items.Contains(itemId);
    public void CollectItem(ICollectible item)
    {
        if (!_session.IsPlaying || string.IsNullOrWhiteSpace(item.ItemId) || !_items.Add(item.ItemId)) return;
        item.Collect();
        ItemCollected?.Invoke();
    }
}
