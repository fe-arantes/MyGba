using MyGba.Core.Audio;
using MyGba.Core.Video;
using Xunit;

namespace MyGba.Core.Tests;

public class GbaSystemTests
{
    [Fact]
    public void RunFrame_PresentsAFrameAndEnqueuesAudio()
    {
        var system = new GbaSystem();
        var videoSink = new RecordingVideoSink();
        var audioSink = new RecordingAudioSink();
        system.VideoSink = videoSink;
        system.AudioSink = audioSink;

        system.RunFrame();

        Assert.Equal(1, videoSink.PresentCount);
        Assert.Equal(1, audioSink.EnqueueCount);
    }

    [Fact]
    public void CaptureStateAndRestoreState_ProduceByteIdenticalSnapshots()
    {
        var system = new GbaSystem();
        system.Reset();

        var savedState = system.CaptureState();
        system.RestoreState(savedState);
        var restoredState = system.CaptureState();

        Assert.Equal(savedState, restoredState);
        Assert.NotEmpty(savedState);
    }

    private sealed class RecordingVideoSink : IFrameBufferSink
    {
        public int PresentCount { get; private set; }

        public void Present(FrameBuffer frame) => PresentCount++;
    }

    private sealed class RecordingAudioSink : IAudioSink
    {
        public int EnqueueCount { get; private set; }

        public void Enqueue(ReadOnlySpan<short> interleavedStereoSamples) => EnqueueCount++;
    }
}
