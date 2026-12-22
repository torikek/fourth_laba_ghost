// скрипт отвечает за iinventoryhost
/// доступ к инвентарю без зависимости предметов от класса игрока
public interface IInventoryHost
{
    // проверяет наличие предмета в инвентаре
    bool HasItem(string itemId);
    // добавляет новый предмет в инвентарь
    void CollectItem(ICollectible item);
}
