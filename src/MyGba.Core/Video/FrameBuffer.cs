namespace MyGba.Core.Video;

/// <summary>Framebuffer de vídeo do GBA: 240x160 pixels em RGBA8888.</summary>
public sealed class FrameBuffer
{
    public const int Width = 240;
    public const int Height = 160;
    private const int BytesPerPixel = 4;

    public byte[] Pixels { get; } = new byte[Width * Height * BytesPerPixel];

    public void SetPixel(int x, int y, byte r, byte g, byte b, byte a = 255)
    {
        var index = ((y * Width) + x) * BytesPerPixel;
        Pixels[index] = r;
        Pixels[index + 1] = g;
        Pixels[index + 2] = b;
        Pixels[index + 3] = a;
    }
}
