using NUnit.Framework;
using TechLine.Sim;

namespace TechLine.Tests.EditMode
{
    public sealed class SimulationTests
    {
        [Test]
        public void GridPosition_OffsetAndOpposite_AreConsistent()
        {
            Assert.That(new GridPosition(1, 1).Offset(Direction.East), Is.EqualTo(new GridPosition(2, 1)));
            Assert.That(new GridPosition(1, 1).Offset(Direction.South), Is.EqualTo(new GridPosition(1, 0)));
            Assert.That(Directions.Opposite(Direction.North), Is.EqualTo(Direction.South));
            Assert.That(Directions.RotateClockwise(Direction.North), Is.EqualTo(Direction.East));
        }

        [Test]
        public void Placement_RejectsOccupiedCell()
        {
            var world = new SimulationWorld();
            Assert.That(world.TryPlace(new BeltEntity(), new GridPosition(0, 0)), Is.True);
            Assert.That(world.TryPlace(new BeltEntity(), new GridPosition(0, 0)), Is.False);
            Assert.That(world.EntityCount, Is.EqualTo(1));
            Assert.That(world.RemoveAt(new GridPosition(0, 0)), Is.True);
            Assert.That(world.EntityCount, Is.EqualTo(0));
        }

        [Test]
        public void Update_AdvancesOnlyWholeTicks()
        {
            var simulation = new Simulation(10);
            simulation.Update(0.25);
            Assert.That(simulation.TotalTicks, Is.EqualTo(2));
            simulation.AdvanceTicks(5);
            Assert.That(simulation.TotalTicks, Is.EqualTo(7));
            Assert.That(simulation.World.TickCount, Is.EqualTo(7));
        }

        [Test]
        public void BeltLine_TransfersItemsWithoutLoss()
        {
            var simulation = new Simulation(60);
            var miner = new MinerEntity("iron_ore", 2);
            Assert.That(simulation.World.TryPlace(miner, new GridPosition(-4, 0)), Is.True);
            miner.Facing = Direction.East;

            var belts = new BeltEntity[3];
            for (int i = 0; i < belts.Length; i++)
            {
                belts[i] = new BeltEntity(1);
                Assert.That(simulation.World.TryPlace(belts[i], new GridPosition(-3 + i, 0)), Is.True);
                belts[i].Facing = Direction.East;
            }

            var storage = new StorageEntity(200);
            Assert.That(simulation.World.TryPlace(storage, new GridPosition(0, 0)), Is.True);

            simulation.AdvanceTicks(200);

            Assert.That(storage.Items.Count, Is.GreaterThan(0));
            int inFlight = miner.Output.Count;
            for (int i = 0; i < belts.Length; i++)
                inFlight += belts[i].Buffer.Count;
            Assert.That(miner.ProducedCount, Is.EqualTo(inFlight + storage.Items.Count));
        }

        [Test]
        public void BlockedBeltLine_DoesNotLoseItemsOrExceedCapacity()
        {
            var simulation = new Simulation(60);
            var miner = new MinerEntity("iron_ore", 2);
            simulation.World.TryPlace(miner, new GridPosition(0, 0));
            miner.Facing = Direction.East;

            var belt = new BeltEntity(1);
            simulation.World.TryPlace(belt, new GridPosition(1, 0));
            belt.Facing = Direction.East;

            var storage = new StorageEntity(4);
            simulation.World.TryPlace(storage, new GridPosition(2, 0));

            simulation.AdvanceTicks(150);

            Assert.That(storage.Items.Count, Is.EqualTo(4));
            Assert.That(miner.ProducedCount, Is.EqualTo(miner.Output.Count + belt.Buffer.Count + storage.Items.Count));
        }

        [Test]
        public void Furnace_ConvertsOreIntoPlates()
        {
            var simulation = new Simulation(60);
            var furnace = new FurnaceEntity(4);
            simulation.World.TryPlace(furnace, new GridPosition(0, 0));
            furnace.Input.Insert(FurnaceEntity.InputItemId, 4);

            simulation.AdvanceTicks(12);

            Assert.That(furnace.Input.Count, Is.EqualTo(0));
            Assert.That(furnace.Output.ItemId, Is.EqualTo(FurnaceEntity.OutputItemId));
            Assert.That(furnace.Output.Count, Is.EqualTo(2));
        }

        [Test]
        public void Inserter_MovesItemsFromProducerToStorage()
        {
            var simulation = new Simulation(60);
            var miner = new MinerEntity("iron_ore", 2);
            simulation.World.TryPlace(miner, new GridPosition(0, 0));

            var inserter = new InserterEntity(2);
            simulation.World.TryPlace(inserter, new GridPosition(1, 0));
            inserter.Facing = Direction.East;

            var storage = new StorageEntity(200);
            simulation.World.TryPlace(storage, new GridPosition(2, 0));

            simulation.AdvanceTicks(100);

            Assert.That(storage.Items.Count, Is.GreaterThan(0));
            Assert.That(miner.ProducedCount, Is.EqualTo(miner.Output.Count + storage.Items.Count));
        }
    }
}
