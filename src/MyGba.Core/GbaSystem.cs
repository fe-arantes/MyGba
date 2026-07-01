using System.Text;
using MyGba.Core.Audio;
using MyGba.Core.Cpu;
using MyGba.Core.Input;
using MyGba.Core.Memory;
using MyGba.Core.Video;

namespace MyGba.Core;

/// <summary>
/// Orquestrador de alto nível do console emulado: liga CPU, barramento de memória, PPU e APU,
/// e expõe os pontos de extensão (sinks de vídeo/áudio, fonte de input) que a camada de
/// apresentação implementa.
/// </summary>
public sealed class GbaSystem
{
    public const double FramesPerSecond = 59.7275006;

    private readonly MemoryBus _bus = new();
    private readonly Arm7Tdmi _cpu;
    private readonly Ppu _ppu = new();
    private readonly Apu _apu = new();
    private int _frameCounter;

    public GbaSystem()
    {
        _cpu = new Arm7Tdmi(_bus);
    }

    public Cartridge? LoadedCartridge { get; private set; }

    public IFrameBufferSink? VideoSink { get; set; }

    public IAudioSink? AudioSink { get; set; }

    public IInputSource? InputSource { get; set; }

    public void LoadBios(byte[] biosData) => _bus.LoadBios(biosData);

    public void LoadCartridge(Cartridge cartridge)
    {
        LoadedCartridge = cartridge;
        _bus.LoadRom(cartridge.Data);
        Reset();
    }

    public void Reset()
    {
        _cpu.Reset();
        _frameCounter = 0;
    }

    /// <summary>
    /// Avança a emulação em um quadro. A decodificação real de instruções ainda não existe,
    /// então por enquanto este método produz vídeo/áudio de teste para validar o pipeline de
    /// apresentação (janela SDL, textura, fila de áudio) de ponta a ponta.
    /// </summary>
    public void RunFrame()
    {
        _ppu.RenderTestPattern(_frameCounter);
        VideoSink?.Present(_ppu.FrameBuffer);

        var samplesPerFrame = (int)(Apu.SampleRate / FramesPerSecond);
        AudioSink?.Enqueue(_apu.GenerateTestTone(samplesPerFrame));

        _frameCounter++;
    }

    public byte[] CaptureState()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
        {
            _cpu.WriteState(writer);
            _bus.WriteState(writer);
        }

        return stream.ToArray();
    }

    public void RestoreState(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);
        _cpu.ReadState(reader);
        _bus.ReadState(reader);
    }
}
