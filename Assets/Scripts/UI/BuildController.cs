using System;
using TechLine.Data;
using TechLine.Sim;
using UnityEngine;

namespace TechLine.UI
{
    public sealed class BuildController : MonoBehaviour
    {
        public static BuildController Instance { get; private set; }

        public IInputProvider InputProvider { get; private set; }

        public IGridProjection Projection { get; private set; }

        public Simulation Simulation { get; private set; }

        public GridPosition Cursor { get; private set; }

        public BuildType Selected { get; private set; } = BuildType.Belt;

        public Direction BuildFacing { get; private set; } = Direction.East;

        public Entity LastPlaced { get; private set; }

        public event Action Changed;

        public void Initialize(Simulation simulation, IInputProvider inputProvider, IGridProjection projection)
        {
            Simulation = simulation;
            InputProvider = inputProvider;
            Projection = projection;
            Instance = this;
        }

        public void Select(BuildType type)
        {
            Selected = type;
        }

        public string LastError { get; private set; }

        public bool TryPlaceConfigured(BuildingDefinition definition)
        {
            LastError = string.Empty;
            if (Simulation == null || definition == null)
            {
                LastError = "无内容配置";
                return false;
            }
            if (SimulationBootstrap.Research != null && !SimulationBootstrap.Research.IsUnlocked(definition.Id))
            {
                LastError = "建筑未解锁";
                return false;
            }

            Entity entity = ContentEntityFactory.Create(SimulationBootstrap.Content, definition);
            if (entity == null)
            {
                LastError = "未知建筑类型";
                return false;
            }

            entity.Facing = BuildFacing;
            if (!Simulation.World.TryPlace(entity, Cursor))
            {
                LastError = "位置已占用";
                return false;
            }

            LastPlaced = entity;
            if (AudioFeedback.Instance != null)
                AudioFeedback.Instance.PlayPlace();
            return true;
        }

        public void Tick()
        {
            if (Simulation == null || InputProvider == null || Projection == null)
                return;

            Cursor = Projection.ScreenToGrid(InputProvider.PointerScreenPosition);

            int hotbar = InputProvider.HotbarIndex;
            if (hotbar >= 0 && hotbar < BuildCatalog.All.Length)
                Selected = BuildCatalog.All[hotbar];

            if (InputProvider.RotatePressed)
                BuildFacing = Directions.RotateClockwise(BuildFacing);

            if (InputProvider.PrimaryDown)
            {
                Entity entity = BuildCatalog.Create(Selected);
                entity.Facing = BuildFacing;
                if (Simulation.World.TryPlace(entity, Cursor))
                {
                    LastPlaced = entity;
                    if (AudioFeedback.Instance != null)
                        AudioFeedback.Instance.PlayPlace();
                }
            }

            if (InputProvider.SecondaryDown)
            {
                if (Simulation.World.RemoveAt(Cursor) && AudioFeedback.Instance != null)
                    AudioFeedback.Instance.PlayRemove();
                if (LastPlaced != null && Simulation.World.GetAt(LastPlaced.Position) == null)
                    LastPlaced = null;
            }

            Changed?.Invoke();
        }

        private void Update()
        {
            Tick();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
