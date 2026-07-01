using System.Windows.Input;
using SDL2;

namespace MyGba.Windows.Input;

/// <summary>Traduz teclas capturadas pelo WPF (System.Windows.Input.Key) para SDL_Scancode.</summary>
public static class WpfKeyToSdlScancode
{
    public static SDL.SDL_Scancode? Translate(Key key) => key switch
    {
        Key.Up => SDL.SDL_Scancode.SDL_SCANCODE_UP,
        Key.Down => SDL.SDL_Scancode.SDL_SCANCODE_DOWN,
        Key.Left => SDL.SDL_Scancode.SDL_SCANCODE_LEFT,
        Key.Right => SDL.SDL_Scancode.SDL_SCANCODE_RIGHT,
        Key.Enter => SDL.SDL_Scancode.SDL_SCANCODE_RETURN,
        Key.Escape => SDL.SDL_Scancode.SDL_SCANCODE_ESCAPE,
        Key.Space => SDL.SDL_Scancode.SDL_SCANCODE_SPACE,
        Key.Tab => SDL.SDL_Scancode.SDL_SCANCODE_TAB,
        Key.Back => SDL.SDL_Scancode.SDL_SCANCODE_BACKSPACE,
        Key.LeftShift => SDL.SDL_Scancode.SDL_SCANCODE_LSHIFT,
        Key.RightShift => SDL.SDL_Scancode.SDL_SCANCODE_RSHIFT,
        Key.LeftCtrl => SDL.SDL_Scancode.SDL_SCANCODE_LCTRL,
        Key.RightCtrl => SDL.SDL_Scancode.SDL_SCANCODE_RCTRL,
        >= Key.A and <= Key.Z => SDL.SDL_Scancode.SDL_SCANCODE_A + (key - Key.A),
        Key.D0 => SDL.SDL_Scancode.SDL_SCANCODE_0,
        >= Key.D1 and <= Key.D9 => SDL.SDL_Scancode.SDL_SCANCODE_1 + (key - Key.D1),
        _ => null,
    };
}
