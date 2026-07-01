namespace MyGba.Core.Audio;

/// <summary>
/// Unidade de processamento de áudio (APU) do GBA. Ainda não mixa os 4 canais PSG nem os
/// 2 canais DirectSound reais — por enquanto gera um tom de teste para validar o pipeline
/// de áudio (sistema -> saída de som) até a mixagem real ser implementada.
/// </summary>
public sealed class Apu
{
    public const int SampleRate = 32768;
    private const double TestToneFrequencyHz = 440.0;
    private const double TestToneAmplitude = 0.1 * short.MaxValue;

    private double _phase;

    public short[] GenerateTestTone(int sampleCount)
    {
        var buffer = new short[sampleCount * 2];
        var phaseStep = 2 * Math.PI * TestToneFrequencyHz / SampleRate;

        for (var i = 0; i < sampleCount; i++)
        {
            var sample = (short)(Math.Sin(_phase) * TestToneAmplitude);
            buffer[i * 2] = sample;
            buffer[(i * 2) + 1] = sample;

            _phase += phaseStep;
            if (_phase > 2 * Math.PI)
            {
                _phase -= 2 * Math.PI;
            }
        }

        return buffer;
    }
}
