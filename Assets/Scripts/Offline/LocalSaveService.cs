using System.IO;
using UnityEngine;

namespace UzbekistanLifeSimulator.Offline
{
    /// <summary>Local prototype persistence. Online saves must be server-authoritative.</summary>
    public static class LocalSaveService
    {
        private const string SaveFileName = "player-save.json";

        private static string SavePath =>
            Path.Combine(Application.persistentDataPath, SaveFileName);

        public static void Save(LocalPlayerSave data)
        {
            if (data == null)
            {
                Debug.LogError("Cannot save a null player profile.");
                return;
            }

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
        }

        public static LocalPlayerSave Load()
        {
            if (!File.Exists(SavePath))
                return new LocalPlayerSave();

            try
            {
                string json = File.ReadAllText(SavePath);
                LocalPlayerSave data = JsonUtility.FromJson<LocalPlayerSave>(json);
                return data ?? new LocalPlayerSave();
            }
            catch (System.Exception exception)
            {
                Debug.LogError($"Save load failed: {exception.Message}");
                return new LocalPlayerSave();
            }
        }

        public static bool HasSave() => File.Exists(SavePath);
    }
}
