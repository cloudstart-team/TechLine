using System.Collections.Generic;
using NUnit.Framework;
using TechLine.Data;
using TechLine.Save;
using TechLine.Sim;
using UnityEngine;

namespace TechLine.Tests.EditMode
{
    public sealed class ContentAndSaveTests
    {
        private static ContentDatabase CreateDatabase()
        {
            ContentDatabase database = ScriptableObject.CreateInstance<ContentDatabase>();
            database.Items = new List<ItemDefinition>
            {
                new ItemDefinition { Id = "iron_ore", DisplayName = "铁矿" },
                new ItemDefinition { Id = "iron_plate", DisplayName = "铁板" },
                new ItemDefinition { Id = "copper_ore", DisplayName = "铜矿" },
                new ItemDefinition { Id = "copper_plate", DisplayName = "铜板" }
            };
            database.Recipes = new List<RecipeDefinition>
            {
                new RecipeDefinition { Id = "smelt_iron", InputItemId = "iron_ore", InputCount = 2, OutputItemId = "iron_plate", OutputCount = 1, Ticks = 4 },
                new RecipeDefinition { Id = "smelt_copper", InputItemId = "copper_ore", InputCount = 2, OutputItemId = "copper_plate", OutputCount = 1, Ticks = 3 }
            };
            database.Buildings = new List<BuildingDefinition>
            {
                new BuildingDefinition { Id = "miner_iron", DisplayName = "采矿机", Kind = "miner", OutputItemId = "iron_ore", IntervalTicks = 2, Capacity = 8 },
                new BuildingDefinition { Id = "belt", DisplayName = "传送带", Kind = "belt", Capacity = 1 },
                new BuildingDefinition { Id = "furnace_copper", DisplayName = "铜熔炉", Kind = "furnace", RecipeId = "smelt_copper", Capacity = 8, RequiredTechnologyId = "unlock_copper" },
                new BuildingDefinition { Id = "storage", DisplayName = "仓储", Kind = "storage", Capacity = 200 },
                new BuildingDefinition { Id = "miner_copper", DisplayName = "铜矿机", Kind = "miner", OutputItemId = "copper_ore", IntervalTicks = 3, Capacity = 8, RequiredTechnologyId = "unlock_copper" }
            };
            database.Technologies = new List<TechnologyDefinition>
            {
                new TechnologyDefinition { Id = "unlock_copper", DisplayName = "铜冶炼", RequiredItemId = "iron_plate", RequiredCount = 4, UnlocksBuildingId = "miner_copper" }
            };
            return database;
        }

        [Test]
        public void DefaultContentAsset_IsValid()
        {
            ContentDatabase database = Resources.Load<ContentDatabase>("ContentDatabase");
            Assert.That(database, Is.Not.Null);
            Assert.That(database.Validate(), Is.Empty);
        }

        [Test]
        public void Database_ValidatesMissingReferences()
        {
            ContentDatabase database = CreateDatabase();
            Assert.That(database.Validate(), Is.Empty);

            database.Recipes.Clear();
            List<string> errors = database.Validate();
            Assert.That(errors.Exists(error => error.Contains("熔炉")), Is.True);
        }

        [Test]
        public void ConfiguredMiner_ProducesConfiguredItem()
        {
            ContentDatabase database = CreateDatabase();
            var simulation = new Simulation(60);
            Entity miner = ContentEntityFactory.Create(database, database.FindBuilding("miner_copper"));
            Assert.That(miner, Is.Not.Null);
            simulation.World.TryPlace(miner, new GridPosition(0, 0));

            simulation.AdvanceTicks(10);

            Assert.That(((MinerEntity)miner).Output.ItemId, Is.EqualTo("copper_ore"));
            Assert.That(((MinerEntity)miner).ProducedCount, Is.GreaterThan(0));
        }

        [Test]
        public void ConfiguredFurnace_UsesConfiguredRecipe()
        {
            ContentDatabase database = CreateDatabase();
            var simulation = new Simulation(60);
            var furnace = (FurnaceEntity)ContentEntityFactory.Create(database, database.FindBuilding("furnace_copper"));
            simulation.World.TryPlace(furnace, new GridPosition(0, 0));
            furnace.Input.Insert("copper_ore", 4);

            simulation.AdvanceTicks(12);

            Assert.That(furnace.Input.Count, Is.EqualTo(0));
            Assert.That(furnace.Output.ItemId, Is.EqualTo("copper_plate"));
            Assert.That(furnace.Output.Count, Is.EqualTo(2));
        }

        [Test]
        public void SaveRoundTrip_KeepsProductionLineRunning()
        {
            var original = new Simulation(60);
            var miner = new MinerEntity("iron_ore", 2);
            original.World.TryPlace(miner, new GridPosition(0, 0));
            miner.Facing = Direction.East;
            var belt = new BeltEntity(1);
            original.World.TryPlace(belt, new GridPosition(1, 0));
            belt.Facing = Direction.East;
            var storage = new StorageEntity(200);
            original.World.TryPlace(storage, new GridPosition(2, 0));
            original.AdvanceTicks(40);

            WorldSaveData data = WorldPersistence.Capture(original);
            string json = SaveSerializer.ToJson(data);
            Assert.That(SaveSerializer.TryFromJson(json, out WorldSaveData loaded), Is.True);

            var restored = new Simulation(60);
            WorldPersistence.Restore(restored, loaded, CreateDatabase());
            Assert.That(restored.TotalTicks, Is.EqualTo(40));
            Assert.That(restored.World.EntityCount, Is.EqualTo(3));

            int before = restored.World.GetAt<StorageEntity>(new GridPosition(2, 0)).Items.Count;
            restored.AdvanceTicks(60);
            int after = restored.World.GetAt<StorageEntity>(new GridPosition(2, 0)).Items.Count;
            Assert.That(after, Is.GreaterThan(before));
        }

        [Test]
        public void Research_UnlocksBuildingAfterSpendingItems()
        {
            ContentDatabase database = CreateDatabase();
            var research = new ResearchSystem(database);
            var inventory = new Inventory(100);
            inventory.Insert("iron_plate", 4);

            Assert.That(research.IsUnlocked("miner_copper"), Is.False);
            Assert.That(research.TryResearch("unlock_copper", inventory), Is.True);
            Assert.That(inventory.Count, Is.EqualTo(0));
            Assert.That(research.IsUnlocked("miner_copper"), Is.True);
            Assert.That(research.TryResearch("unlock_copper", inventory), Is.False);
        }
    }
}
