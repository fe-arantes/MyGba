using System.Runtime.InteropServices;
using MyGba.Core.Audio;
using SDL2;

namespace MyGba.Infrastructure.Sdl;

/// <summary>Envia as amostras PCM geradas pela APU para um dispositivo de áudio SDL2 via fila.</summary>
public sealed class SdlAudioOutput : IAudioSink, IDisposable
{
    private const ushort BufferSizeInSamples = 2048;

    private readonly uint _deviceId;

    public SdlAudioOutput()
    {
        var desired = new SDL.SDL_AudioSpec
        {
            freq = Apu.SampleRate,
            format = SDL.AUDIO_S16SYS,
            channels = 2,
            samples = BufferSizeInSamples,
        };

        _deviceId = SDL.SDL_OpenAudioDevice(null, 0, ref desired, out _, 0);
        SDL.SDL_PauseAudioDevice(_deviceId, 0);
    }

    public void Enqueue(ReadOnlySpan<short> interleavedStereoSamples)
    {
        var samples = interleavedStereoSamples.ToArray();
        var handle = GCHandle.Alloc(samples, GCHandleType.Pinned);
        try
        {
            var byteLength = (uint)(samples.Length * sizeof(short));
            SDL.SDL_QueueAudio(_deviceId, handle.AddrOfPinnedObject(), byteLength);
        }
        finally
        {
            handle.Free();
        }
    }

    public void Dispose() => SDL.SDL_CloseAudioDevice(_deviceId);
}
