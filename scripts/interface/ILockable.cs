/// Общий контракт объектов, которые можно разблокировать подходящим ключом.
public interface ILockable
{
    bool IsLocked { get; }
    string RequiredKeyId { get; }

    /// Возвращает true, если объект уже открыт или ключ позволил снять блокировку.
    bool TryUnlock(string keyId);
}
