using MyGba.Core.Memory;
using MyGba.Core.Rom;

namespace MyGba.Infrastructure.IO;

/// <summary>Carrega uma ROM de GBA (.gba) a partir do disco.</summary>
public sealed class FileRomLoader : IRomLoader
{
    public Cartridge Load(string path)
    {
        var bytes = File.ReadAllBytes(path);
        return Cartridge.Parse(bytes);
    }
}
