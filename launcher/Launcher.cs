using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Planner
{
    internal static class Program
    {
        private const string PageResource = "Planner.page.html";
        private const string AppFolder = "Planner";

        [STAThread]
        private static void Main()
        {
            try
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    AppFolder);
                Directory.CreateDirectory(dir);

                string pagePath = Path.Combine(dir, "index.html");
                string embedded = ReadEmbedded();

                if (!File.Exists(pagePath) || File.ReadAllText(pagePath) != embedded)
                {
                    File.WriteAllText(pagePath, embedded, new System.Text.UTF8Encoding(false));
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = pagePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Planner 启动失败：\r\n\r\n" + ex.Message,
                    "Planner",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string ReadEmbedded()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream s = asm.GetManifestResourceStream(PageResource))
            {
                if (s == null) throw new InvalidOperationException("内置页面缺失");
                using (StreamReader r = new StreamReader(s, System.Text.Encoding.UTF8))
                {
                    return r.ReadToEnd();
                }
            }
        }
    }
}
