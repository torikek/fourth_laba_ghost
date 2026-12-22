// скрипт отвечает за ireadinghost
/// связь читаемых предметов с игроком
public interface IReadingHost
{
    // сообщает, удалось ли открыть текст, и сохраняет его источник для закрытия
    bool ShowText(IReadable source, string text);
}
