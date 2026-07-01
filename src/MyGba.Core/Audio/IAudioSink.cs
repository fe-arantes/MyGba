namespace MyGba.Core.Audio;

/// <summary>Recebe amostras de áudio PCM estéreo de 16 bits geradas pela APU.</summary>
public interface IAudioSink
{
    void Enqueue(ReadOnlySpan<short> interleavedStereoSamples);
}
