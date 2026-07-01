using MyGba.Core.SaveStates;

namespace MyGba.Infrastructure.IO;

/// <summary>Persiste save states como arquivos ".mgss" em um diretório configurável.</summary>
public sealed class FileSaveStateStorage(string directory) : ISaveStateStorage
{
    private const string FileExtension = ".mgss";

    public void Save(string slotKey, byte[] data)
    {
        Directory.CreateDirectory(directory);
        File.WriteAllBytes(GetPath(slotKey), data);
    }

    public byte[]? Load(string slotKey)
    {
        var path = GetPath(slotKey);
        return File.Exists(path) ? File.ReadAllBytes(path) : null;
    }

    private string GetPath(string slotKey) => Path.Combine(directory, slotKey + FileExtension);
}
