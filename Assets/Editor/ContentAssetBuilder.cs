using System.Collections.Generic;
using TechLine.Data;
using UnityEditor;
using UnityEngine;

namespace TechLine.Editor
{
    public static class ContentAssetBuilder
    {
        private const string AssetPath = "Assets/Resources/ContentDatabase.asset";

        [MenuItem("TechLine/Build Default Content")]
        public static void BuildDefaultContent()
        {
            ContentDatabase database = AssetDatabase.LoadAssetAtPath<ContentDatabase>(AssetPath);
            if (database == null)
            {
                database = ScriptableObject.CreateInstance<ContentDatabase>();
                AssetDatabase.CreateAsset(database, AssetPath);
            }

            database.Items = new List<ItemDefinition>
            {
                new ItemDefinition { Id = "iron_ore", DisplayName = "铁矿", Color = new Color(0.75f, 0.78f, 0.82f) },
                new ItemDefinition { Id = "iron_plate", DisplayName = "铁板", Color = new Color(0.72f, 0.80f, 0.90f) },
                new ItemDefinition { Id = "copper_ore", DisplayName = "铜矿", Color = new Color(0.85f, 0.55f, 0.35f) },
                new ItemDefinition { Id = "copper_plate", DisplayName = "铜板", Color = new Color(0.92f, 0.65f, 0.40f) }
            };

            database.Recipes = new List<RecipeDefinition>
            {
                new RecipeDefinition { Id = "smelt_iron", InputItemId = "iron_ore", InputCount = 2, OutputItemId = "iron_plate", OutputCount = 1, Ticks = 4 },
                new RecipeDefinition { Id = "smelt_copper", InputItemId = "copper_ore", InputCount = 2, OutputItemId = "copper_plate", OutputCount = 1, Ticks = 6 }
            };

            database.Buildings = new List<BuildingDefinition>
            {
                new BuildingDefinition { Id = "miner_iron", DisplayName = "采矿机（铁）", Kind = "miner", OutputItemId = "iron_ore", IntervalTicks = 2, Capacity = 8 },
                new BuildingDefinition { Id = "belt", DisplayName = "传送带", Kind = "belt", Capacity = 1 },
                new BuildingDefinition { Id = "furnace_iron", DisplayName = "熔炉（铁）", Kind = "furnace", RecipeId = "smelt_iron", Capacity = 8 },
                new BuildingDefinition { Id = "furnace_copper", DisplayName = "熔炉（铜）", Kind = "furnace", RecipeId = "smelt_copper", Capacity = 8, RequiredTechnologyId = "unlock_copper" },
                new BuildingDefinition { Id = "inserter", DisplayName = "机械臂", Kind = "inserter", IntervalTicks = 2 },
                new BuildingDefinition { Id = "storage", DisplayName = "仓储", Kind = "storage", Capacity = 200 },
                new BuildingDefinition { Id = "miner_copper", DisplayName = "采矿机（铜）", Kind = "miner", OutputItemId = "copper_ore", IntervalTicks = 3, Capacity = 8, RequiredTechnologyId = "unlock_copper" }
            };

            database.Technologies = new List<TechnologyDefinition>
            {
                new TechnologyDefinition { Id = "unlock_copper", DisplayName = "铜冶炼", RequiredItemId = "iron_plate", RequiredCount = 4, UnlocksBuildingId = "miner_copper" }
            };

            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("TechLine content database built: " + AssetPath);
        }
    }
}
