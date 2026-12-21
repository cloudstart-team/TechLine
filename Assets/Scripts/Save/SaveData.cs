using System;
using System.Collections.Generic;

namespace TechLine.Save
{
    [Serializable]
    public sealed class ItemEntry
    {
        public string ItemId;
        public int Count;
    }

    [Serializable]
    public sealed class EntitySaveData
    {
        public string Type;
        public int X;
        public int Y;
        public string Facing;
        public string ItemId;
        public int Count;
        public string InputItemId;
        public int InputCount;
        public string OutputItemId;
        public int OutputCount;
        public string RecipeId;
        public int ProducedCount;
        public List<ItemEntry> Items = new List<ItemEntry>();
    }

    [Serializable]
    public sealed class WorldSaveData
    {
        public int Version = 1;
        public long TotalTicks;
        public List<EntitySaveData> Entities = new List<EntitySaveData>();
    }
}
