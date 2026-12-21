using System.Collections.Generic;
using UnityEngine;

namespace TechLine.Data
{
    [CreateAssetMenu(menuName = "TechLine/Content Database", fileName = "ContentDatabase")]
    public sealed class ContentDatabase : ScriptableObject
    {
        public List<ItemDefinition> Items = new List<ItemDefinition>();
        public List<RecipeDefinition> Recipes = new List<RecipeDefinition>();
        public List<BuildingDefinition> Buildings = new List<BuildingDefinition>();
        public List<TechnologyDefinition> Technologies = new List<TechnologyDefinition>();

        public ItemDefinition FindItem(string id)
        {
            return Items != null ? Items.Find(item => item != null && item.Id == id) : null;
        }

        public RecipeDefinition FindRecipe(string id)
        {
            return Recipes != null ? Recipes.Find(recipe => recipe != null && recipe.Id == id) : null;
        }

        public BuildingDefinition FindBuilding(string id)
        {
            return Buildings != null ? Buildings.Find(building => building != null && building.Id == id) : null;
        }

        public TechnologyDefinition FindTechnology(string id)
        {
            return Technologies != null ? Technologies.Find(tech => tech != null && tech.Id == id) : null;
        }

        public List<string> Validate()
        {
            var errors = new List<string>();
            CheckUnique("item", Items != null ? Items.ConvertAll(item => item != null ? item.Id : null) : new List<string>(), errors);
            CheckUnique("recipe", Recipes != null ? Recipes.ConvertAll(recipe => recipe != null ? recipe.Id : null) : new List<string>(), errors);
            CheckUnique("building", Buildings != null ? Buildings.ConvertAll(building => building != null ? building.Id : null) : new List<string>(), errors);
            CheckUnique("technology", Technologies != null ? Technologies.ConvertAll(tech => tech != null ? tech.Id : null) : new List<string>(), errors);

            if (Recipes != null)
            {
                foreach (RecipeDefinition recipe in Recipes)
                {
                    if (recipe == null) continue;
                    if (FindItem(recipe.InputItemId) == null) errors.Add("配方 " + recipe.Id + " 的输入物品不存在");
                    if (FindItem(recipe.OutputItemId) == null) errors.Add("配方 " + recipe.Id + " 的输出物品不存在");
                    if (recipe.Ticks <= 0) errors.Add("配方 " + recipe.Id + " 的耗时必须大于 0");
                }
            }

            if (Buildings != null)
            {
                foreach (BuildingDefinition building in Buildings)
                {
                    if (building == null) continue;
                    if (!string.IsNullOrEmpty(building.OutputItemId) && FindItem(building.OutputItemId) == null)
                        errors.Add("建筑 " + building.Id + " 的产出物品不存在");
                    if (building.Kind == "furnace" && FindRecipe(building.RecipeId) == null)
                        errors.Add("熔炉 " + building.Id + " 的配方不存在");
                    if (!string.IsNullOrEmpty(building.RequiredTechnologyId) && FindTechnology(building.RequiredTechnologyId) == null)
                        errors.Add("建筑 " + building.Id + " 的解锁科技不存在");
                }
            }

            if (Technologies != null)
            {
                foreach (TechnologyDefinition tech in Technologies)
                {
                    if (tech == null) continue;
                    if (FindItem(tech.RequiredItemId) == null) errors.Add("科技 " + tech.Id + " 的所需物品不存在");
                    if (FindBuilding(tech.UnlocksBuildingId) == null) errors.Add("科技 " + tech.Id + " 解锁的建筑不存在");
                }
            }

            return errors;
        }

        private static void CheckUnique(string label, List<string> ids, List<string> errors)
        {
            var seen = new HashSet<string>();
            foreach (string id in ids)
            {
                if (string.IsNullOrEmpty(id))
                {
                    errors.Add(label + " 存在空 Id");
                    continue;
                }
                if (!seen.Add(id))
                    errors.Add(label + " Id 重复: " + id);
            }
        }
    }
}
