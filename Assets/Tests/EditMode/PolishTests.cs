using NUnit.Framework;
using TechLine.Sim;

namespace TechLine.Tests.EditMode
{
    public sealed class PolishTests
    {
        [Test]
        public void Tutorial_AdvancesThroughAllSteps()
        {
            var world = new SimulationWorld();
            var tutorial = new TutorialSystem();
            Assert.That(tutorial.StepIndex, Is.EqualTo(0));
            Assert.That(tutorial.CurrentHint, Does.Contain("采矿机"));

            world.TryPlace(new MinerEntity("iron_ore", 2), new GridPosition(0, 0));
            tutorial.Update(world);
            Assert.That(tutorial.StepIndex, Is.EqualTo(1));

            world.TryPlace(new BeltEntity(1), new GridPosition(1, 0));
            world.TryPlace(new BeltEntity(1), new GridPosition(2, 0));
            tutorial.Update(world);
            Assert.That(tutorial.StepIndex, Is.EqualTo(2));

            world.TryPlace(new FurnaceEntity(4), new GridPosition(3, 0));
            tutorial.Update(world);
            Assert.That(tutorial.StepIndex, Is.EqualTo(3));

            var storage = new StorageEntity(200);
            world.TryPlace(storage, new GridPosition(4, 0));
            storage.Items.Insert("iron_plate", 1);
            tutorial.Update(world);
            Assert.That(tutorial.IsComplete, Is.True);
        }

        [Test]
        public void World_EnforcesEntityCap()
        {
            var world = new SimulationWorld { MaxEntities = 2 };
            Assert.That(world.TryPlace(new BeltEntity(), new GridPosition(0, 0)), Is.True);
            Assert.That(world.TryPlace(new BeltEntity(), new GridPosition(1, 0)), Is.True);
            Assert.That(world.TryPlace(new BeltEntity(), new GridPosition(2, 0)), Is.False);
            Assert.That(world.EntityCount, Is.EqualTo(2));
        }

        [Test]
        public void LongRun_IsStableAndConservesItems()
        {
            var simulation = new Simulation(60);
            var miner = new MinerEntity("iron_ore", 2);
            simulation.World.TryPlace(miner, new GridPosition(0, 0));
            miner.Facing = Direction.East;
            var belt = new BeltEntity(1);
            simulation.World.TryPlace(belt, new GridPosition(1, 0));
            belt.Facing = Direction.East;
            var storage = new StorageEntity(200);
            simulation.World.TryPlace(storage, new GridPosition(2, 0));

            simulation.AdvanceTicks(5000);

            Assert.That(storage.Items.Count, Is.EqualTo(200));
            Assert.That(miner.ProducedCount, Is.EqualTo(miner.Output.Count + belt.Buffer.Count + storage.Items.Count));
        }

        [Test]
        public void SameSetup_ProducesDeterministicResult()
        {
            static (int stored, int produced) Run()
            {
                var simulation = new Simulation(60);
                var miner = new MinerEntity("iron_ore", 3);
                simulation.World.TryPlace(miner, new GridPosition(0, 0));
                miner.Facing = Direction.East;
                var belt = new BeltEntity(1);
                simulation.World.TryPlace(belt, new GridPosition(1, 0));
                belt.Facing = Direction.East;
                var storage = new StorageEntity(500);
                simulation.World.TryPlace(storage, new GridPosition(2, 0));
                simulation.AdvanceTicks(300);
                return (storage.Items.Count, miner.ProducedCount);
            }

            Assert.That(Run(), Is.EqualTo(Run()));
        }
    }
}
