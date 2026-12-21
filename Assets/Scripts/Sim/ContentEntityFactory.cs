using TechLine.Data;

namespace TechLine.Sim
{
    public static class ContentEntityFactory
    {
        public static Entity Create(ContentDatabase database, BuildingDefinition definition)
        {
            if (database == null || definition == null)
                return null;

            switch (definition.Kind)
            {
                case "miner":
                    return new MinerEntity(definition.OutputItemId, definition.IntervalTicks, definition.Capacity);
                case "belt":
                    return new BeltEntity(definition.Capacity);
                case "furnace":
                    return new FurnaceEntity(database.FindRecipe(definition.RecipeId));
                case "inserter":
                    return new InserterEntity(definition.IntervalTicks);
                case "storage":
                    return new StorageEntity(definition.Capacity);
                default:
                    return null;
            }
        }
    }
}
