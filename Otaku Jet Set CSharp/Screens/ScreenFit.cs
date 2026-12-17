using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace OtakuJetSet.Screens
{
    internal static class ScreenFit
    {
        private static readonly Dictionary<float, Font> Fonts = new Dictionary<float, Font>();

        /// <summary>Shrinks a window that is larger than the usable part of the screen.</summary>
        public static void KeepOnScreen(Form form)
        {
            Rectangle area = Screen.FromControl(form).WorkingArea;
            if (form.Width <= area.Width && form.Height <= area.Height) return;
            form.MinimumSize = new Size(Math.Min(form.MinimumSize.Width, area.Width), Math.Min(form.MinimumSize.Height, area.Height));
            form.Size = new Size(Math.Min(form.Width, area.Width), Math.Min(form.Height, area.Height));
            form.Location = new Point(area.X + (area.Width - form.Width) / 2, area.Y + (area.Height - form.Height) / 2);
        }

        /// <summary>Sets the text in the largest size, up to the one given, that fits the label.</summary>
        public static void SetText(Label label, string text, float largest)
        {
            var key = Tuple.Create(text, label.Size);
            if (key.Equals(label.Tag)) return;
            label.Tag = key;
            float size = largest;
            while (size > 8)
            {
                Size needed = TextRenderer.MeasureText(text, FontOf(size), new Size(label.ClientSize.Width - 8, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                if (needed.Height <= label.ClientSize.Height && needed.Width <= label.ClientSize.Width) break;
                size -= 0.5f;
            }
            label.Font = FontOf(size);
            label.Text = text;
        }

        private static Font FontOf(float size)
        {
            Font font;
            if (!Fonts.TryGetValue(size, out font)) Fonts[size] = font = new Font("Segoe UI", size);
            return font;
        }
    }
}
