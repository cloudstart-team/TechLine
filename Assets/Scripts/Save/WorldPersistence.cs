using System;
using System.Collections.Generic;
using TechLine.Data;
using TechLine.Sim;

namespace TechLine.Save
{
    public static class WorldPersistence
    {
        public static WorldSaveData Capture(Simulation simulation)
        {
            var data = new WorldSaveData { Version = SaveSerializer.CurrentVersion, TotalTicks = simulation.TotalTicks };
            for (int i = 0; i < simulation.World.Entities.Count; i++)
            {
                Entity entity = simulation.World.Entities[i];
                var entry = new EntitySaveData
                {
                    Type = entity.GetType().Name,
                    X = entity.Position.X,
                    Y = entity.Position.Y,
                    Facing = entity.Facing.ToString()
                };

                if (entity is MinerEntity miner)
                {
                    entry.ItemId = miner.ItemId;
                    entry.Count = miner.Output.Count;
                    entry.ProducedCount = miner.ProducedCount;
                }
                else if (entity is BeltEntity belt)
                {
                    entry.ItemId = belt.Buffer.ItemId;
                    entry.Count = belt.Buffer.Count;
                }
                else if (entity is FurnaceEntity furnace)
                {
                    entry.RecipeId = furnace.Recipe.Id;
                    entry.InputItemId = furnace.Input.ItemId;
                    entry.InputCount = furnace.Input.Count;
                    entry.OutputItemId = furnace.Output.ItemId;
                    entry.OutputCount = furnace.Output.Count;
                }
                else if (entity is StorageEntity storage)
                {
                    if (storage.Items.TryPeek(out string itemId, out int count))
                    {
                        entry.ItemId = itemId;
                        entry.Count = count;
                    }
                    foreach (string storedItemId in storage.Items.ItemIds)
                        entry.Items.Add(new ItemEntry { ItemId = storedItemId, Count = storage.Items.GetCount(storedItemId) });
                }

                data.Entities.Add(entry);
            }
            return data;
        }

        public static void Restore(Simulation simulation, WorldSaveData data, ContentDatabase database = null)
        {
            if (simulation == null || data == null)
                return;

            SaveSerializer.Migrate(data);
            Entity[] existing = new Entity[simulation.World.Entities.Count];
            for (int i = 0; i < existing.Length; i++)
                existing[i] = simulation.World.Entities[i];
            for (int i = 0; i < existing.Length; i++)
                simulation.World.RemoveAt(existing[i].Position);

            foreach (EntitySaveData entry in data.Entities)
            {
                Entity entity = CreateEntity(entry, database);
                if (entity == null)
                    continue;
                Enum.TryParse(entry.Facing, out Direction facing);
                entity.Facing = facing;
                if (!simulation.World.TryPlace(entity, new GridPosition(entry.X, entry.Y)))
                    continue;
                ApplyContents(entity, entry);
            }

            simulation.TotalTicks = data.TotalTicks;
        }

        private static Entity CreateEntity(EntitySaveData entry, ContentDatabase database)
        {
            switch (entry.Type)
            {
                case "MinerEntity": return new MinerEntity(entry.ItemId, 2, 8);
                case "BeltEntity": return new BeltEntity(1);
                case "FurnaceEntity":
                    RecipeDefinition recipe = database != null ? database.FindRecipe(entry.RecipeId) : null;
                    return recipe != null ? new FurnaceEntity(recipe) : new FurnaceEntity();
                case "InserterEntity": return new InserterEntity(2);
                case "StorageEntity": return new StorageEntity(200);
                default: return null;
            }
        }

        private static void ApplyContents(Entity entity, EntitySaveData entry)
        {
            if (entity is MinerEntity miner)
            {
                miner.Output.Insert(entry.ItemId, entry.Count);
                miner.ProducedCount = entry.ProducedCount;
            }
            else if (entity is BeltEntity belt)
            {
                belt.Buffer.Insert(entry.ItemId, entry.Count);
            }
            else if (entity is FurnaceEntity furnace)
            {
                furnace.Input.Insert(entry.InputItemId, entry.InputCount);
                furnace.Output.Insert(entry.OutputItemId, entry.OutputCount);
            }
            else if (entity is StorageEntity storage)
            {
                foreach (ItemEntry item in entry.Items)
                    storage.Items.Insert(item.ItemId, item.Count);
                if (entry.Items.Count == 0 && !string.IsNullOrEmpty(entry.ItemId))
                    storage.Items.Insert(entry.ItemId, entry.Count);
            }
        }
    }
}
