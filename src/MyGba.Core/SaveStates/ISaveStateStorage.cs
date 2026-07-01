namespace MyGba.Core.SaveStates;

/// <summary>Persiste e recupera o conteúdo bruto de um save state (implementado pela infraestrutura de I/O).</summary>
public interface ISaveStateStorage
{
    void Save(string slotKey, byte[] data);

    byte[]? Load(string slotKey);
}
