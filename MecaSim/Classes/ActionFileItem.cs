using System;
using System.IO;
using System.Text;

namespace MecaSim.Classes
{
    public sealed class ActionFileItem
    {
        public string FileName { get; init; } = string.Empty;

        public string DisplayName => Path.GetFileNameWithoutExtension(FileName);

        public string FullPath { get; init; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public static ActionFileItem Create(string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                throw new ArgumentException("Le chemin ne peut pas être vide.", nameof(fullPath));

            if (!File.Exists(fullPath))
                throw new FileNotFoundException("Le fichier n'existe pas.", fullPath);

            string fileName = Path.GetFileName(fullPath);
            string content = File.ReadAllText(fullPath, Encoding.UTF8);

            return new ActionFileItem
            {
                FileName = fileName,
                FullPath = fullPath,
                Content = content
            };
        }

        public void Save()
        {
            if (string.IsNullOrWhiteSpace(FullPath))
                throw new InvalidOperationException("Le chemin du fichier n'est pas défini.");

            File.WriteAllText(FullPath, Content, Encoding.UTF8);
        }

        public void Delete()
        {
            if (string.IsNullOrWhiteSpace(FullPath))
                throw new InvalidOperationException("Le chemin du fichier n'est pas défini.");

            if (File.Exists(FullPath))
                File.Delete(FullPath);
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(FileName) &&
                   !string.IsNullOrWhiteSpace(FullPath) &&
                   File.Exists(FullPath);
        }
    }
}
