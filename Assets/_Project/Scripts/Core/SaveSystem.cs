using System;
using System.IO;
using UnityEngine;

namespace FiveDaysOfHaze.Core
{
    public sealed class SaveSystem
    {
        public const int CurrentVersion = 1;

        private const string FileName = "five_days_of_haze_save.json";

        public SaveSystem(string filePath = null)
        {
            FilePath = string.IsNullOrEmpty(filePath) ? DefaultPath : filePath;
        }

        public string FilePath { get; }

        public static string DefaultPath => Path.Combine(Application.persistentDataPath, FileName);

        public bool Exists => File.Exists(FilePath);

        public bool Save(SaveData data)
        {
            if (data == null)
            {
                return false;
            }

            data.version = CurrentVersion;
            data.flags ??= Array.Empty<string>();
            data.processedDocuments ??= Array.Empty<string>();

            try
            {
                var directory = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonUtility.ToJson(data, true);
                var temporaryPath = FilePath + ".tmp";
                File.WriteAllText(temporaryPath, json);

                if (File.Exists(FilePath))
                {
                    File.Replace(temporaryPath, FilePath, null);
                }
                else
                {
                    File.Move(temporaryPath, FilePath);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool TryLoad(out SaveData data)
        {
            data = null;
            if (!File.Exists(FilePath))
            {
                return false;
            }

            try
            {
                var json = File.ReadAllText(FilePath);
                return TryFromJson(json, out data);
            }
            catch (Exception)
            {
                data = null;
                return false;
            }
        }

        public bool Delete()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static string ToJson(SaveData data)
        {
            return data == null ? string.Empty : JsonUtility.ToJson(data, true);
        }

        public static bool TryFromJson(string json, out SaveData data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                var parsed = JsonUtility.FromJson<SaveData>(json);
                if (parsed == null || parsed.version != CurrentVersion)
                {
                    return false;
                }

                if (parsed.day < 1 || parsed.day > 5)
                {
                    return false;
                }

                parsed.flags ??= Array.Empty<string>();
                parsed.processedDocuments ??= Array.Empty<string>();
                data = parsed;
                return true;
            }
            catch (Exception)
            {
                data = null;
                return false;
            }
        }
    }
}
