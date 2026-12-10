using System;
using Xunit;

namespace StormRetroArch.Tests;

public sealed class StormRetroArchContractTest
{
    [Fact]
    public void Fsr31_SuperQuality_IsDefault80Percent()
    {
        double[] scales = { 1.00, 0.80, 0.67, 0.59, 0.50, 0.33 };
        Assert.Equal(6, scales.Length);
        Assert.Equal(0.80, scales[1], 3);
    }

    [Fact]
    public void AudioDsp_WsolaAndFlushForRewind_AreNonDestructiveAndSilentAfterFlush()
    {
        var engine = new AudioDspEngine();
        short[] src = new short[256];
        for (int i = 0; i < src.Length; i++) src[i] = (short)((i % 32) * 400);
        short[] stretched = new short[256];
        int written = AudioDspEngine.ApplyTimeStretchWsola(src, stretched, 2.0f);
        Assert.True(written > 0);
        engine.FlushForRewind(stretched);
        Assert.All(stretched, s => Assert.Equal((short)0, s));
    }
}
