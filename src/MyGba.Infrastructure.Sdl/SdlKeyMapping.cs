using MyGba.Core.Input;
using SDL2;

namespace MyGba.Infrastructure.Sdl;

/// <summary>
/// Mapeamento configurável de teclas do teclado para botões do GBA. O mapa padrão é o
/// esquema clássico usado por emuladores de GBA em PC; a tela de configurações da UI
/// pode substituir entradas individuais em tempo de execução.
/// </summary>
public sealed class SdlKeyMapping
{
    private readonly Dictionary<SDL.SDL_Scancode, GbaButton> _map = CreateDefault();

    public static Dictionary<SDL.SDL_Scancode, GbaButton> CreateDefault() => new()
    {
        [SDL.SDL_Scancode.SDL_SCANCODE_Z] = GbaButton.A,
        [SDL.SDL_Scancode.SDL_SCANCODE_X] = GbaButton.B,
        [SDL.SDL_Scancode.SDL_SCANCODE_RSHIFT] = GbaButton.Select,
        [SDL.SDL_Scancode.SDL_SCANCODE_RETURN] = GbaButton.Start,
        [SDL.SDL_Scancode.SDL_SCANCODE_RIGHT] = GbaButton.Right,
        [SDL.SDL_Scancode.SDL_SCANCODE_LEFT] = GbaButton.Left,
        [SDL.SDL_Scancode.SDL_SCANCODE_UP] = GbaButton.Up,
        [SDL.SDL_Scancode.SDL_SCANCODE_DOWN] = GbaButton.Down,
        [SDL.SDL_Scancode.SDL_SCANCODE_S] = GbaButton.R,
        [SDL.SDL_Scancode.SDL_SCANCODE_A] = GbaButton.L,
    };

    public static readonly GbaButton[] BindableButtons =
    [
        GbaButton.Up, GbaButton.Down, GbaButton.Left, GbaButton.Right,
        GbaButton.A, GbaButton.B, GbaButton.L, GbaButton.R, GbaButton.Start, GbaButton.Select,
    ];

    public void Rebind(SDL.SDL_Scancode scancode, GbaButton button)
    {
        foreach (var existing in _map.Where(pair => pair.Value == button).Select(pair => pair.Key).ToList())
        {
            _map.Remove(existing);
        }

        _map[scancode] = button;
    }

    public SDL.SDL_Scancode? GetBinding(GbaButton button) =>
        _map.Where(pair => pair.Value == button).Select(pair => (SDL.SDL_Scancode?)pair.Key).FirstOrDefault();

    public GbaButton Translate(ReadOnlySpan<byte> keyboardState)
    {
        var result = GbaButton.None;
        foreach (var (scancode, button) in _map)
        {
            var index = (int)scancode;
            if (index < keyboardState.Length && keyboardState[index] != 0)
            {
                result |= button;
            }
        }

        return result;
    }
}
