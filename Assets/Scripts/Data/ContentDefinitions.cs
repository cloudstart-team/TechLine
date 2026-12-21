using System;
using System.Collections.Generic;
using UnityEngine;

namespace TechLine.Data
{
    [Serializable]
    public sealed class ItemDefinition
    {
        public string Id;
        public string DisplayName;
        public Color Color = Color.white;
    }

    [Serializable]
    public sealed class RecipeDefinition
    {
        public string Id;
        public string InputItemId;
        public int InputCount = 1;
        public string OutputItemId;
        public int OutputCount = 1;
        public int Ticks = 4;
    }

    [Serializable]
    public sealed class BuildingDefinition
    {
        public string Id;
        public string DisplayName;
        public string Kind;
        public string OutputItemId;
        public int IntervalTicks = 2;
        public int Capacity = 8;
        public string RecipeId;
        public string RequiredTechnologyId;
    }

    [Serializable]
    public sealed class TechnologyDefinition
    {
        public string Id;
        public string DisplayName;
        public string RequiredItemId;
        public int RequiredCount = 1;
        public string UnlocksBuildingId;
    }
}
