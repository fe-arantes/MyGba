using System.Runtime.InteropServices;
using MyGba.Core.Video;
using SDL2;

namespace MyGba.Infrastructure.Sdl;

/// <summary>Apresenta o framebuffer do GBA em uma textura SDL2 renderizada na janela do jogo.</summary>
public sealed class SdlVideoOutput : IFrameBufferSink, IDisposable
{
    private const int Pitch = FrameBuffer.Width * 4;

    private readonly IntPtr _renderer;
    private readonly IntPtr _texture;

    public SdlVideoOutput(IntPtr renderer)
    {
        _renderer = renderer;
        _texture = SDL.SDL_CreateTexture(
            renderer,
            SDL.SDL_PIXELFORMAT_ABGR8888,
            (int)SDL.SDL_TextureAccess.SDL_TEXTUREACCESS_STREAMING,
            FrameBuffer.Width,
            FrameBuffer.Height);
    }

    public void Present(FrameBuffer frame)
    {
        var handle = GCHandle.Alloc(frame.Pixels, GCHandleType.Pinned);
        try
        {
            SDL.SDL_UpdateTexture(_texture, IntPtr.Zero, handle.AddrOfPinnedObject(), Pitch);
        }
        finally
        {
            handle.Free();
        }

        SDL.SDL_RenderClear(_renderer);
        SDL.SDL_RenderCopy(_renderer, _texture, IntPtr.Zero, IntPtr.Zero);
        SDL.SDL_RenderPresent(_renderer);
    }

    public void Dispose() => SDL.SDL_DestroyTexture(_texture);
}
