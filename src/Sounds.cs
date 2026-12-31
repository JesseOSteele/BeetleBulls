using System;
using UnityEngine;

namespace BeetleBulls
{
    // Sounds generated in code, so there are no audio files to license or load.
    internal static class Sounds
    {
        private const int Rate = 44100;
        private static AudioClip? clank;
        private static AudioClip? moo;

        // Inharmonic partials with a fast decay sound like struck metal.
        internal static AudioClip Clank => clank ??= Make("BullClank", 0.35f, t =>
            (Sine(211f, t) + 0.6f * Sine(587f, t) + 0.4f * Sine(1103f, t)) * 0.4f * Mathf.Exp(-14f * t));

        // A low tone that slides down, with buzzy overtones.
        internal static AudioClip Moo => moo ??= Make("BullMoo", 1.4f, t =>
        {
            float phase = 130f * t - 14f * t * t;
            float tone = Sine(phase, 1f) + 0.5f * Sine(2f * phase, 1f) + 0.3f * Sine(3f * phase, 1f);
            return tone * 0.4f * Mathf.Sin(Mathf.PI * t / 1.4f);
        });

        private static float Sine(float frequency, float t) => Mathf.Sin(2f * Mathf.PI * frequency * t);

        private static AudioClip Make(string name, float seconds, Func<float, float> wave)
        {
            var samples = new float[(int)(Rate * seconds)];
            for (int i = 0; i < samples.Length; i++) samples[i] = wave(i / (float)Rate);

            AudioClip clip = AudioClip.Create(name, samples.Length, 1, Rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
