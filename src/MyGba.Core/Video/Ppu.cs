namespace MyGba.Core.Video;

/// <summary>
/// Unidade de processamento de vídeo (PPU) do GBA. Ainda não lê VRAM/OAM/paleta reais —
/// essa classe existe hoje para validar o pipeline completo (sistema -> framebuffer -> tela)
/// enquanto os modos de background e sprites são implementados nas próximas etapas.
/// </summary>
public sealed class Ppu
{
    public FrameBuffer FrameBuffer { get; } = new();

    /// <summary>Desenha um padrão de teste para validar o caminho de apresentação de vídeo.</summary>
    public void RenderTestPattern(int frameNumber)
    {
        for (var y = 0; y < FrameBuffer.Height; y++)
        {
            for (var x = 0; x < FrameBuffer.Width; x++)
            {
                var r = (byte)(((x * 255 / FrameBuffer.Width) + frameNumber) & 0xFF);
                var g = (byte)(y * 255 / FrameBuffer.Height);
                var b = (byte)((frameNumber * 2) & 0xFF);
                FrameBuffer.SetPixel(x, y, r, g, b);
            }
        }
    }
}
