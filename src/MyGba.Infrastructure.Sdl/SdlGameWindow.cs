using MyGba.Core;
using MyGba.Core.Video;
using SDL2;

namespace MyGba.Infrastructure.Sdl;

/// <summary>
/// Janela nativa SDL2 dedicada à execução do jogo (vídeo, áudio e input), separada da
/// janela WPF que hospeda o menu/biblioteca de ROMs. Deve ser executada em sua própria
/// thread, pois <see cref="Run"/> bloqueia até a janela ser fechada.
/// </summary>
public sealed class SdlGameWindow
{
    private const int ScaleFactor = 3;

    private readonly GbaSystem _system;
    private volatile bool _running;
    private IntPtr _window;
    private IntPtr _renderer;
    private SdlVideoOutput? _video;
    private SdlAudioOutput? _audio;

    public SdlGameWindow(GbaSystem system, SdlKeyMapping? keyMapping = null)
    {
        _system = system;
        KeyMapping = keyMapping ?? new SdlKeyMapping();
    }

    public SdlKeyMapping KeyMapping { get; }

    public event Action? Closed;

    /// <summary>Inicializa o SDL2, abre a janela e roda o loop de emulação até ser fechada.</summary>
    public void Run()
    {
        SDL.SDL_Init(SDL.SDL_INIT_VIDEO | SDL.SDL_INIT_AUDIO | SDL.SDL_INIT_GAMECONTROLLER);

        _window = SDL.SDL_CreateWindow(
            "MyGba",
            SDL.SDL_WINDOWPOS_CENTERED,
            SDL.SDL_WINDOWPOS_CENTERED,
            FrameBuffer.Width * ScaleFactor,
            FrameBuffer.Height * ScaleFactor,
            SDL.SDL_WindowFlags.SDL_WINDOW_SHOWN);

        _renderer = SDL.SDL_CreateRenderer(
            _window,
            -1,
            SDL.SDL_RendererFlags.SDL_RENDERER_ACCELERATED | SDL.SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC);

        _video = new SdlVideoOutput(_renderer);
        _audio = new SdlAudioOutput();

        _system.VideoSink = _video;
        _system.AudioSink = _audio;
        _system.InputSource = new SdlInputSource(KeyMapping);

        _running = true;
        while (_running)
        {
            while (SDL.SDL_PollEvent(out var sdlEvent) != 0)
            {
                if (sdlEvent.type == SDL.SDL_EventType.SDL_QUIT)
                {
                    _running = false;
                }
            }

            _system.RunFrame();
        }

        Shutdown();
        Closed?.Invoke();
    }

    public void RequestClose() => _running = false;

    private void Shutdown()
    {
        _video?.Dispose();
        _audio?.Dispose();
        SDL.SDL_DestroyRenderer(_renderer);
        SDL.SDL_DestroyWindow(_window);
        SDL.SDL_Quit();
    }
}
