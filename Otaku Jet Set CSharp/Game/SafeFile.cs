using System.IO;
using System.Text;

namespace OtakuJetSet.Game
{
    internal static class SafeFile
    {
        /// <summary>
        /// Replaces a file only after the new version is completely on the disk, so that losing power
        /// cannot leave half a file. The previous version stays beside it as .bak.
        /// </summary>
        public static void WriteAllText(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temporary = path + ".tmp";
            byte[] mark = Encoding.UTF8.GetPreamble(), bytes = new UTF8Encoding(false).GetBytes(text);
            using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(mark, 0, mark.Length);
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }
            if (File.Exists(path)) File.Replace(temporary, path, path + ".bak");
            else File.Move(temporary, path);
        }
    }
}
