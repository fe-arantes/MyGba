namespace MyGba.Core.Input;

/// <summary>Fonte de entrada (teclado, gamepad, etc.) implementada pela camada de apresentação.</summary>
public interface IInputSource
{
    GbaButton PollState();
}
