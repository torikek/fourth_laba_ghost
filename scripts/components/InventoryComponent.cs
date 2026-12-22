// скрипт отвечает за inventorycomponent
using Godot;
using System;
using System.Collections.Generic;

/// хранит уникальные предметы независимо от их конкретных классов
public partial class InventoryComponent : Node, IInventoryHost
{
    public event Action ItemCollected;
    // хранит данные items
    private readonly HashSet<string> _items = new();
    // хранит данные session
    private GameSession _session;
    // подготавливает узел и подключает компоненты
    public override void _Ready()
    {
        _session = GetNode<GameSession>("/root/GameSession");
        AddToGroup("inventory_host");
    }
    // проверяет наличие предмета в инвентаре
    public bool HasItem(string itemId) => !string.IsNullOrWhiteSpace(itemId) && _items.Contains(itemId);
    // добавляет новый предмет в инвентарь
    public void CollectItem(ICollectible item)
    {
        if (!_session.IsPlaying || string.IsNullOrWhiteSpace(item.ItemId) || !_items.Add(item.ItemId)) return;
        item.Collect();
        ItemCollected?.Invoke();
    }
}
