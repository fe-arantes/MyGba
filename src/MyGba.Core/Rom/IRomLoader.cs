using MyGba.Core.Memory;

namespace MyGba.Core.Rom;

/// <summary>Carrega os bytes de uma ROM a partir de um meio externo (arquivo, stream, etc.).</summary>
public interface IRomLoader
{
    Cartridge Load(string path);
}
