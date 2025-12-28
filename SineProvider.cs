using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio;
using NAudio.Wave;

namespace WoojerOSC
{
    class SineProvider : ISampleProvider
    {
        private readonly WaveFormat format;
        private float phase;

        public WaveFormat WaveFormat => format;

        public float Frequency { get; set; } = 100f;
        public float Volume { get; set; } = 1f;
        public float Pan { get; set; } = 0f;

        public SineProvider(int sampleRate = 48000)
        {
            format = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, 2);
        }

        public int Read(float[] buffer, int offset, int count)
        {
            // make the goddamn beep
            for (int i = 0; i < count; i += 2)
            {
                float sample = MathF.Sin(phase) * Volume;

                float left = sample * (1 - Pan) * 0.5f;
                float right = sample * (1 + Pan) * 0.5f;

                buffer[offset + i] = left;
                buffer[offset + i + 1] = right;

                phase += 2 * MathF.PI * Frequency / format.SampleRate;
                if (phase > MathF.PI * 2)
                    phase -= MathF.PI * 2;
            }

            return count;
        }
    }

}
