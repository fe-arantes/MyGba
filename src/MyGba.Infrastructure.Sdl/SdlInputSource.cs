using System.Runtime.InteropServices;
using MyGba.Core.Input;
using SDL2;

namespace MyGba.Infrastructure.Sdl;

/// <summary>Lê o estado do teclado via SDL2 e traduz para os botões lógicos do GBA.</summary>
public sealed class SdlInputSource(SdlKeyMapping mapping) : IInputSource
{
    private byte[] _keyboardBuffer = [];

    public GbaButton PollState()
    {
        var statePtr = SDL.SDL_GetKeyboardState(out var numKeys);
        if (_keyboardBuffer.Length != numKeys)
        {
            _keyboardBuffer = new byte[numKeys];
        }

        Marshal.Copy(statePtr, _keyboardBuffer, 0, numKeys);
        return mapping.Translate(_keyboardBuffer);
    }
}
