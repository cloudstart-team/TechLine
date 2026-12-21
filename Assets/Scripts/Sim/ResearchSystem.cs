using System.Collections.Generic;
using TechLine.Data;

namespace TechLine.Sim
{
    public sealed class ResearchSystem
    {
        private readonly ContentDatabase _database;
        private readonly HashSet<string> _unlocked = new HashSet<string>();

        public IReadOnlyCollection<string> Unlocked
        {
            get { return _unlocked; }
        }

        public ResearchSystem(ContentDatabase database)
        {
            _database = database;
        }

        public bool IsUnlockedTechnology(string technologyId)
        {
            return _unlocked.Contains(technologyId);
        }

        public bool IsUnlocked(string buildingId)
        {
            BuildingDefinition building = _database != null ? _database.FindBuilding(buildingId) : null;
            if (building == null)
                return false;
            return string.IsNullOrEmpty(building.RequiredTechnologyId) || _unlocked.Contains(building.RequiredTechnologyId);
        }

        public bool TryResearch(string technologyId, Inventory inventory)
        {
            TechnologyDefinition technology = _database != null ? _database.FindTechnology(technologyId) : null;
            if (technology == null || inventory == null || _unlocked.Contains(technologyId))
                return false;
            if (inventory.GetCount(technology.RequiredItemId) < technology.RequiredCount)
                return false;

            inventory.Extract(technology.RequiredItemId, technology.RequiredCount);
            _unlocked.Add(technologyId);
            return true;
        }
    }
}
