// скрипт отвечает за ilockable
/// общий контракт объектов, которые можно разблокировать подходящим ключом
public interface ILockable
{
    bool IsLocked { get; }
    string RequiredKeyId { get; }

    /// возвращает true, если объект уже открыт или ключ позволил снять блокировку
    bool TryUnlock(string keyId);
}
