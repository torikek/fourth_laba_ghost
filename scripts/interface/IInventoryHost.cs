/// Доступ к инвентарю без зависимости предметов от класса игрока.
public interface IInventoryHost
{
    bool HasItem(string itemId);
    void CollectItem(ICollectible item);
}
