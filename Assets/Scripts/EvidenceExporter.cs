using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace CSI.LVR
{
    public class EvidenceExporter : MonoBehaviour
    {
        public string exportFolderName = "Exports";

        public void ExportCurrentLog()
        {
            var logger = InteractionLogger.Instance;
            if (logger == null || logger.entries.Count == 0)
            {
                Debug.LogWarning("[CSI:LVR] Nothing to export");
                return;
            }

            string basePath = Path.Combine(Application.persistentDataPath, exportFolderName);
            if (!Directory.Exists(basePath)) Directory.CreateDirectory(basePath);

            string stamp = System.DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
            string jsonPath = Path.Combine(basePath, $"evidence_log_{stamp}.json");
            string json = JsonUtility.ToJson(new LogWrapper { entries = logger.entries.ToArray() }, true);

            File.WriteAllText(jsonPath, json, Encoding.UTF8);
            Debug.Log($"[CSI:LVR] Exported: {jsonPath}");

            // Hash file
            string shaPath = jsonPath + ".sha256";
            string hash = ComputeSHA256(jsonPath);
            File.WriteAllText(shaPath, hash);
            Debug.Log($"[CSI:LVR] SHA256: {hash}");
        }

        string ComputeSHA256(string filePath)
        {
            using var sha = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var hash = sha.ComputeHash(stream);
            var sb = new StringBuilder();
            foreach (var b in hash) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        [System.Serializable]
        private class LogWrapper
        {
            public LogEntry[] entries;
        }
    }
}
