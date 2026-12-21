using TechLine.Save;
using UnityEngine;

namespace TechLine.UI
{
    public static class SaveManager
    {
        private const string SaveKey = "TechLine.WorldSave";

        public static bool HasSave
        {
            get { return PlayerPrefs.HasKey(SaveKey); }
        }

        public static void Save()
        {
            if (SimulationBootstrap.Current == null)
                return;
            WorldSaveData data = WorldPersistence.Capture(SimulationBootstrap.Current);
            PlayerPrefs.SetString(SaveKey, SaveSerializer.ToJson(data));
            PlayerPrefs.Save();
        }

        public static bool Load()
        {
            if (!HasSave || SimulationBootstrap.Current == null)
                return false;
            if (!SaveSerializer.TryFromJson(PlayerPrefs.GetString(SaveKey), out WorldSaveData data))
                return false;
            WorldPersistence.Restore(SimulationBootstrap.Current, data, SimulationBootstrap.Content);
            return true;
        }
    }
}
