using NUnit.Framework;
using TechLine.Sim;
using TechLine.UI;
using UnityEngine;

namespace TechLine.Tests.PlayMode
{
    public sealed class GameplayTests
    {
        private sealed class FakeInput : IInputProvider
        {
            public Vector2 PointerScreenPosition { get; set; }
            public bool PrimaryDown { get; set; }
            public bool SecondaryDown { get; set; }
            public bool RotatePressed { get; set; }
            public int HotbarIndex { get; set; } = -1;
            public Vector2 MoveAxis { get; set; }
            public float ScrollDelta { get; set; }
        }

        private sealed class FakeProjection : IGridProjection
        {
            public GridPosition Position;

            public GridPosition ScreenToGrid(Vector2 screenPosition)
            {
                return Position;
            }
        }

        private static BuildController CreateController(Simulation simulation, FakeInput input, FakeProjection projection)
        {
            GameObject host = new GameObject("Test Build Controller");
            BuildController controller = host.AddComponent<BuildController>();
            controller.Initialize(simulation, input, projection);
            return controller;
        }

        [Test]
        public void Placement_UsesHotbarSelectionAndRotation()
        {
            var simulation = new Simulation(60);
            var input = new FakeInput();
            var projection = new FakeProjection { Position = new GridPosition(4, 2) };
            BuildController controller = CreateController(simulation, input, projection);

            input.HotbarIndex = 1;
            input.RotatePressed = true;
            input.PrimaryDown = true;
            controller.Tick();

            Assert.That(controller.Selected, Is.EqualTo(BuildType.Belt));
            Assert.That(controller.BuildFacing, Is.EqualTo(Direction.South));
            BeltEntity belt = simulation.World.GetAt<BeltEntity>(new GridPosition(4, 2));
            Assert.That(belt, Is.Not.Null);
            Assert.That(belt.Facing, Is.EqualTo(Direction.South));
        }

        [Test]
        public void RightClick_RemovesBuildingAtCursor()
        {
            var simulation = new Simulation(60);
            var input = new FakeInput();
            var projection = new FakeProjection { Position = new GridPosition(1, 1) };
            BuildController controller = CreateController(simulation, input, projection);

            input.PrimaryDown = true;
            controller.Tick();
            Assert.That(simulation.World.GetAt(new GridPosition(1, 1)), Is.Not.Null);

            input.PrimaryDown = false;
            input.SecondaryDown = true;
            controller.Tick();
            Assert.That(simulation.World.GetAt(new GridPosition(1, 1)), Is.Null);
        }

        [Test]
        public void PlayerCanBuildAWorkingProductionLine()
        {
            var simulation = new Simulation(60);
            var input = new FakeInput();
            var projection = new FakeProjection();
            BuildController controller = CreateController(simulation, input, projection);

            Place(controller, input, projection, BuildType.Miner, 0, 0);
            Place(controller, input, projection, BuildType.Belt, 1, 0);
            Place(controller, input, projection, BuildType.Belt, 2, 0);
            Place(controller, input, projection, BuildType.Storage, 3, 0);

            simulation.AdvanceTicks(120);

            StorageEntity storage = simulation.World.GetAt<StorageEntity>(new GridPosition(3, 0));
            Assert.That(storage, Is.Not.Null);
            Assert.That(storage.Items.Count, Is.GreaterThan(0));
        }

        private static void Place(BuildController controller, FakeInput input, FakeProjection projection, BuildType type, int x, int y)
        {
            controller.Select(type);
            projection.Position = new GridPosition(x, y);
            input.PrimaryDown = true;
            controller.Tick();
            input.PrimaryDown = false;
        }

        [Test]
        public void CameraZoom_ClampsToConfiguredRange()
        {
            GameObject cameraHost = new GameObject("Test Camera");
            Camera camera = cameraHost.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4f;

            var input = new FakeInput();
            GameObject controllerHost = new GameObject("Test Camera Controller");
            GridCameraController controller = controllerHost.AddComponent<GridCameraController>();
            controller.MinOrthographicSize = 3f;
            controller.MaxOrthographicSize = 5f;
            controller.Initialize(camera, input);

            input.ScrollDelta = -120f;
            controller.Tick(0.016f);
            Assert.That(controller.OrthographicSize, Is.EqualTo(5f));

            input.ScrollDelta = 120f;
            controller.Tick(0.016f);
            Assert.That(controller.OrthographicSize, Is.EqualTo(4f));
        }

        [Test]
        public void AudioFeedback_BootstrapsAutomatically()
        {
            Assert.That(AudioFeedback.Instance, Is.Not.Null);
        }
    }
}
