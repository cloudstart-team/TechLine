using System;
using System.Collections.Generic;
using UnityEngine;

namespace TechLine.Save
{
    public static class SaveSerializer
    {
        public const int CurrentVersion = 1;

        public static string ToJson(WorldSaveData data)
        {
            return JsonUtility.ToJson(data, true);
        }

        public static bool TryFromJson(string json, out WorldSaveData data)
        {
            data = null;
            if (string.IsNullOrEmpty(json))
                return false;
            try
            {
                data = JsonUtility.FromJson<WorldSaveData>(json);
            }
            catch (Exception)
            {
                return false;
            }
            return data != null && data.Version <= CurrentVersion;
        }

        public static void Migrate(WorldSaveData data)
        {
            if (data == null)
                return;
            if (data.Entities == null)
                data.Entities = new List<EntitySaveData>();
            if (data.Version <= 0)
                data.Version = CurrentVersion;
        }
    }
}
