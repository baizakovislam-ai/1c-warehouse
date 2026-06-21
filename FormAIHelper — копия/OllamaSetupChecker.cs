using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FormAIHelper
{
    internal class OllamaSetupChecker
    {
        private static string configPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "FormAIHelper"
        );

        private static string flagFile = Path.Combine(configPath, "ollama_setup_done.txt");

        public static void RunOnce()
        {
            if (File.Exists(flagFile))
                return;

            if (!Directory.Exists(configPath))
                Directory.CreateDirectory(configPath);

            if (!IsOllamaInstalled())
            {
                MessageBox.Show("Устанавливаем Ollama...");
                DownloadAndInstallOllama();
            }

            if (!IsModelInstalled("mistral"))
            {
                MessageBox.Show("Загружаем модель Mistral...");
                RunCommand("ollama pull mistral");
            }

            File.WriteAllText(flagFile, "done");
        }

        private static bool IsOllamaInstalled()
        {
            try
            {
                string result = RunCommand("ollama --version");
                return result.Contains("ollama");
            }
            catch { return false; }
        }

        private static bool IsModelInstalled(string model)
        {
            try
            {
                string result = RunCommand("ollama list");
                return result.Contains(model);
            }
            catch { return false; }
        }

        private static void DownloadAndInstallOllama()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                string url = "https://ollama.com/download/OllamaSetup.exe";
                string path = Path.Combine(Path.GetTempPath(), "OllamaSetup.exe");

                using var client = new System.Net.WebClient();
                client.DownloadFile(url, path);

                Process.Start(path)?.WaitForExit();
            }
        }

        private static string RunCommand(string command)
        {
            var psi = new ProcessStartInfo("cmd", $"/c {command}")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            process.WaitForExit();
            return process.StandardOutput.ReadToEnd();
        }
    }
}
