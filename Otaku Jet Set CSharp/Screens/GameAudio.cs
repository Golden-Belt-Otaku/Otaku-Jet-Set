using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Reflection;
using OtakuJetSet.Game;

namespace OtakuJetSet.Screens
{
    internal static class EmbeddedFiles
    {
        public static Stream Open(string name)
        {
            return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        }

        public static Image Logo()
        {
            using (Stream stream = Open("Logo.jpg"))
            using (Image image = Image.FromStream(stream)) return new Bitmap(image);
        }
    }

    /// <summary>The theme is the original recording; the steam whistle and the short cues are generated.</summary>
    internal sealed class GameAudio : IDisposable
    {
        private const int SampleRate = 44100;
        private const double WhistleSeconds = 3.5;

        private readonly SoundPlayer theme = new SoundPlayer(EmbeddedFiles.Open("Theme.wav"));
        private readonly SoundPlayer whistle = new SoundPlayer(Whistle());
        private readonly SoundPlayer correct = new SoundPlayer(Tones(0.14, 880, 1318));
        private readonly SoundPlayer incorrect = new SoundPlayer(Tones(0.3, 196, 147));
        private readonly SoundPlayer timeUp = new SoundPlayer(Tones(0.16, 440, 440, 440));
        private readonly SoundPlayer roundOver = new SoundPlayer(Tones(0.35, 523, 392, 262));
        private DateTime whistleEnds = DateTime.MinValue;

        public void PlayTheme() { Play(theme); }

        public void Play(SoundCue cue)
        {
            // Only one sound plays at a time, and nothing may cut off the whistle.
            if (cue == SoundCue.SteamWhistle)
            {
                whistleEnds = DateTime.UtcNow.AddSeconds(WhistleSeconds);
                Play(whistle);
            }
            else if (DateTime.UtcNow >= whistleEnds)
            {
                Play(cue == SoundCue.Correct ? correct : cue == SoundCue.Incorrect ? incorrect
                    : cue == SoundCue.TimeUp ? timeUp : roundOver);
            }
        }

        private static void Play(SoundPlayer player)
        {
            try { player.Play(); }
            catch (InvalidOperationException) { } // The show goes on without sound.
            catch (TimeoutException) { }
        }

        public void Stop()
        {
            whistleEnds = DateTime.MinValue;
            theme.Stop();
        }

        public void Dispose()
        {
            Stop();
            foreach (SoundPlayer player in new[] { theme, whistle, correct, incorrect, timeUp, roundOver }) player.Dispose();
        }

        private static Stream Whistle()
        {
            var noise = new Random(1);
            double[] pitches = { 587, 740, 880, 1175 };
            return Wave(WhistleSeconds, t =>
            {
                double envelope = Math.Min(1, t / 0.12) * Math.Min(1, (WhistleSeconds - t) / 0.5);
                double sum = 0;
                foreach (double pitch in pitches) sum += Math.Sin(2 * Math.PI * pitch * t + 0.6 * Math.Sin(2 * Math.PI * 6 * t));
                return envelope * (0.17 * sum + 0.14 * (noise.NextDouble() * 2 - 1));
            });
        }

        private static Stream Tones(double secondsEach, params double[] pitches)
        {
            return Wave(secondsEach * pitches.Length, t =>
            {
                int index = Math.Min(pitches.Length - 1, (int)(t / secondsEach));
                double local = t - index * secondsEach;
                double envelope = Math.Min(1, local / 0.01) * Math.Max(0, 1 - local / secondsEach);
                return 0.5 * envelope * Math.Sin(2 * Math.PI * pitches[index] * t);
            });
        }

        /// <summary>A 16-bit mono WAV file in memory.</summary>
        private static Stream Wave(double seconds, Func<double, double> sample)
        {
            int count = (int)(seconds * SampleRate);
            var stream = new MemoryStream();
            var writer = new BinaryWriter(stream);
            writer.Write(new[] { 'R', 'I', 'F', 'F' });
            writer.Write(36 + count * 2);
            writer.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(SampleRate);
            writer.Write(SampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(new[] { 'd', 'a', 't', 'a' });
            writer.Write(count * 2);
            for (int i = 0; i < count; i++)
            {
                double value = Math.Max(-1, Math.Min(1, sample((double)i / SampleRate)));
                writer.Write((short)(value * short.MaxValue));
            }
            writer.Flush();
            stream.Position = 0;
            return stream;
        }
    }
}
