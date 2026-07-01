namespace MyGba.Core.Video;

/// <summary>Recebe um frame pronto para ser apresentado na tela (implementado pela camada de apresentação).</summary>
public interface IFrameBufferSink
{
    void Present(FrameBuffer frame);
}
