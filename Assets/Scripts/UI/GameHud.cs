using TechLine.Sim;
using UnityEngine;

namespace TechLine.UI
{
    public sealed class GameHud : MonoBehaviour
    {
        private const float CellSize = 46f;

        private static readonly Color MinerColor = new Color(0.30f, 0.65f, 0.95f);
        private static readonly Color BeltColor = new Color(0.55f, 0.60f, 0.68f);
        private static readonly Color FurnaceColor = new Color(0.95f, 0.55f, 0.30f);
        private static readonly Color InserterColor = new Color(0.55f, 0.85f, 0.50f);
        private static readonly Color StorageColor = new Color(0.75f, 0.60f, 0.90f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindAnyObjectByType<GameHud>() != null)
                return;

            GameObject host = new GameObject("TechLine Game HUD");
            DontDestroyOnLoad(host);
            host.AddComponent<GameHud>();
        }

        private void OnGUI()
        {
            Simulation simulation = SimulationBootstrap.Current;
            if (simulation == null || Camera.main == null)
                return;

            DrawEntities(simulation);
            DrawCursor();
            DrawHelp();
            DrawSelection(simulation);
            DrawHotbar();
        }

        private void DrawEntities(Simulation simulation)
        {
            for (int i = 0; i < simulation.World.Entities.Count; i++)
            {
                Entity entity = simulation.World.Entities[i];
                Vector3 screen = Camera.main.WorldToScreenPoint(new Vector3(entity.Position.X, entity.Position.Y, 0f));
                if (screen.z < 0f)
                    continue;

                Rect rect = CellRect(screen);
                Color previous = GUI.color;
                GUI.color = ColorFor(entity);
                GUI.Box(rect, ShortName(entity));
                GUI.color = previous;
            }
        }

        private void DrawCursor()
        {
            BuildController build = BuildController.Instance;
            if (build == null || Camera.main == null)
                return;

            Vector3 screen = Camera.main.WorldToScreenPoint(new Vector3(build.Cursor.X, build.Cursor.Y, 0f));
            if (screen.z < 0f)
                return;

            Rect rect = CellRect(screen);
            Color previous = GUI.color;
            GUI.color = Color.yellow;
            GUI.Box(rect, BuildCatalog.DisplayName(build.Selected) + FacingArrow(build.BuildFacing));
            GUI.color = previous;
        }

        private void DrawHelp()
        {
            GUI.Box(new Rect(12f, 12f, 340f, 104f),
                "TechLine · 垂直切片\n" +
                "WASD / 方向键 平移 · 滚轮 缩放\n" +
                "1-5 选择建筑 · R 旋转\n" +
                "左键 放置 · 右键 拆除");
        }

        private void DrawSelection(Simulation simulation)
        {
            BuildController build = BuildController.Instance;
            Entity entity = null;
            if (build != null)
                entity = simulation.World.GetAt(build.Cursor);
            if (entity == null && build != null)
                entity = build.LastPlaced;

            string info;
            if (entity == null)
            {
                info = "未选中建筑\n把光标移到建筑上查看状态";
            }
            else
            {
                info = BuildCatalog.DisplayName(TypeOf(entity)) + "  " + FacingArrow(entity.Facing) + "\n" +
                       "坐标 " + entity.Position + "\n" + StateOf(entity);
            }

            GUI.Box(new Rect(Screen.width - 272f, 12f, 260f, 128f), info);
        }

        private void DrawHotbar()
        {
            BuildController build = BuildController.Instance;
            if (build == null)
                return;

            float width = 112f;
            float total = width * BuildCatalog.All.Length + 8f * (BuildCatalog.All.Length - 1);
            float startX = (Screen.width - total) * 0.5f;
            float y = Screen.height - 62f;

            for (int i = 0; i < BuildCatalog.All.Length; i++)
            {
                BuildType type = BuildCatalog.All[i];
                Rect rect = new Rect(startX + i * (width + 8f), y, width, 50f);
                Color previous = GUI.color;
                if (type == build.Selected)
                    GUI.color = Color.yellow;
                if (GUI.Button(rect, (i + 1) + " " + BuildCatalog.DisplayName(type)))
                    build.Select(type);
                GUI.color = previous;
            }
        }

        private static Rect CellRect(Vector3 screen)
        {
            return new Rect(screen.x - CellSize * 0.5f, Screen.height - screen.y - CellSize * 0.5f, CellSize - 4f, CellSize - 4f);
        }

        private static BuildType TypeOf(Entity entity)
        {
            if (entity is MinerEntity) return BuildType.Miner;
            if (entity is BeltEntity) return BuildType.Belt;
            if (entity is FurnaceEntity) return BuildType.Furnace;
            if (entity is InserterEntity) return BuildType.Inserter;
            return BuildType.Storage;
        }

        private static string ShortName(Entity entity)
        {
            return BuildCatalog.DisplayName(TypeOf(entity));
        }

        private static Color ColorFor(Entity entity)
        {
            switch (TypeOf(entity))
            {
                case BuildType.Miner: return MinerColor;
                case BuildType.Belt: return BeltColor;
                case BuildType.Furnace: return FurnaceColor;
                case BuildType.Inserter: return InserterColor;
                default: return StorageColor;
            }
        }

        private static string StateOf(Entity entity)
        {
            if (entity is MinerEntity miner)
                return "已产出 " + miner.ProducedCount + " · 输出 " + miner.Output.Count + "/" + miner.Output.Capacity;
            if (entity is BeltEntity belt)
                return "缓冲 " + belt.Buffer.Count + "/" + belt.Buffer.Capacity;
            if (entity is FurnaceEntity furnace)
                return "输入 " + furnace.Input.Count + " · 输出 " + furnace.Output.Count + "\n配方 2 铁矿 → 1 铁板";
            if (entity is StorageEntity storage)
                return "库存 " + storage.Items.Count + "/" + storage.Items.Capacity;
            return "每 " + ((InserterEntity)entity).IntervalTicks + " Tick 搬运一次";
        }

        private static string FacingArrow(Direction direction)
        {
            switch (direction)
            {
                case Direction.North: return "↑";
                case Direction.East: return "→";
                case Direction.South: return "↓";
                default: return "←";
            }
        }
    }
}
